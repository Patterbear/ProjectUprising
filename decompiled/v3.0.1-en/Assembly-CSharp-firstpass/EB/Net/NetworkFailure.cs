using System;

namespace EB.Net
{
	// Token: 0x02000405 RID: 1029
	public enum NetworkFailure
	{
		// Token: 0x040010BA RID: 4282
		None,
		// Token: 0x040010BB RID: 4283
		Unknown = -1,
		// Token: 0x040010BC RID: 4284
		BadUrl = -1000,
		// Token: 0x040010BD RID: 4285
		TimedOut = -1001,
		// Token: 0x040010BE RID: 4286
		CannotConnectToHost = -1004,
		// Token: 0x040010BF RID: 4287
		DNSLookupFailed = -1006,
		// Token: 0x040010C0 RID: 4288
		BadServerResponse = -1011,
		// Token: 0x040010C1 RID: 4289
		SecureConnectionFailed = -1200
	}
}
