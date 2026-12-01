using System;
using Org.BouncyCastle.Crypto.Utilities;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Digests
{
	// Token: 0x020000F9 RID: 249
	public class Sha384Digest : LongDigest
	{
		// Token: 0x06000440 RID: 1088 RVA: 0x0001A918 File Offset: 0x00018B18
		public Sha384Digest()
		{
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x0001A920 File Offset: 0x00018B20
		public Sha384Digest(Sha384Digest t) : base(t)
		{
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x0001A92C File Offset: 0x00018B2C
		public override string AlgorithmName
		{
			get
			{
				return "SHA-384";
			}
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x0001A934 File Offset: 0x00018B34
		public override int GetDigestSize()
		{
			return 48;
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x0001A938 File Offset: 0x00018B38
		public override int DoFinal(byte[] output, int outOff)
		{
			base.Finish();
			Pack.UInt64_To_BE(this.H1, output, outOff);
			Pack.UInt64_To_BE(this.H2, output, outOff + 8);
			Pack.UInt64_To_BE(this.H3, output, outOff + 16);
			Pack.UInt64_To_BE(this.H4, output, outOff + 24);
			Pack.UInt64_To_BE(this.H5, output, outOff + 32);
			Pack.UInt64_To_BE(this.H6, output, outOff + 40);
			this.Reset();
			return 48;
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x0001A9B0 File Offset: 0x00018BB0
		public override void Reset()
		{
			base.Reset();
			this.H1 = 14680500436340154072UL;
			this.H2 = 7105036623409894663UL;
			this.H3 = 10473403895298186519UL;
			this.H4 = 1526699215303891257UL;
			this.H5 = 7436329637833083697UL;
			this.H6 = 10282925794625328401UL;
			this.H7 = 15784041429090275239UL;
			this.H8 = 5167115440072839076UL;
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x0001AA3C File Offset: 0x00018C3C
		public override IMemoable Copy()
		{
			return new Sha384Digest(this);
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x0001AA44 File Offset: 0x00018C44
		public override void Reset(IMemoable other)
		{
			Sha384Digest t = (Sha384Digest)other;
			base.CopyIn(t);
		}

		// Token: 0x040004B6 RID: 1206
		private const int DigestLength = 48;
	}
}
