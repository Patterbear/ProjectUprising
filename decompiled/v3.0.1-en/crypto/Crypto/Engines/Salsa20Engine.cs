using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Utilities;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x02000113 RID: 275
	public class Salsa20Engine : IStreamCipher
	{
		// Token: 0x0600052D RID: 1325 RVA: 0x00021CBC File Offset: 0x0001FEBC
		public Salsa20Engine(int rounds)
		{
			if (rounds <= 0 || (rounds & 1) != 0)
			{
				throw new ArgumentException("'rounds' must be a positive, even number");
			}
			this.rounds = rounds;
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x00021D50 File Offset: 0x0001FF50
		public void Init(bool forEncryption, ICipherParameters parameters)
		{
			ParametersWithIV parametersWithIV = parameters as ParametersWithIV;
			if (parametersWithIV == null)
			{
				throw new ArgumentException(this.AlgorithmName + " Init requires an IV", "parameters");
			}
			byte[] iv = parametersWithIV.GetIV();
			if (iv == null || iv.Length != this.NonceSize)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					this.AlgorithmName,
					" requires exactly ",
					this.NonceSize,
					" bytes of IV"
				}));
			}
			KeyParameter keyParameter = parametersWithIV.Parameters as KeyParameter;
			if (keyParameter == null)
			{
				throw new ArgumentException(this.AlgorithmName + " Init requires a key", "parameters");
			}
			this.SetKey(keyParameter.GetKey(), iv);
			this.Reset();
			this.initialised = true;
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x00021E20 File Offset: 0x00020020
		protected virtual int NonceSize
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x00021E24 File Offset: 0x00020024
		public virtual string AlgorithmName
		{
			get
			{
				string text = "Salsa20";
				if (this.rounds != Salsa20Engine.DEFAULT_ROUNDS)
				{
					text = text + "/" + this.rounds;
				}
				return text;
			}
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x00021E60 File Offset: 0x00020060
		protected virtual void AdvanceCounter()
		{
			if ((this.engineState[8] += 1U) == 0U)
			{
				this.engineState[9] += 1U;
			}
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x00021E98 File Offset: 0x00020098
		public void ProcessBytes(byte[] inBytes, int inOff, int len, byte[] outBytes, int outOff)
		{
			if (!this.initialised)
			{
				throw new InvalidOperationException(this.AlgorithmName + " not initialised");
			}
			if (inOff + len > inBytes.Length)
			{
				throw new DataLengthException("input buffer too short");
			}
			if (outOff + len > outBytes.Length)
			{
				throw new DataLengthException("output buffer too short");
			}
			if (this.LimitExceeded((uint)len))
			{
				throw new MaxBytesExceededException("2^70 byte limit per IV would be exceeded; Change IV");
			}
			for (int i = 0; i < len; i++)
			{
				if (this.index == 0)
				{
					this.GenerateKeyStream(this.keyStream);
					this.AdvanceCounter();
				}
				outBytes[i + outOff] = (this.keyStream[this.index] ^ inBytes[i + inOff]);
				this.index = (this.index + 1 & 63);
			}
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x00021F68 File Offset: 0x00020168
		public void Reset()
		{
			this.index = 0;
			this.ResetLimitCounter();
			this.ResetCounter();
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x00021F80 File Offset: 0x00020180
		protected virtual void ResetCounter()
		{
			this.engineState[8] = (this.engineState[9] = 0U);
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x00021FA4 File Offset: 0x000201A4
		protected virtual void SetKey(byte[] keyBytes, byte[] ivBytes)
		{
			if (keyBytes.Length != 16 && keyBytes.Length != 32)
			{
				throw new ArgumentException(this.AlgorithmName + " requires 128 bit or 256 bit key");
			}
			int num = 0;
			this.engineState[1] = Pack.LE_To_UInt32(keyBytes, 0);
			this.engineState[2] = Pack.LE_To_UInt32(keyBytes, 4);
			this.engineState[3] = Pack.LE_To_UInt32(keyBytes, 8);
			this.engineState[4] = Pack.LE_To_UInt32(keyBytes, 12);
			byte[] bs;
			if (keyBytes.Length == 32)
			{
				bs = Salsa20Engine.sigma;
				num = 16;
			}
			else
			{
				bs = Salsa20Engine.tau;
			}
			this.engineState[11] = Pack.LE_To_UInt32(keyBytes, num);
			this.engineState[12] = Pack.LE_To_UInt32(keyBytes, num + 4);
			this.engineState[13] = Pack.LE_To_UInt32(keyBytes, num + 8);
			this.engineState[14] = Pack.LE_To_UInt32(keyBytes, num + 12);
			this.engineState[0] = Pack.LE_To_UInt32(bs, 0);
			this.engineState[5] = Pack.LE_To_UInt32(bs, 4);
			this.engineState[10] = Pack.LE_To_UInt32(bs, 8);
			this.engineState[15] = Pack.LE_To_UInt32(bs, 12);
			this.engineState[6] = Pack.LE_To_UInt32(ivBytes, 0);
			this.engineState[7] = Pack.LE_To_UInt32(ivBytes, 4);
			this.ResetCounter();
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x000220E4 File Offset: 0x000202E4
		protected virtual void GenerateKeyStream(byte[] output)
		{
			Salsa20Engine.SalsaCore(this.rounds, this.engineState, this.x);
			Pack.UInt32_To_LE(this.x, output, 0);
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x0002210C File Offset: 0x0002030C
		internal static void SalsaCore(int rounds, uint[] input, uint[] x)
		{
			if (input.Length != 16)
			{
				throw new ArgumentException();
			}
			if (x.Length != 16)
			{
				throw new ArgumentException();
			}
			if (rounds % 2 != 0)
			{
				throw new ArgumentException("Number of rounds must be even");
			}
			uint num = input[0];
			uint num2 = input[1];
			uint num3 = input[2];
			uint num4 = input[3];
			uint num5 = input[4];
			uint num6 = input[5];
			uint num7 = input[6];
			uint num8 = input[7];
			uint num9 = input[8];
			uint num10 = input[9];
			uint num11 = input[10];
			uint num12 = input[11];
			uint num13 = input[12];
			uint num14 = input[13];
			uint num15 = input[14];
			uint num16 = input[15];
			for (int i = rounds; i > 0; i -= 2)
			{
				num5 ^= Salsa20Engine.R(num + num13, 7);
				num9 ^= Salsa20Engine.R(num5 + num, 9);
				num13 ^= Salsa20Engine.R(num9 + num5, 13);
				num ^= Salsa20Engine.R(num13 + num9, 18);
				num10 ^= Salsa20Engine.R(num6 + num2, 7);
				num14 ^= Salsa20Engine.R(num10 + num6, 9);
				num2 ^= Salsa20Engine.R(num14 + num10, 13);
				num6 ^= Salsa20Engine.R(num2 + num14, 18);
				num15 ^= Salsa20Engine.R(num11 + num7, 7);
				num3 ^= Salsa20Engine.R(num15 + num11, 9);
				num7 ^= Salsa20Engine.R(num3 + num15, 13);
				num11 ^= Salsa20Engine.R(num7 + num3, 18);
				num4 ^= Salsa20Engine.R(num16 + num12, 7);
				num8 ^= Salsa20Engine.R(num4 + num16, 9);
				num12 ^= Salsa20Engine.R(num8 + num4, 13);
				num16 ^= Salsa20Engine.R(num12 + num8, 18);
				num2 ^= Salsa20Engine.R(num + num4, 7);
				num3 ^= Salsa20Engine.R(num2 + num, 9);
				num4 ^= Salsa20Engine.R(num3 + num2, 13);
				num ^= Salsa20Engine.R(num4 + num3, 18);
				num7 ^= Salsa20Engine.R(num6 + num5, 7);
				num8 ^= Salsa20Engine.R(num7 + num6, 9);
				num5 ^= Salsa20Engine.R(num8 + num7, 13);
				num6 ^= Salsa20Engine.R(num5 + num8, 18);
				num12 ^= Salsa20Engine.R(num11 + num10, 7);
				num9 ^= Salsa20Engine.R(num12 + num11, 9);
				num10 ^= Salsa20Engine.R(num9 + num12, 13);
				num11 ^= Salsa20Engine.R(num10 + num9, 18);
				num13 ^= Salsa20Engine.R(num16 + num15, 7);
				num14 ^= Salsa20Engine.R(num13 + num16, 9);
				num15 ^= Salsa20Engine.R(num14 + num13, 13);
				num16 ^= Salsa20Engine.R(num15 + num14, 18);
			}
			x[0] = num + input[0];
			x[1] = num2 + input[1];
			x[2] = num3 + input[2];
			x[3] = num4 + input[3];
			x[4] = num5 + input[4];
			x[5] = num6 + input[5];
			x[6] = num7 + input[6];
			x[7] = num8 + input[7];
			x[8] = num9 + input[8];
			x[9] = num10 + input[9];
			x[10] = num11 + input[10];
			x[11] = num12 + input[11];
			x[12] = num13 + input[12];
			x[13] = num14 + input[13];
			x[14] = num15 + input[14];
			x[15] = num16 + input[15];
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x00022448 File Offset: 0x00020648
		internal static uint R(uint x, int y)
		{
			return x << y | x >> 32 - y;
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0002245C File Offset: 0x0002065C
		private void ResetLimitCounter()
		{
			this.cW0 = 0U;
			this.cW1 = 0U;
			this.cW2 = 0U;
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x00022474 File Offset: 0x00020674
		private bool LimitExceeded(uint len)
		{
			uint num = this.cW0;
			this.cW0 += len;
			return this.cW0 < num && (this.cW1 += 1U) == 0U && ((this.cW2 += 1U) & 32U) != 0U;
		}

		// Token: 0x04000554 RID: 1364
		private const int StateSize = 16;

		// Token: 0x04000555 RID: 1365
		public static readonly int DEFAULT_ROUNDS = 20;

		// Token: 0x04000556 RID: 1366
		protected static readonly byte[] sigma = Strings.ToAsciiByteArray("expand 32-byte k");

		// Token: 0x04000557 RID: 1367
		protected static readonly byte[] tau = Strings.ToAsciiByteArray("expand 16-byte k");

		// Token: 0x04000558 RID: 1368
		protected int rounds;

		// Token: 0x04000559 RID: 1369
		private int index = 0;

		// Token: 0x0400055A RID: 1370
		internal uint[] engineState = new uint[16];

		// Token: 0x0400055B RID: 1371
		internal uint[] x = new uint[16];

		// Token: 0x0400055C RID: 1372
		private byte[] keyStream = new byte[64];

		// Token: 0x0400055D RID: 1373
		private bool initialised = false;

		// Token: 0x0400055E RID: 1374
		private uint cW0;

		// Token: 0x0400055F RID: 1375
		private uint cW1;

		// Token: 0x04000560 RID: 1376
		private uint cW2;
	}
}
