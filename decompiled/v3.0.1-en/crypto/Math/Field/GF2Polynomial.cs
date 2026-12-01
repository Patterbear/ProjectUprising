using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.Field
{
	// Token: 0x02000201 RID: 513
	internal class GF2Polynomial : IPolynomial
	{
		// Token: 0x06000D9B RID: 3483 RVA: 0x0004C34C File Offset: 0x0004A54C
		internal GF2Polynomial(int[] exponents)
		{
			this.exponents = Arrays.Clone(exponents);
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000D9C RID: 3484 RVA: 0x0004C360 File Offset: 0x0004A560
		public virtual int Degree
		{
			get
			{
				return this.exponents[this.exponents.Length - 1];
			}
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x0004C374 File Offset: 0x0004A574
		public virtual int[] GetExponentsPresent()
		{
			return Arrays.Clone(this.exponents);
		}

		// Token: 0x06000D9E RID: 3486 RVA: 0x0004C384 File Offset: 0x0004A584
		public override bool Equals(object obj)
		{
			if (this == obj)
			{
				return true;
			}
			GF2Polynomial gf2Polynomial = obj as GF2Polynomial;
			return gf2Polynomial != null && Arrays.AreEqual(this.exponents, gf2Polynomial.exponents);
		}

		// Token: 0x06000D9F RID: 3487 RVA: 0x0004C3BC File Offset: 0x0004A5BC
		public override int GetHashCode()
		{
			return Arrays.GetHashCode(this.exponents);
		}

		// Token: 0x0400095C RID: 2396
		protected readonly int[] exponents;
	}
}
