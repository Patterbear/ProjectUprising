using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x020001A7 RID: 423
	public interface TlsSigner
	{
		// Token: 0x060008D4 RID: 2260
		void Init(TlsContext context);

		// Token: 0x060008D5 RID: 2261
		ISigner CreateVerifyer(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter publicKey);

		// Token: 0x060008D6 RID: 2262
		bool IsValidPublicKey(AsymmetricKeyParameter publicKey);
	}
}
