using System;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Utilities;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Digests
{
	// Token: 0x020000EC RID: 236
	public class Gost3411Digest : IDigest, IMemoable
	{
		// Token: 0x0600034A RID: 842 RVA: 0x0000FDCC File Offset: 0x0000DFCC
		public Gost3411Digest()
		{
			this.sBox = Gost28147Engine.GetSBox("D-A");
			this.cipher.Init(true, new ParametersWithSBox(null, this.sBox));
			this.Reset();
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0000FECC File Offset: 0x0000E0CC
		public Gost3411Digest(Gost3411Digest t)
		{
			this.Reset(t);
		}

		// Token: 0x0600034D RID: 845 RVA: 0x0000FFC0 File Offset: 0x0000E1C0
		private static byte[][] MakeC()
		{
			byte[][] array = new byte[4][];
			for (int i = 0; i < 4; i++)
			{
				array[i] = new byte[32];
			}
			return array;
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600034E RID: 846 RVA: 0x0000FFF4 File Offset: 0x0000E1F4
		public string AlgorithmName
		{
			get
			{
				return "Gost3411";
			}
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0000FFFC File Offset: 0x0000E1FC
		public int GetDigestSize()
		{
			return 32;
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00010000 File Offset: 0x0000E200
		public void Update(byte input)
		{
			this.xBuf[this.xBufOff++] = input;
			if (this.xBufOff == this.xBuf.Length)
			{
				this.sumByteArray(this.xBuf);
				this.processBlock(this.xBuf, 0);
				this.xBufOff = 0;
			}
			this.byteCount += 1UL;
		}

		// Token: 0x06000351 RID: 849 RVA: 0x00010068 File Offset: 0x0000E268
		public void BlockUpdate(byte[] input, int inOff, int length)
		{
			while (this.xBufOff != 0 && length > 0)
			{
				this.Update(input[inOff]);
				inOff++;
				length--;
			}
			while (length > this.xBuf.Length)
			{
				Array.Copy(input, inOff, this.xBuf, 0, this.xBuf.Length);
				this.sumByteArray(this.xBuf);
				this.processBlock(this.xBuf, 0);
				inOff += this.xBuf.Length;
				length -= this.xBuf.Length;
				this.byteCount += (ulong)this.xBuf.Length;
			}
			while (length > 0)
			{
				this.Update(input[inOff]);
				inOff++;
				length--;
			}
		}

		// Token: 0x06000352 RID: 850 RVA: 0x00010130 File Offset: 0x0000E330
		private byte[] P(byte[] input)
		{
			int num = 0;
			for (int i = 0; i < 8; i++)
			{
				this.K[num++] = input[i];
				this.K[num++] = input[8 + i];
				this.K[num++] = input[16 + i];
				this.K[num++] = input[24 + i];
			}
			return this.K;
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0001019C File Offset: 0x0000E39C
		private byte[] A(byte[] input)
		{
			for (int i = 0; i < 8; i++)
			{
				this.a[i] = (input[i] ^ input[i + 8]);
			}
			Array.Copy(input, 8, input, 0, 24);
			Array.Copy(this.a, 0, input, 24, 8);
			return input;
		}

		// Token: 0x06000354 RID: 852 RVA: 0x000101EC File Offset: 0x0000E3EC
		private void E(byte[] key, byte[] s, int sOff, byte[] input, int inOff)
		{
			this.cipher.Init(true, new KeyParameter(key));
			this.cipher.ProcessBlock(input, inOff, s, sOff);
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00010214 File Offset: 0x0000E414
		private void fw(byte[] input)
		{
			Gost3411Digest.cpyBytesToShort(input, this.wS);
			this.w_S[15] = (this.wS[0] ^ this.wS[1] ^ this.wS[2] ^ this.wS[3] ^ this.wS[12] ^ this.wS[15]);
			Array.Copy(this.wS, 1, this.w_S, 0, 15);
			Gost3411Digest.cpyShortToBytes(this.w_S, input);
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00010290 File Offset: 0x0000E490
		private void processBlock(byte[] input, int inOff)
		{
			Array.Copy(input, inOff, this.M, 0, 32);
			this.H.CopyTo(this.U, 0);
			this.M.CopyTo(this.V, 0);
			for (int i = 0; i < 32; i++)
			{
				this.W[i] = (this.U[i] ^ this.V[i]);
			}
			this.E(this.P(this.W), this.S, 0, this.H, 0);
			for (int j = 1; j < 4; j++)
			{
				byte[] array = this.A(this.U);
				for (int k = 0; k < 32; k++)
				{
					this.U[k] = (array[k] ^ this.C[j][k]);
				}
				this.V = this.A(this.A(this.V));
				for (int l = 0; l < 32; l++)
				{
					this.W[l] = (this.U[l] ^ this.V[l]);
				}
				this.E(this.P(this.W), this.S, j * 8, this.H, j * 8);
			}
			for (int m = 0; m < 12; m++)
			{
				this.fw(this.S);
			}
			for (int n = 0; n < 32; n++)
			{
				this.S[n] = (this.S[n] ^ this.M[n]);
			}
			this.fw(this.S);
			for (int num = 0; num < 32; num++)
			{
				this.S[num] = (this.H[num] ^ this.S[num]);
			}
			for (int num2 = 0; num2 < 61; num2++)
			{
				this.fw(this.S);
			}
			Array.Copy(this.S, 0, this.H, 0, this.H.Length);
		}

		// Token: 0x06000357 RID: 855 RVA: 0x000104AC File Offset: 0x0000E6AC
		private void finish()
		{
			ulong n = this.byteCount * 8UL;
			Pack.UInt64_To_LE(n, this.L);
			while (this.xBufOff != 0)
			{
				this.Update(0);
			}
			this.processBlock(this.L, 0);
			this.processBlock(this.Sum, 0);
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00010500 File Offset: 0x0000E700
		public int DoFinal(byte[] output, int outOff)
		{
			this.finish();
			this.H.CopyTo(output, outOff);
			this.Reset();
			return 32;
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00010520 File Offset: 0x0000E720
		public void Reset()
		{
			this.byteCount = 0UL;
			this.xBufOff = 0;
			Array.Clear(this.H, 0, this.H.Length);
			Array.Clear(this.L, 0, this.L.Length);
			Array.Clear(this.M, 0, this.M.Length);
			Array.Clear(this.C[1], 0, this.C[1].Length);
			Array.Clear(this.C[3], 0, this.C[3].Length);
			Array.Clear(this.Sum, 0, this.Sum.Length);
			Array.Clear(this.xBuf, 0, this.xBuf.Length);
			Gost3411Digest.C2.CopyTo(this.C[2], 0);
		}

		// Token: 0x0600035A RID: 858 RVA: 0x000105E4 File Offset: 0x0000E7E4
		private void sumByteArray(byte[] input)
		{
			int num = 0;
			for (int num2 = 0; num2 != this.Sum.Length; num2++)
			{
				int num3 = (int)((this.Sum[num2] & byte.MaxValue) + (input[num2] & byte.MaxValue)) + num;
				this.Sum[num2] = (byte)num3;
				num = num3 >> 8;
			}
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00010638 File Offset: 0x0000E838
		private static void cpyBytesToShort(byte[] S, short[] wS)
		{
			for (int i = 0; i < S.Length / 2; i++)
			{
				wS[i] = (short)(((int)S[i * 2 + 1] << 8 & 65280) | (int)(S[i * 2] & byte.MaxValue));
			}
		}

		// Token: 0x0600035C RID: 860 RVA: 0x0001067C File Offset: 0x0000E87C
		private static void cpyShortToBytes(short[] wS, byte[] S)
		{
			for (int i = 0; i < S.Length / 2; i++)
			{
				S[i * 2 + 1] = (byte)(wS[i] >> 8);
				S[i * 2] = (byte)wS[i];
			}
		}

		// Token: 0x0600035D RID: 861 RVA: 0x000106B8 File Offset: 0x0000E8B8
		public int GetByteLength()
		{
			return 32;
		}

		// Token: 0x0600035E RID: 862 RVA: 0x000106BC File Offset: 0x0000E8BC
		public IMemoable Copy()
		{
			return new Gost3411Digest(this);
		}

		// Token: 0x0600035F RID: 863 RVA: 0x000106C4 File Offset: 0x0000E8C4
		public void Reset(IMemoable other)
		{
			Gost3411Digest gost3411Digest = (Gost3411Digest)other;
			this.sBox = gost3411Digest.sBox;
			this.cipher.Init(true, new ParametersWithSBox(null, this.sBox));
			this.Reset();
			Array.Copy(gost3411Digest.H, 0, this.H, 0, gost3411Digest.H.Length);
			Array.Copy(gost3411Digest.L, 0, this.L, 0, gost3411Digest.L.Length);
			Array.Copy(gost3411Digest.M, 0, this.M, 0, gost3411Digest.M.Length);
			Array.Copy(gost3411Digest.Sum, 0, this.Sum, 0, gost3411Digest.Sum.Length);
			Array.Copy(gost3411Digest.C[1], 0, this.C[1], 0, gost3411Digest.C[1].Length);
			Array.Copy(gost3411Digest.C[2], 0, this.C[2], 0, gost3411Digest.C[2].Length);
			Array.Copy(gost3411Digest.C[3], 0, this.C[3], 0, gost3411Digest.C[3].Length);
			Array.Copy(gost3411Digest.xBuf, 0, this.xBuf, 0, gost3411Digest.xBuf.Length);
			this.xBufOff = gost3411Digest.xBufOff;
			this.byteCount = gost3411Digest.byteCount;
		}

		// Token: 0x04000413 RID: 1043
		private const int DIGEST_LENGTH = 32;

		// Token: 0x04000414 RID: 1044
		private byte[] H = new byte[32];

		// Token: 0x04000415 RID: 1045
		private byte[] L = new byte[32];

		// Token: 0x04000416 RID: 1046
		private byte[] M = new byte[32];

		// Token: 0x04000417 RID: 1047
		private byte[] Sum = new byte[32];

		// Token: 0x04000418 RID: 1048
		private byte[][] C = Gost3411Digest.MakeC();

		// Token: 0x04000419 RID: 1049
		private byte[] xBuf = new byte[32];

		// Token: 0x0400041A RID: 1050
		private int xBufOff;

		// Token: 0x0400041B RID: 1051
		private ulong byteCount;

		// Token: 0x0400041C RID: 1052
		private readonly IBlockCipher cipher = new Gost28147Engine();

		// Token: 0x0400041D RID: 1053
		private byte[] sBox;

		// Token: 0x0400041E RID: 1054
		private byte[] K = new byte[32];

		// Token: 0x0400041F RID: 1055
		private byte[] a = new byte[8];

		// Token: 0x04000420 RID: 1056
		internal short[] wS = new short[16];

		// Token: 0x04000421 RID: 1057
		internal short[] w_S = new short[16];

		// Token: 0x04000422 RID: 1058
		internal byte[] S = new byte[32];

		// Token: 0x04000423 RID: 1059
		internal byte[] U = new byte[32];

		// Token: 0x04000424 RID: 1060
		internal byte[] V = new byte[32];

		// Token: 0x04000425 RID: 1061
		internal byte[] W = new byte[32];

		// Token: 0x04000426 RID: 1062
		private static readonly byte[] C2 = new byte[]
		{
			0,
			byte.MaxValue,
			0,
			byte.MaxValue,
			0,
			byte.MaxValue,
			0,
			byte.MaxValue,
			byte.MaxValue,
			0,
			byte.MaxValue,
			0,
			byte.MaxValue,
			0,
			byte.MaxValue,
			0,
			0,
			byte.MaxValue,
			byte.MaxValue,
			0,
			byte.MaxValue,
			0,
			0,
			byte.MaxValue,
			byte.MaxValue,
			0,
			0,
			0,
			byte.MaxValue,
			byte.MaxValue,
			0,
			byte.MaxValue
		};
	}
}
