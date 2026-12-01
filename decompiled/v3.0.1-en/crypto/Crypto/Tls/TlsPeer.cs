using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200019F RID: 415
	public interface TlsPeer
	{
		// Token: 0x06000885 RID: 2181
		bool ShouldUseGmtUnixTime();

		// Token: 0x06000886 RID: 2182
		void NotifySecureRenegotiation(bool secureRenegotiation);

		// Token: 0x06000887 RID: 2183
		TlsCompression GetCompression();

		// Token: 0x06000888 RID: 2184
		TlsCipher GetCipher();

		// Token: 0x06000889 RID: 2185
		void NotifyAlertRaised(byte alertLevel, byte alertDescription, string message, Exception cause);

		// Token: 0x0600088A RID: 2186
		void NotifyAlertReceived(byte alertLevel, byte alertDescription);

		// Token: 0x0600088B RID: 2187
		void NotifyHandshakeComplete();
	}
}
