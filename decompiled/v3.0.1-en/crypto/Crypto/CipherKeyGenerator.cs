using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x020000E8 RID: 232
	public class CipherKeyGenerator
	{
		// Token: 0x0400040B RID: 1035
		protected internal SecureRandom random;

		// Token: 0x0400040C RID: 1036
		protected internal int strength;

		// Token: 0x0400040D RID: 1037
		private bool uninitialised;

		// Token: 0x0400040E RID: 1038
		private int defaultStrength;
	}
}
