using System;

namespace Org.BouncyCastle.Math.Field
{
	// Token: 0x02000206 RID: 518
	internal class PrimeField : IFiniteField
	{
		// Token: 0x06000DA5 RID: 3493 RVA: 0x0004C3CC File Offset: 0x0004A5CC
		internal PrimeField(BigInteger characteristic)
		{
			this.characteristic = characteristic;
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000DA6 RID: 3494 RVA: 0x0004C3DC File Offset: 0x0004A5DC
		public virtual BigInteger Characteristic
		{
			get
			{
				return this.characteristic;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000DA7 RID: 3495 RVA: 0x0004C3E4 File Offset: 0x0004A5E4
		public virtual int Dimension
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x0004C3E8 File Offset: 0x0004A5E8
		public override bool Equals(object obj)
		{
			if (this == obj)
			{
				return true;
			}
			PrimeField primeField = obj as PrimeField;
			return primeField != null && this.characteristic.Equals(primeField.characteristic);
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x0004C420 File Offset: 0x0004A620
		public override int GetHashCode()
		{
			return this.characteristic.GetHashCode();
		}

		// Token: 0x0400095D RID: 2397
		protected readonly BigInteger characteristic;
	}
}
