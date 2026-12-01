using System;

namespace Org.BouncyCastle.Crypto.Modes.Gcm
{
	// Token: 0x0200012C RID: 300
	public interface IGcmExponentiator
	{
		// Token: 0x060005C4 RID: 1476
		void Init(byte[] x);

		// Token: 0x060005C5 RID: 1477
		void ExponentiateX(long pow, byte[] output);
	}
}
