using System;

namespace Org.BouncyCastle.Crypto.Modes.Gcm
{
	// Token: 0x0200012D RID: 301
	public interface IGcmMultiplier
	{
		// Token: 0x060005C6 RID: 1478
		void Init(byte[] H);

		// Token: 0x060005C7 RID: 1479
		void MultiplyH(byte[] x);
	}
}
