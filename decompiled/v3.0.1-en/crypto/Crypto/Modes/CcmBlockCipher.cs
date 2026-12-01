using System;
using System.IO;
using Org.BouncyCastle.Crypto.Macs;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Modes
{
	// Token: 0x0200012A RID: 298
	public class CcmBlockCipher : IAeadBlockCipher
	{
		// Token: 0x060005AA RID: 1450 RVA: 0x00023FB8 File Offset: 0x000221B8
		public CcmBlockCipher(IBlockCipher cipher)
		{
			this.cipher = cipher;
			this.macBlock = new byte[CcmBlockCipher.BlockSize];
			if (cipher.GetBlockSize() != CcmBlockCipher.BlockSize)
			{
				throw new ArgumentException("cipher required with a block size of " + CcmBlockCipher.BlockSize + ".");
			}
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x00024034 File Offset: 0x00022234
		public virtual void Init(bool forEncryption, ICipherParameters parameters)
		{
			this.forEncryption = forEncryption;
			if (parameters is AeadParameters)
			{
				AeadParameters aeadParameters = (AeadParameters)parameters;
				this.nonce = aeadParameters.GetNonce();
				this.initialAssociatedText = aeadParameters.GetAssociatedText();
				this.macSize = aeadParameters.MacSize / 8;
				this.keyParam = aeadParameters.Key;
			}
			else
			{
				if (!(parameters is ParametersWithIV))
				{
					throw new ArgumentException("invalid parameters passed to CCM");
				}
				ParametersWithIV parametersWithIV = (ParametersWithIV)parameters;
				this.nonce = parametersWithIV.GetIV();
				this.initialAssociatedText = null;
				this.macSize = this.macBlock.Length / 2;
				this.keyParam = parametersWithIV.Parameters;
			}
			if (this.nonce == null || this.nonce.Length < 7 || this.nonce.Length > 13)
			{
				throw new ArgumentException("nonce must have length from 7 to 13 octets");
			}
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x00024118 File Offset: 0x00022318
		public virtual void ProcessAadBytes(byte[] inBytes, int inOff, int len)
		{
			this.associatedText.Write(inBytes, inOff, len);
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x00024128 File Offset: 0x00022328
		public virtual int ProcessBytes(byte[] inBytes, int inOff, int inLen, byte[] outBytes, int outOff)
		{
			this.data.Write(inBytes, inOff, inLen);
			return 0;
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0002413C File Offset: 0x0002233C
		public virtual int DoFinal(byte[] outBytes, int outOff)
		{
			byte[] array = this.ProcessPacket(this.data.GetBuffer(), 0, (int)this.data.Position);
			Array.Copy(array, 0, outBytes, outOff, array.Length);
			this.Reset();
			return array.Length;
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x00024180 File Offset: 0x00022380
		public virtual void Reset()
		{
			this.cipher.Reset();
			this.associatedText.SetLength(0L);
			this.data.SetLength(0L);
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x000241A8 File Offset: 0x000223A8
		public int GetOutputSize(int len)
		{
			int num = (int)this.data.Length + len;
			if (this.forEncryption)
			{
				return num + this.macSize;
			}
			return (num >= this.macSize) ? (num - this.macSize) : 0;
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x000241F4 File Offset: 0x000223F4
		public byte[] ProcessPacket(byte[] input, int inOff, int inLen)
		{
			if (this.keyParam == null)
			{
				throw new InvalidOperationException("CCM cipher unitialized.");
			}
			int num = this.nonce.Length;
			int num2 = 15 - num;
			if (num2 < 4)
			{
				int num3 = 1 << 8 * num2;
				if (inLen >= num3)
				{
					throw new InvalidOperationException("CCM packet too large for choice of q.");
				}
			}
			byte[] array = new byte[CcmBlockCipher.BlockSize];
			array[0] = (byte)(num2 - 1 & 7);
			this.nonce.CopyTo(array, 1);
			IBlockCipher blockCipher = new SicBlockCipher(this.cipher);
			blockCipher.Init(this.forEncryption, new ParametersWithIV(this.keyParam, array));
			int i = inOff;
			int j = 0;
			byte[] array2;
			if (this.forEncryption)
			{
				array2 = new byte[inLen + this.macSize];
				this.calculateMac(input, inOff, inLen, this.macBlock);
				blockCipher.ProcessBlock(this.macBlock, 0, this.macBlock, 0);
				while (i < inLen - CcmBlockCipher.BlockSize)
				{
					blockCipher.ProcessBlock(input, i, array2, j);
					j += CcmBlockCipher.BlockSize;
					i += CcmBlockCipher.BlockSize;
				}
				byte[] array3 = new byte[CcmBlockCipher.BlockSize];
				Array.Copy(input, i, array3, 0, inLen - i);
				blockCipher.ProcessBlock(array3, 0, array3, 0);
				Array.Copy(array3, 0, array2, j, inLen - i);
				j += inLen - i;
				Array.Copy(this.macBlock, 0, array2, j, array2.Length - j);
			}
			else
			{
				array2 = new byte[inLen - this.macSize];
				Array.Copy(input, inOff + inLen - this.macSize, this.macBlock, 0, this.macSize);
				blockCipher.ProcessBlock(this.macBlock, 0, this.macBlock, 0);
				for (int num4 = this.macSize; num4 != this.macBlock.Length; num4++)
				{
					this.macBlock[num4] = 0;
				}
				while (j < array2.Length - CcmBlockCipher.BlockSize)
				{
					blockCipher.ProcessBlock(input, i, array2, j);
					j += CcmBlockCipher.BlockSize;
					i += CcmBlockCipher.BlockSize;
				}
				byte[] array4 = new byte[CcmBlockCipher.BlockSize];
				Array.Copy(input, i, array4, 0, array2.Length - j);
				blockCipher.ProcessBlock(array4, 0, array4, 0);
				Array.Copy(array4, 0, array2, j, array2.Length - j);
				byte[] b = new byte[CcmBlockCipher.BlockSize];
				this.calculateMac(array2, 0, array2.Length, b);
				if (!Arrays.ConstantTimeAreEqual(this.macBlock, b))
				{
					throw new InvalidCipherTextException("mac check in CCM failed");
				}
			}
			return array2;
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0002448C File Offset: 0x0002268C
		private int calculateMac(byte[] data, int dataOff, int dataLen, byte[] macBlock)
		{
			IMac mac = new CbcBlockCipherMac(this.cipher, this.macSize * 8);
			mac.Init(this.keyParam);
			byte[] array = new byte[16];
			if (this.HasAssociatedText())
			{
				byte[] array2 = array;
				int num = 0;
				array2[num] |= 64;
			}
			byte[] array3 = array;
			int num2 = 0;
			array3[num2] |= (byte)(((mac.GetMacSize() - 2) / 2 & 7) << 3);
			byte[] array4 = array;
			int num3 = 0;
			array4[num3] |= (byte)(15 - this.nonce.Length - 1 & 7);
			Array.Copy(this.nonce, 0, array, 1, this.nonce.Length);
			int i = dataLen;
			int num4 = 1;
			while (i > 0)
			{
				array[array.Length - num4] = (byte)(i & 255);
				i >>= 8;
				num4++;
			}
			mac.BlockUpdate(array, 0, array.Length);
			if (this.HasAssociatedText())
			{
				int associatedTextLength = this.GetAssociatedTextLength();
				int num5;
				if (associatedTextLength < 65280)
				{
					mac.Update((byte)(associatedTextLength >> 8));
					mac.Update((byte)associatedTextLength);
					num5 = 2;
				}
				else
				{
					mac.Update(byte.MaxValue);
					mac.Update(254);
					mac.Update((byte)(associatedTextLength >> 24));
					mac.Update((byte)(associatedTextLength >> 16));
					mac.Update((byte)(associatedTextLength >> 8));
					mac.Update((byte)associatedTextLength);
					num5 = 6;
				}
				if (this.initialAssociatedText != null)
				{
					mac.BlockUpdate(this.initialAssociatedText, 0, this.initialAssociatedText.Length);
				}
				if (this.associatedText.Position > 0L)
				{
					mac.BlockUpdate(this.associatedText.GetBuffer(), 0, (int)this.associatedText.Position);
				}
				num5 = (num5 + associatedTextLength) % 16;
				if (num5 != 0)
				{
					for (int j = num5; j < 16; j++)
					{
						mac.Update(0);
					}
				}
			}
			mac.BlockUpdate(data, dataOff, dataLen);
			return mac.DoFinal(macBlock, 0);
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0002466C File Offset: 0x0002286C
		private int GetAssociatedTextLength()
		{
			return (int)this.associatedText.Length + ((this.initialAssociatedText != null) ? this.initialAssociatedText.Length : 0);
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x00024694 File Offset: 0x00022894
		private bool HasAssociatedText()
		{
			return this.GetAssociatedTextLength() > 0;
		}

		// Token: 0x0400059E RID: 1438
		private static readonly int BlockSize = 16;

		// Token: 0x0400059F RID: 1439
		private readonly IBlockCipher cipher;

		// Token: 0x040005A0 RID: 1440
		private readonly byte[] macBlock;

		// Token: 0x040005A1 RID: 1441
		private bool forEncryption;

		// Token: 0x040005A2 RID: 1442
		private byte[] nonce;

		// Token: 0x040005A3 RID: 1443
		private byte[] initialAssociatedText;

		// Token: 0x040005A4 RID: 1444
		private int macSize;

		// Token: 0x040005A5 RID: 1445
		private ICipherParameters keyParam;

		// Token: 0x040005A6 RID: 1446
		private readonly MemoryStream associatedText = new MemoryStream();

		// Token: 0x040005A7 RID: 1447
		private readonly MemoryStream data = new MemoryStream();
	}
}
