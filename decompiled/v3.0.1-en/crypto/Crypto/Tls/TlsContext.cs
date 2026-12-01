using System;
using Org.BouncyCastle.Crypto.Prng;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200018A RID: 394
	public interface TlsContext
	{
		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060007FE RID: 2046
		IRandomGenerator NonceRandomGenerator { get; }

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060007FF RID: 2047
		SecureRandom SecureRandom { get; }

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000800 RID: 2048
		SecurityParameters SecurityParameters { get; }

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000801 RID: 2049
		bool IsServer { get; }

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000802 RID: 2050
		ProtocolVersion ClientVersion { get; }

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000803 RID: 2051
		ProtocolVersion ServerVersion { get; }
	}
}
