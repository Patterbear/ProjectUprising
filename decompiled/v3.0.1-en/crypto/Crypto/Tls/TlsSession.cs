using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x020001A5 RID: 421
	public interface TlsSession
	{
		// Token: 0x060008CD RID: 2253
		SessionParameters ExportSessionParameters();

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060008CE RID: 2254
		byte[] SessionID { get; }

		// Token: 0x060008CF RID: 2255
		void Invalidate();
	}
}
