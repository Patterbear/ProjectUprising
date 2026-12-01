using System;

namespace Org.BouncyCastle.Asn1.Misc
{
	// Token: 0x0200006C RID: 108
	public class NetscapeCertType : DerBitString
	{
		// Token: 0x06000171 RID: 369 RVA: 0x000071D8 File Offset: 0x000053D8
		public NetscapeCertType(DerBitString usage) : base(usage.GetBytes(), usage.PadBits)
		{
		}

		// Token: 0x06000172 RID: 370 RVA: 0x000071EC File Offset: 0x000053EC
		public override string ToString()
		{
			byte[] bytes = base.GetBytes();
			return "NetscapeCertType: 0x" + ((int)(bytes[0] & byte.MaxValue)).ToString("X");
		}

		// Token: 0x04000187 RID: 391
		public const int SslClient = 128;

		// Token: 0x04000188 RID: 392
		public const int SslServer = 64;

		// Token: 0x04000189 RID: 393
		public const int Smime = 32;

		// Token: 0x0400018A RID: 394
		public const int ObjectSigning = 16;

		// Token: 0x0400018B RID: 395
		public const int Reserved = 8;

		// Token: 0x0400018C RID: 396
		public const int SslCA = 4;

		// Token: 0x0400018D RID: 397
		public const int SmimeCA = 2;

		// Token: 0x0400018E RID: 398
		public const int ObjectSigningCA = 1;
	}
}
