using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000180 RID: 384
	public interface TlsAgreementCredentials : TlsCredentials
	{
		// Token: 0x060007CD RID: 1997
		byte[] GenerateAgreement(AsymmetricKeyParameter peerPublicKey);
	}
}
