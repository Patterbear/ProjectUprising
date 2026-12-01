using System;
using System.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200019B RID: 411
	public interface TlsKeyExchange
	{
		// Token: 0x0600086C RID: 2156
		void Init(TlsContext context);

		// Token: 0x0600086D RID: 2157
		void SkipServerCredentials();

		// Token: 0x0600086E RID: 2158
		void ProcessServerCertificate(Certificate serverCertificate);

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600086F RID: 2159
		bool RequiresServerKeyExchange { get; }

		// Token: 0x06000870 RID: 2160
		void SkipServerKeyExchange();

		// Token: 0x06000871 RID: 2161
		void ProcessServerKeyExchange(Stream input);

		// Token: 0x06000872 RID: 2162
		void ValidateCertificateRequest(CertificateRequest certificateRequest);

		// Token: 0x06000873 RID: 2163
		void SkipClientCredentials();

		// Token: 0x06000874 RID: 2164
		void ProcessClientCredentials(TlsCredentials clientCredentials);

		// Token: 0x06000875 RID: 2165
		void GenerateClientKeyExchange(Stream output);

		// Token: 0x06000876 RID: 2166
		byte[] GeneratePremasterSecret();
	}
}
