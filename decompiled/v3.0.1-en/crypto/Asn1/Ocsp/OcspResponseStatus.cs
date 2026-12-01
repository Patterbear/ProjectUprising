using System;

namespace Org.BouncyCastle.Asn1.Ocsp
{
	// Token: 0x02000072 RID: 114
	public class OcspResponseStatus : DerEnumerated
	{
		// Token: 0x0600017F RID: 383 RVA: 0x0000780C File Offset: 0x00005A0C
		public OcspResponseStatus(DerEnumerated value) : base(value.Value.IntValue)
		{
		}

		// Token: 0x040001B6 RID: 438
		public const int Successful = 0;

		// Token: 0x040001B7 RID: 439
		public const int MalformedRequest = 1;

		// Token: 0x040001B8 RID: 440
		public const int InternalError = 2;

		// Token: 0x040001B9 RID: 441
		public const int TryLater = 3;

		// Token: 0x040001BA RID: 442
		public const int SignatureRequired = 5;

		// Token: 0x040001BB RID: 443
		public const int Unauthorized = 6;
	}
}
