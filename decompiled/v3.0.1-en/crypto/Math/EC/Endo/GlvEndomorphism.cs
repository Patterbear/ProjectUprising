using System;

namespace Org.BouncyCastle.Math.EC.Endo
{
	// Token: 0x020001E6 RID: 486
	public interface GlvEndomorphism : ECEndomorphism
	{
		// Token: 0x06000C81 RID: 3201
		BigInteger[] DecomposeScalar(BigInteger k);
	}
}
