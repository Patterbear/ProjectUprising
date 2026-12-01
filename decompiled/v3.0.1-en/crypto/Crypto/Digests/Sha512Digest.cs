using System;
using Org.BouncyCastle.Crypto.Utilities;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Digests
{
	// Token: 0x020000FB RID: 251
	public class Sha512Digest : LongDigest
	{
		// Token: 0x0600046C RID: 1132 RVA: 0x0001B72C File Offset: 0x0001992C
		public Sha512Digest()
		{
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x0001B734 File Offset: 0x00019934
		public Sha512Digest(Sha512Digest t) : base(t)
		{
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x0001B740 File Offset: 0x00019940
		public override string AlgorithmName
		{
			get
			{
				return "SHA-512";
			}
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x0001B748 File Offset: 0x00019948
		public override int GetDigestSize()
		{
			return 64;
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x0001B74C File Offset: 0x0001994C
		public override int DoFinal(byte[] output, int outOff)
		{
			base.Finish();
			Pack.UInt64_To_BE(this.H1, output, outOff);
			Pack.UInt64_To_BE(this.H2, output, outOff + 8);
			Pack.UInt64_To_BE(this.H3, output, outOff + 16);
			Pack.UInt64_To_BE(this.H4, output, outOff + 24);
			Pack.UInt64_To_BE(this.H5, output, outOff + 32);
			Pack.UInt64_To_BE(this.H6, output, outOff + 40);
			Pack.UInt64_To_BE(this.H7, output, outOff + 48);
			Pack.UInt64_To_BE(this.H8, output, outOff + 56);
			this.Reset();
			return 64;
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x0001B7E4 File Offset: 0x000199E4
		public override void Reset()
		{
			base.Reset();
			this.H1 = 7640891576956012808UL;
			this.H2 = 13503953896175478587UL;
			this.H3 = 4354685564936845355UL;
			this.H4 = 11912009170470909681UL;
			this.H5 = 5840696475078001361UL;
			this.H6 = 11170449401992604703UL;
			this.H7 = 2270897969802886507UL;
			this.H8 = 6620516959819538809UL;
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0001B870 File Offset: 0x00019A70
		public override IMemoable Copy()
		{
			return new Sha512Digest(this);
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x0001B878 File Offset: 0x00019A78
		public override void Reset(IMemoable other)
		{
			Sha512Digest t = (Sha512Digest)other;
			base.CopyIn(t);
		}

		// Token: 0x040004C5 RID: 1221
		private const int DigestLength = 64;
	}
}
