using System;

namespace Org.BouncyCastle.Math.Field
{
	// Token: 0x02000203 RID: 515
	public interface IFiniteField
	{
		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000DA0 RID: 3488
		BigInteger Characteristic { get; }

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000DA1 RID: 3489
		int Dimension { get; }
	}
}
