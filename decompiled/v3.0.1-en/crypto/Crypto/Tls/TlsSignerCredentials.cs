using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x020001A8 RID: 424
	public interface TlsSignerCredentials : TlsCredentials
	{
		// Token: 0x060008D7 RID: 2263
		byte[] GenerateCertificateSignature(byte[] hash);

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060008D8 RID: 2264
		SignatureAndHashAlgorithm SignatureAndHashAlgorithm { get; }
	}
}
