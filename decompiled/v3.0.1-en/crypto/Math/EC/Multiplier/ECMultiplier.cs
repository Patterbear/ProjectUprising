using System;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	// Token: 0x020001F2 RID: 498
	public interface ECMultiplier
	{
		// Token: 0x06000D3B RID: 3387
		ECPoint Multiply(ECPoint p, BigInteger k);
	}
}
