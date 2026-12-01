using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000181 RID: 385
	public interface TlsAuthentication
	{
		// Token: 0x060007CE RID: 1998
		void NotifyServerCertificate(Certificate serverCertificate);

		// Token: 0x060007CF RID: 1999
		TlsCredentials GetClientCredentials(CertificateRequest certificateRequest);
	}
}
