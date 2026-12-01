using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020001D0 RID: 464
	internal class SecP256K1FieldElement : ECFieldElement
	{
		// Token: 0x06000B4C RID: 2892 RVA: 0x0004032C File Offset: 0x0003E52C
		public SecP256K1FieldElement(BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.CompareTo(SecP256K1FieldElement.Q) >= 0)
			{
				throw new ArgumentException("value invalid for SecP256K1FieldElement", "x");
			}
			this.x = SecP256K1Field.FromBigInteger(x);
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x00040380 File Offset: 0x0003E580
		protected internal SecP256K1FieldElement(uint[] x)
		{
			this.x = x;
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000B4F RID: 2895 RVA: 0x0004039C File Offset: 0x0003E59C
		public override bool IsZero
		{
			get
			{
				return Nat256.IsZero(this.x);
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000B50 RID: 2896 RVA: 0x000403AC File Offset: 0x0003E5AC
		public override bool IsOne
		{
			get
			{
				return Nat256.IsOne(this.x);
			}
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x000403BC File Offset: 0x0003E5BC
		public override bool TestBitZero()
		{
			return Nat256.GetBit(this.x, 0) == 1U;
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x000403D0 File Offset: 0x0003E5D0
		public override BigInteger ToBigInteger()
		{
			return Nat256.ToBigInteger(this.x);
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000B53 RID: 2899 RVA: 0x000403E0 File Offset: 0x0003E5E0
		public override int FieldSize
		{
			get
			{
				return SecP256K1FieldElement.Q.BitLength;
			}
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x000403EC File Offset: 0x0003E5EC
		public override ECFieldElement Add(ECFieldElement b)
		{
			uint[] z = Nat256.Create();
			SecP256K1Field.Add(this.x, ((SecP256K1FieldElement)b).x, z);
			return new SecP256K1FieldElement(z);
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x0004041C File Offset: 0x0003E61C
		public override ECFieldElement AddOne()
		{
			uint[] z = Nat256.Create();
			SecP256K1Field.AddOne(this.x, z);
			return new SecP256K1FieldElement(z);
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x00040444 File Offset: 0x0003E644
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			uint[] z = Nat256.Create();
			SecP256K1Field.Subtract(this.x, ((SecP256K1FieldElement)b).x, z);
			return new SecP256K1FieldElement(z);
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x00040474 File Offset: 0x0003E674
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			uint[] z = Nat256.Create();
			SecP256K1Field.Multiply(this.x, ((SecP256K1FieldElement)b).x, z);
			return new SecP256K1FieldElement(z);
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x000404A4 File Offset: 0x0003E6A4
		public override ECFieldElement Divide(ECFieldElement b)
		{
			uint[] z = Nat256.Create();
			Mod.Invert(SecP256K1Field.P, ((SecP256K1FieldElement)b).x, z);
			SecP256K1Field.Multiply(z, this.x, z);
			return new SecP256K1FieldElement(z);
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x000404E0 File Offset: 0x0003E6E0
		public override ECFieldElement Negate()
		{
			uint[] z = Nat256.Create();
			SecP256K1Field.Negate(this.x, z);
			return new SecP256K1FieldElement(z);
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x00040508 File Offset: 0x0003E708
		public override ECFieldElement Square()
		{
			uint[] z = Nat256.Create();
			SecP256K1Field.Square(this.x, z);
			return new SecP256K1FieldElement(z);
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x00040530 File Offset: 0x0003E730
		public override ECFieldElement Invert()
		{
			uint[] z = Nat256.Create();
			Mod.Invert(SecP256K1Field.P, this.x, z);
			return new SecP256K1FieldElement(z);
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x0004055C File Offset: 0x0003E75C
		public override ECFieldElement Sqrt()
		{
			uint[] y = this.x;
			if (Nat256.IsZero(y) || Nat256.IsOne(y))
			{
				return this;
			}
			uint[] array = Nat256.Create();
			SecP256K1Field.Square(y, array);
			SecP256K1Field.Multiply(array, y, array);
			uint[] array2 = Nat256.Create();
			SecP256K1Field.Square(array, array2);
			SecP256K1Field.Multiply(array2, y, array2);
			uint[] array3 = Nat256.Create();
			SecP256K1Field.SquareN(array2, 3, array3);
			SecP256K1Field.Multiply(array3, array2, array3);
			uint[] array4 = array3;
			SecP256K1Field.SquareN(array3, 3, array4);
			SecP256K1Field.Multiply(array4, array2, array4);
			uint[] array5 = array4;
			SecP256K1Field.SquareN(array4, 2, array5);
			SecP256K1Field.Multiply(array5, array, array5);
			uint[] array6 = Nat256.Create();
			SecP256K1Field.SquareN(array5, 11, array6);
			SecP256K1Field.Multiply(array6, array5, array6);
			uint[] array7 = array5;
			SecP256K1Field.SquareN(array6, 22, array7);
			SecP256K1Field.Multiply(array7, array6, array7);
			uint[] array8 = Nat256.Create();
			SecP256K1Field.SquareN(array7, 44, array8);
			SecP256K1Field.Multiply(array8, array7, array8);
			uint[] z = Nat256.Create();
			SecP256K1Field.SquareN(array8, 88, z);
			SecP256K1Field.Multiply(z, array8, z);
			uint[] z2 = array8;
			SecP256K1Field.SquareN(z, 44, z2);
			SecP256K1Field.Multiply(z2, array7, z2);
			uint[] array9 = array7;
			SecP256K1Field.SquareN(z2, 3, array9);
			SecP256K1Field.Multiply(array9, array2, array9);
			uint[] z3 = array9;
			SecP256K1Field.SquareN(z3, 23, z3);
			SecP256K1Field.Multiply(z3, array6, z3);
			SecP256K1Field.SquareN(z3, 6, z3);
			SecP256K1Field.Multiply(z3, array, z3);
			SecP256K1Field.SquareN(z3, 2, z3);
			uint[] array10 = array;
			SecP256K1Field.Square(z3, array10);
			return (!Nat256.Eq(y, array10)) ? null : new SecP256K1FieldElement(z3);
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x000406F8 File Offset: 0x0003E8F8
		public override bool Equals(object obj)
		{
			return this.Equals(obj as SecP256K1FieldElement);
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x00040708 File Offset: 0x0003E908
		public override bool Equals(ECFieldElement other)
		{
			return this.Equals(other as SecP256K1FieldElement);
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x00040718 File Offset: 0x0003E918
		public virtual bool Equals(SecP256K1FieldElement other)
		{
			return this == other || (other != null && Nat256.Eq(this.x, other.x));
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x0004073C File Offset: 0x0003E93C
		public override int GetHashCode()
		{
			return SecP256K1FieldElement.Q.GetHashCode() ^ Arrays.GetHashCode(this.x, 0, 8);
		}

		// Token: 0x040008E8 RID: 2280
		public static readonly BigInteger Q = SecP256K1Curve.q;

		// Token: 0x040008E9 RID: 2281
		protected internal readonly uint[] x;
	}
}
