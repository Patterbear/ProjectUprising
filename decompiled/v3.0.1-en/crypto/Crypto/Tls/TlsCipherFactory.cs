using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000184 RID: 388
	public interface TlsCipherFactory
	{
		// Token: 0x060007DA RID: 2010
		TlsCipher CreateCipher(TlsContext context, int encryptionAlgorithm, int macAlgorithm);
	}
}
