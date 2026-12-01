using System;

namespace Org.BouncyCastle.Math.Field
{
	// Token: 0x02000204 RID: 516
	public interface IPolynomial
	{
		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000DA2 RID: 3490
		int Degree { get; }

		// Token: 0x06000DA3 RID: 3491
		int[] GetExponentsPresent();
	}
}
