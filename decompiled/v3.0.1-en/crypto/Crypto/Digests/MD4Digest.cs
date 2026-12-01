using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Digests
{
	// Token: 0x020000EF RID: 239
	public class MD4Digest : GeneralDigest
	{
		// Token: 0x06000387 RID: 903 RVA: 0x00011434 File Offset: 0x0000F634
		public MD4Digest()
		{
			this.Reset();
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00011450 File Offset: 0x0000F650
		public MD4Digest(MD4Digest t) : base(t)
		{
			this.CopyIn(t);
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00011470 File Offset: 0x0000F670
		private void CopyIn(MD4Digest t)
		{
			base.CopyIn(t);
			this.H1 = t.H1;
			this.H2 = t.H2;
			this.H3 = t.H3;
			this.H4 = t.H4;
			Array.Copy(t.X, 0, this.X, 0, t.X.Length);
			this.xOff = t.xOff;
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600038A RID: 906 RVA: 0x000114DC File Offset: 0x0000F6DC
		public override string AlgorithmName
		{
			get
			{
				return "MD4";
			}
		}

		// Token: 0x0600038B RID: 907 RVA: 0x000114E4 File Offset: 0x0000F6E4
		public override int GetDigestSize()
		{
			return 16;
		}

		// Token: 0x0600038C RID: 908 RVA: 0x000114E8 File Offset: 0x0000F6E8
		internal override void ProcessWord(byte[] input, int inOff)
		{
			this.X[this.xOff++] = ((int)(input[inOff] & byte.MaxValue) | (int)(input[inOff + 1] & byte.MaxValue) << 8 | (int)(input[inOff + 2] & byte.MaxValue) << 16 | (int)(input[inOff + 3] & byte.MaxValue) << 24);
			if (this.xOff == 16)
			{
				this.ProcessBlock();
			}
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00011558 File Offset: 0x0000F758
		internal override void ProcessLength(long bitLength)
		{
			if (this.xOff > 14)
			{
				this.ProcessBlock();
			}
			this.X[14] = (int)(bitLength & (long)((ulong)-1));
			this.X[15] = (int)((ulong)bitLength >> 32);
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0001158C File Offset: 0x0000F78C
		private void UnpackWord(int word, byte[] outBytes, int outOff)
		{
			outBytes[outOff] = (byte)word;
			outBytes[outOff + 1] = (byte)((uint)word >> 8);
			outBytes[outOff + 2] = (byte)((uint)word >> 16);
			outBytes[outOff + 3] = (byte)((uint)word >> 24);
		}

		// Token: 0x0600038F RID: 911 RVA: 0x000115B0 File Offset: 0x0000F7B0
		public override int DoFinal(byte[] output, int outOff)
		{
			base.Finish();
			this.UnpackWord(this.H1, output, outOff);
			this.UnpackWord(this.H2, output, outOff + 4);
			this.UnpackWord(this.H3, output, outOff + 8);
			this.UnpackWord(this.H4, output, outOff + 12);
			this.Reset();
			return 16;
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0001160C File Offset: 0x0000F80C
		public override void Reset()
		{
			base.Reset();
			this.H1 = 1732584193;
			this.H2 = -271733879;
			this.H3 = -1732584194;
			this.H4 = 271733878;
			this.xOff = 0;
			for (int num = 0; num != this.X.Length; num++)
			{
				this.X[num] = 0;
			}
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00011674 File Offset: 0x0000F874
		private int RotateLeft(int x, int n)
		{
			return x << n | (int)((uint)x >> 32 - n);
		}

		// Token: 0x06000392 RID: 914 RVA: 0x00011688 File Offset: 0x0000F888
		private int F(int u, int v, int w)
		{
			return (u & v) | (~u & w);
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00011694 File Offset: 0x0000F894
		private int G(int u, int v, int w)
		{
			return (u & v) | (u & w) | (v & w);
		}

		// Token: 0x06000394 RID: 916 RVA: 0x000116A4 File Offset: 0x0000F8A4
		private int H(int u, int v, int w)
		{
			return u ^ v ^ w;
		}

		// Token: 0x06000395 RID: 917 RVA: 0x000116AC File Offset: 0x0000F8AC
		internal override void ProcessBlock()
		{
			int num = this.H1;
			int num2 = this.H2;
			int num3 = this.H3;
			int num4 = this.H4;
			num = this.RotateLeft(num + this.F(num2, num3, num4) + this.X[0], 3);
			num4 = this.RotateLeft(num4 + this.F(num, num2, num3) + this.X[1], 7);
			num3 = this.RotateLeft(num3 + this.F(num4, num, num2) + this.X[2], 11);
			num2 = this.RotateLeft(num2 + this.F(num3, num4, num) + this.X[3], 19);
			num = this.RotateLeft(num + this.F(num2, num3, num4) + this.X[4], 3);
			num4 = this.RotateLeft(num4 + this.F(num, num2, num3) + this.X[5], 7);
			num3 = this.RotateLeft(num3 + this.F(num4, num, num2) + this.X[6], 11);
			num2 = this.RotateLeft(num2 + this.F(num3, num4, num) + this.X[7], 19);
			num = this.RotateLeft(num + this.F(num2, num3, num4) + this.X[8], 3);
			num4 = this.RotateLeft(num4 + this.F(num, num2, num3) + this.X[9], 7);
			num3 = this.RotateLeft(num3 + this.F(num4, num, num2) + this.X[10], 11);
			num2 = this.RotateLeft(num2 + this.F(num3, num4, num) + this.X[11], 19);
			num = this.RotateLeft(num + this.F(num2, num3, num4) + this.X[12], 3);
			num4 = this.RotateLeft(num4 + this.F(num, num2, num3) + this.X[13], 7);
			num3 = this.RotateLeft(num3 + this.F(num4, num, num2) + this.X[14], 11);
			num2 = this.RotateLeft(num2 + this.F(num3, num4, num) + this.X[15], 19);
			num = this.RotateLeft(num + this.G(num2, num3, num4) + this.X[0] + 1518500249, 3);
			num4 = this.RotateLeft(num4 + this.G(num, num2, num3) + this.X[4] + 1518500249, 5);
			num3 = this.RotateLeft(num3 + this.G(num4, num, num2) + this.X[8] + 1518500249, 9);
			num2 = this.RotateLeft(num2 + this.G(num3, num4, num) + this.X[12] + 1518500249, 13);
			num = this.RotateLeft(num + this.G(num2, num3, num4) + this.X[1] + 1518500249, 3);
			num4 = this.RotateLeft(num4 + this.G(num, num2, num3) + this.X[5] + 1518500249, 5);
			num3 = this.RotateLeft(num3 + this.G(num4, num, num2) + this.X[9] + 1518500249, 9);
			num2 = this.RotateLeft(num2 + this.G(num3, num4, num) + this.X[13] + 1518500249, 13);
			num = this.RotateLeft(num + this.G(num2, num3, num4) + this.X[2] + 1518500249, 3);
			num4 = this.RotateLeft(num4 + this.G(num, num2, num3) + this.X[6] + 1518500249, 5);
			num3 = this.RotateLeft(num3 + this.G(num4, num, num2) + this.X[10] + 1518500249, 9);
			num2 = this.RotateLeft(num2 + this.G(num3, num4, num) + this.X[14] + 1518500249, 13);
			num = this.RotateLeft(num + this.G(num2, num3, num4) + this.X[3] + 1518500249, 3);
			num4 = this.RotateLeft(num4 + this.G(num, num2, num3) + this.X[7] + 1518500249, 5);
			num3 = this.RotateLeft(num3 + this.G(num4, num, num2) + this.X[11] + 1518500249, 9);
			num2 = this.RotateLeft(num2 + this.G(num3, num4, num) + this.X[15] + 1518500249, 13);
			num = this.RotateLeft(num + this.H(num2, num3, num4) + this.X[0] + 1859775393, 3);
			num4 = this.RotateLeft(num4 + this.H(num, num2, num3) + this.X[8] + 1859775393, 9);
			num3 = this.RotateLeft(num3 + this.H(num4, num, num2) + this.X[4] + 1859775393, 11);
			num2 = this.RotateLeft(num2 + this.H(num3, num4, num) + this.X[12] + 1859775393, 15);
			num = this.RotateLeft(num + this.H(num2, num3, num4) + this.X[2] + 1859775393, 3);
			num4 = this.RotateLeft(num4 + this.H(num, num2, num3) + this.X[10] + 1859775393, 9);
			num3 = this.RotateLeft(num3 + this.H(num4, num, num2) + this.X[6] + 1859775393, 11);
			num2 = this.RotateLeft(num2 + this.H(num3, num4, num) + this.X[14] + 1859775393, 15);
			num = this.RotateLeft(num + this.H(num2, num3, num4) + this.X[1] + 1859775393, 3);
			num4 = this.RotateLeft(num4 + this.H(num, num2, num3) + this.X[9] + 1859775393, 9);
			num3 = this.RotateLeft(num3 + this.H(num4, num, num2) + this.X[5] + 1859775393, 11);
			num2 = this.RotateLeft(num2 + this.H(num3, num4, num) + this.X[13] + 1859775393, 15);
			num = this.RotateLeft(num + this.H(num2, num3, num4) + this.X[3] + 1859775393, 3);
			num4 = this.RotateLeft(num4 + this.H(num, num2, num3) + this.X[11] + 1859775393, 9);
			num3 = this.RotateLeft(num3 + this.H(num4, num, num2) + this.X[7] + 1859775393, 11);
			num2 = this.RotateLeft(num2 + this.H(num3, num4, num) + this.X[15] + 1859775393, 15);
			this.H1 += num;
			this.H2 += num2;
			this.H3 += num3;
			this.H4 += num4;
			this.xOff = 0;
			for (int num5 = 0; num5 != this.X.Length; num5++)
			{
				this.X[num5] = 0;
			}
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00011D6C File Offset: 0x0000FF6C
		public override IMemoable Copy()
		{
			return new MD4Digest(this);
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00011D74 File Offset: 0x0000FF74
		public override void Reset(IMemoable other)
		{
			MD4Digest t = (MD4Digest)other;
			this.CopyIn(t);
		}

		// Token: 0x04000440 RID: 1088
		private const int DigestLength = 16;

		// Token: 0x04000441 RID: 1089
		private const int S11 = 3;

		// Token: 0x04000442 RID: 1090
		private const int S12 = 7;

		// Token: 0x04000443 RID: 1091
		private const int S13 = 11;

		// Token: 0x04000444 RID: 1092
		private const int S14 = 19;

		// Token: 0x04000445 RID: 1093
		private const int S21 = 3;

		// Token: 0x04000446 RID: 1094
		private const int S22 = 5;

		// Token: 0x04000447 RID: 1095
		private const int S23 = 9;

		// Token: 0x04000448 RID: 1096
		private const int S24 = 13;

		// Token: 0x04000449 RID: 1097
		private const int S31 = 3;

		// Token: 0x0400044A RID: 1098
		private const int S32 = 9;

		// Token: 0x0400044B RID: 1099
		private const int S33 = 11;

		// Token: 0x0400044C RID: 1100
		private const int S34 = 15;

		// Token: 0x0400044D RID: 1101
		private int H1;

		// Token: 0x0400044E RID: 1102
		private int H2;

		// Token: 0x0400044F RID: 1103
		private int H3;

		// Token: 0x04000450 RID: 1104
		private int H4;

		// Token: 0x04000451 RID: 1105
		private int[] X = new int[16];

		// Token: 0x04000452 RID: 1106
		private int xOff;
	}
}
