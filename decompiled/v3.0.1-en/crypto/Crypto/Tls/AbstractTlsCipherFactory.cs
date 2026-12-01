using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200015C RID: 348
	public class AbstractTlsCipherFactory : TlsCipherFactory
	{
		// Token: 0x060006BD RID: 1725 RVA: 0x00027E28 File Offset: 0x00026028
		public virtual TlsCipher CreateCipher(TlsContext context, int encryptionAlgorithm, int macAlgorithm)
		{
			throw new TlsFatalAlert(80);
		}
	}
}
