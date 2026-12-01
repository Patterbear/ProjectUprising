using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x0200011A RID: 282
	public interface IAsymmetricCipherKeyPairGenerator
	{
		// Token: 0x06000561 RID: 1377
		void Init(KeyGenerationParameters parameters);

		// Token: 0x06000562 RID: 1378
		AsymmetricCipherKeyPair GenerateKeyPair();
	}
}
