using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.Field
{
	// Token: 0x02000200 RID: 512
	internal class GenericPolynomialExtensionField : IExtensionField, IFiniteField, IPolynomialExtensionField
	{
		// Token: 0x06000D95 RID: 3477 RVA: 0x0004C290 File Offset: 0x0004A490
		internal GenericPolynomialExtensionField(IFiniteField subfield, IPolynomial polynomial)
		{
			this.subfield = subfield;
			this.minimalPolynomial = polynomial;
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000D96 RID: 3478 RVA: 0x0004C2A8 File Offset: 0x0004A4A8
		public virtual BigInteger Characteristic
		{
			get
			{
				return this.subfield.Characteristic;
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000D97 RID: 3479 RVA: 0x0004C2B8 File Offset: 0x0004A4B8
		public virtual int Dimension
		{
			get
			{
				return this.subfield.Dimension * this.minimalPolynomial.Degree;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000D98 RID: 3480 RVA: 0x0004C2D4 File Offset: 0x0004A4D4
		public virtual IPolynomial MinimalPolynomial
		{
			get
			{
				return this.minimalPolynomial;
			}
		}

		// Token: 0x06000D99 RID: 3481 RVA: 0x0004C2DC File Offset: 0x0004A4DC
		public override bool Equals(object obj)
		{
			if (this == obj)
			{
				return true;
			}
			GenericPolynomialExtensionField genericPolynomialExtensionField = obj as GenericPolynomialExtensionField;
			return genericPolynomialExtensionField != null && this.subfield.Equals(genericPolynomialExtensionField.subfield) && this.minimalPolynomial.Equals(genericPolynomialExtensionField.minimalPolynomial);
		}

		// Token: 0x06000D9A RID: 3482 RVA: 0x0004C32C File Offset: 0x0004A52C
		public override int GetHashCode()
		{
			return this.subfield.GetHashCode() ^ Integers.RotateLeft(this.minimalPolynomial.GetHashCode(), 16);
		}

		// Token: 0x0400095A RID: 2394
		protected readonly IFiniteField subfield;

		// Token: 0x0400095B RID: 2395
		protected readonly IPolynomial minimalPolynomial;
	}
}
