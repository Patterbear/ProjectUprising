using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200019A RID: 410
	public interface TlsHandshakeHash : IDigest
	{
		// Token: 0x06000865 RID: 2149
		void Init(TlsContext context);

		// Token: 0x06000866 RID: 2150
		TlsHandshakeHash NotifyPrfDetermined();

		// Token: 0x06000867 RID: 2151
		void TrackHashAlgorithm(byte hashAlgorithm);

		// Token: 0x06000868 RID: 2152
		void SealHashAlgorithms();

		// Token: 0x06000869 RID: 2153
		TlsHandshakeHash StopTracking();

		// Token: 0x0600086A RID: 2154
		IDigest ForkPrfHash();

		// Token: 0x0600086B RID: 2155
		byte[] GetFinalHash(byte hashAlgorithm);
	}
}
