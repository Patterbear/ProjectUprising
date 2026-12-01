using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020001D4 RID: 468
	internal class SecP256R1FieldElement : ECFieldElement
	{
		// Token: 0x06000B81 RID: 2945 RVA: 0x00041414 File Offset: 0x0003F614
		public SecP256R1FieldElement(BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.CompareTo(SecP256R1FieldElement.Q) >= 0)
			{
				throw new ArgumentException("value invalid for SecP256R1FieldElement", "x");
			}
			this.x = SecP256R1Field.FromBigInteger(x);
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x00041468 File Offset: 0x0003F668
		protected internal SecP256R1FieldElement(uint[] x)
		{
			this.x = x;
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000B84 RID: 2948 RVA: 0x00041484 File Offset: 0x0003F684
		public override bool IsZero
		{
			get
			{
				return Nat256.IsZero(this.x);
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000B85 RID: 2949 RVA: 0x00041494 File Offset: 0x0003F694
		public override bool IsOne
		{
			get
			{
				return Nat256.IsOne(this.x);
			}
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x000414A4 File Offset: 0x0003F6A4
		public override bool TestBitZero()
		{
			return Nat256.GetBit(this.x, 0) == 1U;
		}

		// Token: 0x06000B87 RID: 2951 RVA: 0x000414B8 File Offset: 0x0003F6B8
		public override BigInteger ToBigInteger()
		{
			return Nat256.ToBigInteger(this.x);
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000B88 RID: 2952 RVA: 0x000414C8 File Offset: 0x0003F6C8
		public override int FieldSize
		{
			get
			{
				return SecP256R1FieldElement.Q.BitLength;
			}
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x000414D4 File Offset: 0x0003F6D4
		public override ECFieldElement Add(ECFieldElement b)
		{
			uint[] z = Nat256.Create();
			SecP256R1Field.Add(this.x, ((SecP256R1FieldElement)b).x, z);
			return new SecP256R1FieldElement(z);
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x00041504 File Offset: 0x0003F704
		public override ECFieldElement AddOne()
		{
			uint[] z = Nat256.Create();
			SecP256R1Field.AddOne(this.x, z);
			return new SecP256R1FieldElement(z);
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x0004152C File Offset: 0x0003F72C
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			uint[] z = Nat256.Create();
			SecP256R1Field.Subtract(this.x, ((SecP256R1FieldElement)b).x, z);
			return new SecP256R1FieldElement(z);
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x0004155C File Offset: 0x0003F75C
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			uint[] z = Nat256.Create();
			SecP256R1Field.Multiply(this.x, ((SecP256R1FieldElement)b).x, z);
			return new SecP256R1FieldElement(z);
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x0004158C File Offset: 0x0003F78C
		public override ECFieldElement Divide(ECFieldElement b)
		{
			uint[] z = Nat256.Create();
			Mod.Invert(SecP256R1Field.P, ((SecP256R1FieldElement)b).x, z);
			SecP256R1Field.Multiply(z, this.x, z);
			return new SecP256R1FieldElement(z);
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x000415C8 File Offset: 0x0003F7C8
		public override ECFieldElement Negate()
		{
			uint[] z = Nat256.Create();
			SecP256R1Field.Negate(this.x, z);
			return new SecP256R1FieldElement(z);
		}

		// Token: 0x06000B8F RID: 2959 RVA: 0x000415F0 File Offset: 0x0003F7F0
		public override ECFieldElement Square()
		{
			uint[] z = Nat256.Create();
			SecP256R1Field.Square(this.x, z);
			return new SecP256R1FieldElement(z);
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x00041618 File Offset: 0x0003F818
		public override ECFieldElement Invert()
		{
			uint[] z = Nat256.Create();
			Mod.Invert(SecP256R1Field.P, this.x, z);
			return new SecP256R1FieldElement(z);
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x00041644 File Offset: 0x0003F844
		public override ECFieldElement Sqrt()
		{
			uint[] y = this.x;
			if (Nat256.IsZero(y) || Nat256.IsOne(y))
			{
				return this;
			}
			uint[] array = Nat256.Create();
			uint[] array2 = Nat256.Create();
			SecP256R1Field.Square(y, array);
			SecP256R1Field.Multiply(array, y, array);
			SecP256R1Field.SquareN(array, 2, array2);
			SecP256R1Field.Multiply(array2, array, array2);
			SecP256R1Field.SquareN(array2, 4, array);
			SecP256R1Field.Multiply(array, array2, array);
			SecP256R1Field.SquareN(array, 8, array2);
			SecP256R1Field.Multiply(array2, array, array2);
			SecP256R1Field.SquareN(array2, 16, array);
			SecP256R1Field.Multiply(array, array2, array);
			SecP256R1Field.SquareN(array, 32, array);
			SecP256R1Field.Multiply(array, y, array);
			SecP256R1Field.SquareN(array, 96, array);
			SecP256R1Field.Multiply(array, y, array);
			SecP256R1Field.SquareN(array, 94, array);
			SecP256R1Field.Multiply(array, array, array2);
			return (!Nat256.Eq(y, array2)) ? null : new SecP256R1FieldElement(array);
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x00041718 File Offset: 0x0003F918
		public override bool Equals(object obj)
		{
			return this.Equals(obj as SecP256R1FieldElement);
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x00041728 File Offset: 0x0003F928
		public override bool Equals(ECFieldElement other)
		{
			return this.Equals(other as SecP256R1FieldElement);
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x00041738 File Offset: 0x0003F938
		public virtual bool Equals(SecP256R1FieldElement other)
		{
			return this == other || (other != null && Nat256.Eq(this.x, other.x));
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x0004175C File Offset: 0x0003F95C
		public override int GetHashCode()
		{
			return SecP256R1FieldElement.Q.GetHashCode() ^ Arrays.GetHashCode(this.x, 0, 8);
		}

		// Token: 0x040008F1 RID: 2289
		public static readonly BigInteger Q = SecP256R1Curve.q;

		// Token: 0x040008F2 RID: 2290
		protected internal readonly uint[] x;
	}
}
