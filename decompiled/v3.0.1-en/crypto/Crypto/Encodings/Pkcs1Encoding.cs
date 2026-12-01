using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Encodings
{
	// Token: 0x02000109 RID: 265
	public class Pkcs1Encoding : IAsymmetricBlockCipher
	{
		// Token: 0x060004CC RID: 1228 RVA: 0x0001DBE4 File Offset: 0x0001BDE4
		public Pkcs1Encoding(IAsymmetricBlockCipher cipher)
		{
			this.engine = cipher;
			this.useStrictLength = Pkcs1Encoding.StrictLengthEnabled;
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x0001DC0C File Offset: 0x0001BE0C
		static Pkcs1Encoding()
		{
			string environmentVariable = Platform.GetEnvironmentVariable("Org.BouncyCastle.Pkcs1.Strict");
			Pkcs1Encoding.strictLengthEnabled = new bool[]
			{
				environmentVariable == null || environmentVariable.Equals("true")
			};
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060004CE RID: 1230 RVA: 0x0001DC48 File Offset: 0x0001BE48
		public static bool StrictLengthEnabled
		{
			get
			{
				return Pkcs1Encoding.strictLengthEnabled[0];
			}
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x0001DC54 File Offset: 0x0001BE54
		public void Init(bool forEncryption, ICipherParameters parameters)
		{
			AsymmetricKeyParameter asymmetricKeyParameter;
			if (parameters is ParametersWithRandom)
			{
				ParametersWithRandom parametersWithRandom = (ParametersWithRandom)parameters;
				this.random = parametersWithRandom.Random;
				asymmetricKeyParameter = (AsymmetricKeyParameter)parametersWithRandom.Parameters;
			}
			else
			{
				this.random = new SecureRandom();
				asymmetricKeyParameter = (AsymmetricKeyParameter)parameters;
			}
			this.engine.Init(forEncryption, parameters);
			this.forPrivateKey = asymmetricKeyParameter.IsPrivate;
			this.forEncryption = forEncryption;
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x0001DCC4 File Offset: 0x0001BEC4
		public int GetInputBlockSize()
		{
			int inputBlockSize = this.engine.GetInputBlockSize();
			return (!this.forEncryption) ? inputBlockSize : (inputBlockSize - 10);
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x0001DCF4 File Offset: 0x0001BEF4
		public int GetOutputBlockSize()
		{
			int outputBlockSize = this.engine.GetOutputBlockSize();
			return (!this.forEncryption) ? (outputBlockSize - 10) : outputBlockSize;
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x0001DD24 File Offset: 0x0001BF24
		public byte[] ProcessBlock(byte[] input, int inOff, int length)
		{
			return (!this.forEncryption) ? this.DecodeBlock(input, inOff, length) : this.EncodeBlock(input, inOff, length);
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x0001DD48 File Offset: 0x0001BF48
		private byte[] EncodeBlock(byte[] input, int inOff, int inLen)
		{
			if (inLen > this.GetInputBlockSize())
			{
				throw new ArgumentException("input data too large", "inLen");
			}
			byte[] array = new byte[this.engine.GetInputBlockSize()];
			if (this.forPrivateKey)
			{
				array[0] = 1;
				for (int num = 1; num != array.Length - inLen - 1; num++)
				{
					array[num] = byte.MaxValue;
				}
			}
			else
			{
				this.random.NextBytes(array);
				array[0] = 2;
				for (int num2 = 1; num2 != array.Length - inLen - 1; num2++)
				{
					while (array[num2] == 0)
					{
						array[num2] = (byte)this.random.NextInt();
					}
				}
			}
			array[array.Length - inLen - 1] = 0;
			Array.Copy(input, inOff, array, array.Length - inLen, inLen);
			return this.engine.ProcessBlock(array, 0, array.Length);
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x0001DE24 File Offset: 0x0001C024
		private static int CheckPkcs1Encoding(byte[] encoded, int pLen)
		{
			int num = 0;
			num |= (int)(encoded[0] ^ 2);
			int num2 = encoded.Length - (pLen + 1);
			for (int i = 1; i < num2; i++)
			{
				int num3 = (int)encoded[i];
				num3 |= num3 >> 1;
				num3 |= num3 >> 2;
				num3 |= num3 >> 4;
				num |= (num3 & 1) - 1;
			}
			num |= (int)encoded[encoded.Length - (pLen + 1)];
			num |= num >> 1;
			num |= num >> 2;
			num |= num >> 4;
			return ~((num & 1) - 1);
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x0001DE98 File Offset: 0x0001C098
		private byte[] DecodeBlockOrRandom(byte[] input, int inOff, int inLen)
		{
			if (!this.forPrivateKey)
			{
				throw new InvalidCipherTextException("sorry, this method is only for decryption, not for signing");
			}
			byte[] array = this.engine.ProcessBlock(input, inOff, inLen);
			byte[] array2;
			if (this.fallback == null)
			{
				array2 = new byte[this.pLen];
				this.random.NextBytes(array2);
			}
			else
			{
				array2 = this.fallback;
			}
			if (array.Length < this.GetOutputBlockSize())
			{
				throw new InvalidCipherTextException("block truncated");
			}
			if (this.useStrictLength && array.Length != this.engine.GetOutputBlockSize())
			{
				throw new InvalidCipherTextException("block incorrect size");
			}
			int num = Pkcs1Encoding.CheckPkcs1Encoding(array, this.pLen);
			byte[] array3 = new byte[this.pLen];
			for (int i = 0; i < this.pLen; i++)
			{
				array3[i] = (byte)(((int)array[i + (array.Length - this.pLen)] & ~num) | ((int)array2[i] & num));
			}
			return array3;
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x0001DF90 File Offset: 0x0001C190
		private byte[] DecodeBlock(byte[] input, int inOff, int inLen)
		{
			if (this.pLen != -1)
			{
				return this.DecodeBlockOrRandom(input, inOff, inLen);
			}
			byte[] array = this.engine.ProcessBlock(input, inOff, inLen);
			if (array.Length < this.GetOutputBlockSize())
			{
				throw new InvalidCipherTextException("block truncated");
			}
			byte b = array[0];
			if (b != 1 && b != 2)
			{
				throw new InvalidCipherTextException("unknown block type");
			}
			if (this.useStrictLength && array.Length != this.engine.GetOutputBlockSize())
			{
				throw new InvalidCipherTextException("block incorrect size");
			}
			int num;
			for (num = 1; num != array.Length; num++)
			{
				byte b2 = array[num];
				if (b2 == 0)
				{
					break;
				}
				if (b == 1 && b2 != 255)
				{
					throw new InvalidCipherTextException("block padding incorrect");
				}
			}
			num++;
			if (num > array.Length || num < 10)
			{
				throw new InvalidCipherTextException("no data in block");
			}
			byte[] array2 = new byte[array.Length - num];
			Array.Copy(array, num, array2, 0, array2.Length);
			return array2;
		}

		// Token: 0x04000503 RID: 1283
		public const string StrictLengthEnabledProperty = "Org.BouncyCastle.Pkcs1.Strict";

		// Token: 0x04000504 RID: 1284
		private const int HeaderLength = 10;

		// Token: 0x04000505 RID: 1285
		private static readonly bool[] strictLengthEnabled;

		// Token: 0x04000506 RID: 1286
		private SecureRandom random;

		// Token: 0x04000507 RID: 1287
		private IAsymmetricBlockCipher engine;

		// Token: 0x04000508 RID: 1288
		private bool forEncryption;

		// Token: 0x04000509 RID: 1289
		private bool forPrivateKey;

		// Token: 0x0400050A RID: 1290
		private bool useStrictLength;

		// Token: 0x0400050B RID: 1291
		private int pLen = -1;

		// Token: 0x0400050C RID: 1292
		private byte[] fallback = null;
	}
}
