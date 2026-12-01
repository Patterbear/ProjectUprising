using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x020000B4 RID: 180
	public class KeyUsage : DerBitString
	{
		// Token: 0x0600025F RID: 607 RVA: 0x0000BE50 File Offset: 0x0000A050
		private KeyUsage(DerBitString usage) : base(usage.GetBytes(), usage.PadBits)
		{
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000BE64 File Offset: 0x0000A064
		public new static KeyUsage GetInstance(object obj)
		{
			if (obj is KeyUsage)
			{
				return (KeyUsage)obj;
			}
			if (obj is X509Extension)
			{
				return KeyUsage.GetInstance(X509Extension.ConvertValueToObject((X509Extension)obj));
			}
			return new KeyUsage(DerBitString.GetInstance(obj));
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000BEA0 File Offset: 0x0000A0A0
		public override string ToString()
		{
			byte[] bytes = base.GetBytes();
			if (bytes.Length == 1)
			{
				return "KeyUsage: 0x" + ((int)(bytes[0] & byte.MaxValue)).ToString("X");
			}
			return "KeyUsage: 0x" + ((int)(bytes[1] & byte.MaxValue) << 8 | (int)(bytes[0] & byte.MaxValue)).ToString("X");
		}

		// Token: 0x04000312 RID: 786
		public const int DigitalSignature = 128;

		// Token: 0x04000313 RID: 787
		public const int NonRepudiation = 64;

		// Token: 0x04000314 RID: 788
		public const int KeyEncipherment = 32;

		// Token: 0x04000315 RID: 789
		public const int DataEncipherment = 16;

		// Token: 0x04000316 RID: 790
		public const int KeyAgreement = 8;

		// Token: 0x04000317 RID: 791
		public const int KeyCertSign = 4;

		// Token: 0x04000318 RID: 792
		public const int CrlSign = 2;

		// Token: 0x04000319 RID: 793
		public const int EncipherOnly = 1;

		// Token: 0x0400031A RID: 794
		public const int DecipherOnly = 32768;
	}
}
