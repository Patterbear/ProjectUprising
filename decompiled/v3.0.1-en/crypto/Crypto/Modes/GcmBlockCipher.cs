using System;
using Org.BouncyCastle.Crypto.Modes.Gcm;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Utilities;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Modes
{
	// Token: 0x02000130 RID: 304
	public class GcmBlockCipher : IAeadBlockCipher
	{
		// Token: 0x060005CF RID: 1487 RVA: 0x00024E40 File Offset: 0x00023040
		public GcmBlockCipher(IBlockCipher c) : this(c, null)
		{
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00024E4C File Offset: 0x0002304C
		public GcmBlockCipher(IBlockCipher c, IGcmMultiplier m)
		{
			if (c.GetBlockSize() != 16)
			{
				throw new ArgumentException("cipher required with a block size of " + 16 + ".");
			}
			if (m == null)
			{
				m = new Tables8kGcmMultiplier();
			}
			this.cipher = c;
			this.multiplier = m;
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x00024EA4 File Offset: 0x000230A4
		public virtual void Init(bool forEncryption, ICipherParameters parameters)
		{
			this.forEncryption = forEncryption;
			this.macBlock = null;
			KeyParameter keyParameter;
			if (parameters is AeadParameters)
			{
				AeadParameters aeadParameters = (AeadParameters)parameters;
				this.nonce = aeadParameters.GetNonce();
				this.initialAssociatedText = aeadParameters.GetAssociatedText();
				int num = aeadParameters.MacSize;
				if (num < 32 || num > 128 || num % 8 != 0)
				{
					throw new ArgumentException("Invalid value for MAC size: " + num);
				}
				this.macSize = num / 8;
				keyParameter = aeadParameters.Key;
			}
			else
			{
				if (!(parameters is ParametersWithIV))
				{
					throw new ArgumentException("invalid parameters passed to GCM");
				}
				ParametersWithIV parametersWithIV = (ParametersWithIV)parameters;
				this.nonce = parametersWithIV.GetIV();
				this.initialAssociatedText = null;
				this.macSize = 16;
				keyParameter = (KeyParameter)parametersWithIV.Parameters;
			}
			int num2 = (!forEncryption) ? (16 + this.macSize) : 16;
			this.bufBlock = new byte[num2];
			if (this.nonce == null || this.nonce.Length < 1)
			{
				throw new ArgumentException("IV must be at least 1 byte");
			}
			if (keyParameter != null)
			{
				this.cipher.Init(true, keyParameter);
				this.H = new byte[16];
				this.cipher.ProcessBlock(this.H, 0, this.H, 0);
				this.multiplier.Init(this.H);
				this.exp = null;
			}
			else if (this.H == null)
			{
				throw new ArgumentException("Key must be specified in initial init");
			}
			this.J0 = new byte[16];
			if (this.nonce.Length == 12)
			{
				Array.Copy(this.nonce, 0, this.J0, 0, this.nonce.Length);
				this.J0[15] = 1;
			}
			else
			{
				this.gHASH(this.J0, this.nonce, this.nonce.Length);
				byte[] array = new byte[16];
				Pack.UInt64_To_BE((ulong)((long)this.nonce.Length * 8L), array, 8);
				this.gHASHBlock(this.J0, array);
			}
			this.S = new byte[16];
			this.S_at = new byte[16];
			this.S_atPre = new byte[16];
			this.atBlock = new byte[16];
			this.atBlockPos = 0;
			this.atLength = 0UL;
			this.atLengthPre = 0UL;
			this.counter = Arrays.Clone(this.J0);
			this.bufOff = 0;
			this.totalLength = 0UL;
			if (this.initialAssociatedText != null)
			{
				this.ProcessAadBytes(this.initialAssociatedText, 0, this.initialAssociatedText.Length);
			}
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x0002514C File Offset: 0x0002334C
		public virtual int GetOutputSize(int len)
		{
			int num = len + this.bufOff;
			if (this.forEncryption)
			{
				return num + this.macSize;
			}
			return (num >= this.macSize) ? (num - this.macSize) : 0;
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00025190 File Offset: 0x00023390
		public virtual void ProcessAadBytes(byte[] inBytes, int inOff, int len)
		{
			for (int i = 0; i < len; i++)
			{
				this.atBlock[this.atBlockPos] = inBytes[inOff + i];
				if (++this.atBlockPos == 16)
				{
					this.gHASHBlock(this.S_at, this.atBlock);
					this.atBlockPos = 0;
					this.atLength += 16UL;
				}
			}
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00025204 File Offset: 0x00023404
		private void InitCipher()
		{
			if (this.atLength > 0UL)
			{
				Array.Copy(this.S_at, 0, this.S_atPre, 0, 16);
				this.atLengthPre = this.atLength;
			}
			if (this.atBlockPos > 0)
			{
				this.gHASHPartial(this.S_atPre, this.atBlock, 0, this.atBlockPos);
				this.atLengthPre += (ulong)this.atBlockPos;
			}
			if (this.atLengthPre > 0UL)
			{
				Array.Copy(this.S_atPre, 0, this.S, 0, 16);
			}
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x0002529C File Offset: 0x0002349C
		public virtual int ProcessBytes(byte[] input, int inOff, int len, byte[] output, int outOff)
		{
			int num = 0;
			for (int i = 0; i < len; i++)
			{
				this.bufBlock[this.bufOff] = input[inOff + i];
				if (++this.bufOff == this.bufBlock.Length)
				{
					this.OutputBlock(output, outOff + num);
					num += 16;
				}
			}
			return num;
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x00025300 File Offset: 0x00023500
		private void OutputBlock(byte[] output, int offset)
		{
			if (this.totalLength == 0UL)
			{
				this.InitCipher();
			}
			this.gCTRBlock(this.bufBlock, output, offset);
			if (this.forEncryption)
			{
				this.bufOff = 0;
			}
			else
			{
				Array.Copy(this.bufBlock, 16, this.bufBlock, 0, this.macSize);
				this.bufOff = this.macSize;
			}
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x0002536C File Offset: 0x0002356C
		public int DoFinal(byte[] output, int outOff)
		{
			if (this.totalLength == 0UL)
			{
				this.InitCipher();
			}
			int num = this.bufOff;
			if (!this.forEncryption)
			{
				if (num < this.macSize)
				{
					throw new InvalidCipherTextException("data too short");
				}
				num -= this.macSize;
			}
			if (num > 0)
			{
				this.gCTRPartial(this.bufBlock, 0, num, output, outOff);
			}
			this.atLength += (ulong)this.atBlockPos;
			if (this.atLength > this.atLengthPre)
			{
				if (this.atBlockPos > 0)
				{
					this.gHASHPartial(this.S_at, this.atBlock, 0, this.atBlockPos);
				}
				if (this.atLengthPre > 0UL)
				{
					GcmUtilities.Xor(this.S_at, this.S_atPre);
				}
				long pow = (long)(this.totalLength * 8UL + 127UL >> 7);
				byte[] array = new byte[16];
				if (this.exp == null)
				{
					this.exp = new Tables1kGcmExponentiator();
					this.exp.Init(this.H);
				}
				this.exp.ExponentiateX(pow, array);
				GcmUtilities.Multiply(this.S_at, array);
				GcmUtilities.Xor(this.S, this.S_at);
			}
			byte[] array2 = new byte[16];
			Pack.UInt64_To_BE(this.atLength * 8UL, array2, 0);
			Pack.UInt64_To_BE(this.totalLength * 8UL, array2, 8);
			this.gHASHBlock(this.S, array2);
			byte[] array3 = new byte[16];
			this.cipher.ProcessBlock(this.J0, 0, array3, 0);
			GcmUtilities.Xor(array3, this.S);
			int num2 = num;
			this.macBlock = new byte[this.macSize];
			Array.Copy(array3, 0, this.macBlock, 0, this.macSize);
			if (this.forEncryption)
			{
				Array.Copy(this.macBlock, 0, output, outOff + this.bufOff, this.macSize);
				num2 += this.macSize;
			}
			else
			{
				byte[] array4 = new byte[this.macSize];
				Array.Copy(this.bufBlock, num, array4, 0, this.macSize);
				if (!Arrays.ConstantTimeAreEqual(this.macBlock, array4))
				{
					throw new InvalidCipherTextException("mac check in GCM failed");
				}
			}
			this.Reset(false);
			return num2;
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x000255B0 File Offset: 0x000237B0
		public virtual void Reset()
		{
			this.Reset(true);
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x000255BC File Offset: 0x000237BC
		private void Reset(bool clearMac)
		{
			this.cipher.Reset();
			this.S = new byte[16];
			this.S_at = new byte[16];
			this.S_atPre = new byte[16];
			this.atBlock = new byte[16];
			this.atBlockPos = 0;
			this.atLength = 0UL;
			this.atLengthPre = 0UL;
			this.counter = Arrays.Clone(this.J0);
			this.bufOff = 0;
			this.totalLength = 0UL;
			if (this.bufBlock != null)
			{
				Arrays.Fill(this.bufBlock, 0);
			}
			if (clearMac)
			{
				this.macBlock = null;
			}
			if (this.initialAssociatedText != null)
			{
				this.ProcessAadBytes(this.initialAssociatedText, 0, this.initialAssociatedText.Length);
			}
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x00025684 File Offset: 0x00023884
		private void gCTRBlock(byte[] block, byte[] output, int outOff)
		{
			byte[] nextCounterBlock = this.GetNextCounterBlock();
			GcmUtilities.Xor(nextCounterBlock, block);
			Array.Copy(nextCounterBlock, 0, output, outOff, 16);
			this.gHASHBlock(this.S, (!this.forEncryption) ? block : nextCounterBlock);
			this.totalLength += 16UL;
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x000256D8 File Offset: 0x000238D8
		private void gCTRPartial(byte[] buf, int off, int len, byte[] output, int outOff)
		{
			byte[] nextCounterBlock = this.GetNextCounterBlock();
			GcmUtilities.Xor(nextCounterBlock, buf, off, len);
			Array.Copy(nextCounterBlock, 0, output, outOff, len);
			this.gHASHPartial(this.S, (!this.forEncryption) ? buf : nextCounterBlock, 0, len);
			this.totalLength += (ulong)len;
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x00025730 File Offset: 0x00023930
		private void gHASH(byte[] Y, byte[] b, int len)
		{
			for (int i = 0; i < len; i += 16)
			{
				int len2 = Math.Min(len - i, 16);
				this.gHASHPartial(Y, b, i, len2);
			}
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x00025768 File Offset: 0x00023968
		private void gHASHBlock(byte[] Y, byte[] b)
		{
			GcmUtilities.Xor(Y, b);
			this.multiplier.MultiplyH(Y);
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00025780 File Offset: 0x00023980
		private void gHASHPartial(byte[] Y, byte[] b, int off, int len)
		{
			GcmUtilities.Xor(Y, b, off, len);
			this.multiplier.MultiplyH(Y);
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00025798 File Offset: 0x00023998
		private byte[] GetNextCounterBlock()
		{
			for (int i = 15; i >= 12; i--)
			{
				byte[] array = this.counter;
				int num = i;
				if ((array[num] += 1) != 0)
				{
					break;
				}
			}
			byte[] array2 = new byte[16];
			this.cipher.ProcessBlock(this.counter, 0, array2, 0);
			return array2;
		}

		// Token: 0x040005AE RID: 1454
		private const int BlockSize = 16;

		// Token: 0x040005AF RID: 1455
		private readonly IBlockCipher cipher;

		// Token: 0x040005B0 RID: 1456
		private readonly IGcmMultiplier multiplier;

		// Token: 0x040005B1 RID: 1457
		private IGcmExponentiator exp;

		// Token: 0x040005B2 RID: 1458
		private bool forEncryption;

		// Token: 0x040005B3 RID: 1459
		private int macSize;

		// Token: 0x040005B4 RID: 1460
		private byte[] nonce;

		// Token: 0x040005B5 RID: 1461
		private byte[] initialAssociatedText;

		// Token: 0x040005B6 RID: 1462
		private byte[] H;

		// Token: 0x040005B7 RID: 1463
		private byte[] J0;

		// Token: 0x040005B8 RID: 1464
		private byte[] bufBlock;

		// Token: 0x040005B9 RID: 1465
		private byte[] macBlock;

		// Token: 0x040005BA RID: 1466
		private byte[] S;

		// Token: 0x040005BB RID: 1467
		private byte[] S_at;

		// Token: 0x040005BC RID: 1468
		private byte[] S_atPre;

		// Token: 0x040005BD RID: 1469
		private byte[] counter;

		// Token: 0x040005BE RID: 1470
		private int bufOff;

		// Token: 0x040005BF RID: 1471
		private ulong totalLength;

		// Token: 0x040005C0 RID: 1472
		private byte[] atBlock;

		// Token: 0x040005C1 RID: 1473
		private int atBlockPos;

		// Token: 0x040005C2 RID: 1474
		private ulong atLength;

		// Token: 0x040005C3 RID: 1475
		private ulong atLengthPre;
	}
}
