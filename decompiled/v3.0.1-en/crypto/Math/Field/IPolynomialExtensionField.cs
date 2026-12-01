using System;

namespace Org.BouncyCastle.Math.Field
{
	// Token: 0x02000205 RID: 517
	public interface IPolynomialExtensionField : IExtensionField, IFiniteField
	{
		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000DA4 RID: 3492
		IPolynomial MinimalPolynomial { get; }
	}
}
