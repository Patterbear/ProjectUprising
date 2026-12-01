using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x020001E1 RID: 481
	public abstract class ECFieldElement
	{
		// Token: 0x06000C3B RID: 3131
		public abstract BigInteger ToBigInteger();

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000C3C RID: 3132
		public abstract int FieldSize { get; }

		// Token: 0x06000C3D RID: 3133
		public abstract ECFieldElement Add(ECFieldElement b);

		// Token: 0x06000C3E RID: 3134
		public abstract ECFieldElement AddOne();

		// Token: 0x06000C3F RID: 3135
		public abstract ECFieldElement Subtract(ECFieldElement b);

		// Token: 0x06000C40 RID: 3136
		public abstract ECFieldElement Multiply(ECFieldElement b);

		// Token: 0x06000C41 RID: 3137
		public abstract ECFieldElement Divide(ECFieldElement b);

		// Token: 0x06000C42 RID: 3138
		public abstract ECFieldElement Negate();

		// Token: 0x06000C43 RID: 3139
		public abstract ECFieldElement Square();

		// Token: 0x06000C44 RID: 3140
		public abstract ECFieldElement Invert();

		// Token: 0x06000C45 RID: 3141
		public abstract ECFieldElement Sqrt();

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000C46 RID: 3142 RVA: 0x00044D7C File Offset: 0x00042F7C
		public virtual int BitLength
		{
			get
			{
				return this.ToBigInteger().BitLength;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000C47 RID: 3143 RVA: 0x00044D8C File Offset: 0x00042F8C
		public virtual bool IsOne
		{
			get
			{
				return this.BitLength == 1;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000C48 RID: 3144 RVA: 0x00044D98 File Offset: 0x00042F98
		public virtual bool IsZero
		{
			get
			{
				return 0 == this.ToBigInteger().SignValue;
			}
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x00044DA8 File Offset: 0x00042FA8
		public virtual ECFieldElement MultiplyMinusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			return this.Multiply(b).Subtract(x.Multiply(y));
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x00044DC0 File Offset: 0x00042FC0
		public virtual ECFieldElement MultiplyPlusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			return this.Multiply(b).Add(x.Multiply(y));
		}

		// Token: 0x06000C4B RID: 3147 RVA: 0x00044DD8 File Offset: 0x00042FD8
		public virtual ECFieldElement SquarePlusProduct(ECFieldElement x, ECFieldElement y)
		{
			return this.Square().Add(x.Multiply(y));
		}

		// Token: 0x06000C4C RID: 3148 RVA: 0x00044DEC File Offset: 0x00042FEC
		public virtual bool TestBitZero()
		{
			return this.ToBigInteger().TestBit(0);
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x00044DFC File Offset: 0x00042FFC
		public override bool Equals(object obj)
		{
			return this.Equals(obj as ECFieldElement);
		}

		// Token: 0x06000C4E RID: 3150 RVA: 0x00044E0C File Offset: 0x0004300C
		public virtual bool Equals(ECFieldElement other)
		{
			return this == other || (other != null && this.ToBigInteger().Equals(other.ToBigInteger()));
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x00044E30 File Offset: 0x00043030
		public override int GetHashCode()
		{
			return this.ToBigInteger().GetHashCode();
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x00044E40 File Offset: 0x00043040
		public override string ToString()
		{
			return this.ToBigInteger().ToString(16);
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x00044E50 File Offset: 0x00043050
		public virtual byte[] GetEncoded()
		{
			return BigIntegers.AsUnsignedByteArray((this.FieldSize + 7) / 8, this.ToBigInteger());
		}
	}
}
