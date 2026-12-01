using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020001C4 RID: 452
	internal class SecP192R1FieldElement : ECFieldElement
	{
		// Token: 0x06000AAC RID: 2732 RVA: 0x0003D570 File Offset: 0x0003B770
		public SecP192R1FieldElement(BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.CompareTo(SecP192R1FieldElement.Q) >= 0)
			{
				throw new ArgumentException("value invalid for SecP192R1FieldElement", "x");
			}
			this.x = SecP192R1Field.FromBigInteger(x);
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x0003D5C4 File Offset: 0x0003B7C4
		protected internal SecP192R1FieldElement(uint[] x)
		{
			this.x = x;
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000AAF RID: 2735 RVA: 0x0003D5E0 File Offset: 0x0003B7E0
		public override bool IsZero
		{
			get
			{
				return Nat192.IsZero(this.x);
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000AB0 RID: 2736 RVA: 0x0003D5F0 File Offset: 0x0003B7F0
		public override bool IsOne
		{
			get
			{
				return Nat192.IsOne(this.x);
			}
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x0003D600 File Offset: 0x0003B800
		public override bool TestBitZero()
		{
			return Nat192.GetBit(this.x, 0) == 1U;
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x0003D614 File Offset: 0x0003B814
		public override BigInteger ToBigInteger()
		{
			return Nat192.ToBigInteger(this.x);
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000AB3 RID: 2739 RVA: 0x0003D624 File Offset: 0x0003B824
		public override int FieldSize
		{
			get
			{
				return SecP192R1FieldElement.Q.BitLength;
			}
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x0003D630 File Offset: 0x0003B830
		public override ECFieldElement Add(ECFieldElement b)
		{
			uint[] z = Nat192.Create();
			SecP192R1Field.Add(this.x, ((SecP192R1FieldElement)b).x, z);
			return new SecP192R1FieldElement(z);
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x0003D660 File Offset: 0x0003B860
		public override ECFieldElement AddOne()
		{
			uint[] z = Nat192.Create();
			SecP192R1Field.AddOne(this.x, z);
			return new SecP192R1FieldElement(z);
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x0003D688 File Offset: 0x0003B888
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			uint[] z = Nat192.Create();
			SecP192R1Field.Subtract(this.x, ((SecP192R1FieldElement)b).x, z);
			return new SecP192R1FieldElement(z);
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x0003D6B8 File Offset: 0x0003B8B8
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			uint[] z = Nat192.Create();
			SecP192R1Field.Multiply(this.x, ((SecP192R1FieldElement)b).x, z);
			return new SecP192R1FieldElement(z);
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x0003D6E8 File Offset: 0x0003B8E8
		public override ECFieldElement Divide(ECFieldElement b)
		{
			uint[] z = Nat192.Create();
			Mod.Invert(SecP192R1Field.P, ((SecP192R1FieldElement)b).x, z);
			SecP192R1Field.Multiply(z, this.x, z);
			return new SecP192R1FieldElement(z);
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x0003D724 File Offset: 0x0003B924
		public override ECFieldElement Negate()
		{
			uint[] z = Nat192.Create();
			SecP192R1Field.Negate(this.x, z);
			return new SecP192R1FieldElement(z);
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x0003D74C File Offset: 0x0003B94C
		public override ECFieldElement Square()
		{
			uint[] z = Nat192.Create();
			SecP192R1Field.Square(this.x, z);
			return new SecP192R1FieldElement(z);
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x0003D774 File Offset: 0x0003B974
		public override ECFieldElement Invert()
		{
			uint[] z = Nat192.Create();
			Mod.Invert(SecP192R1Field.P, this.x, z);
			return new SecP192R1FieldElement(z);
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x0003D7A0 File Offset: 0x0003B9A0
		public override ECFieldElement Sqrt()
		{
			uint[] y = this.x;
			if (Nat192.IsZero(y) || Nat192.IsOne(y))
			{
				return this;
			}
			uint[] array = Nat192.Create();
			uint[] array2 = Nat192.Create();
			SecP192R1Field.Square(y, array);
			SecP192R1Field.Multiply(array, y, array);
			SecP192R1Field.SquareN(array, 2, array2);
			SecP192R1Field.Multiply(array2, array, array2);
			SecP192R1Field.SquareN(array2, 4, array);
			SecP192R1Field.Multiply(array, array2, array);
			SecP192R1Field.SquareN(array, 8, array2);
			SecP192R1Field.Multiply(array2, array, array2);
			SecP192R1Field.SquareN(array2, 16, array);
			SecP192R1Field.Multiply(array, array2, array);
			SecP192R1Field.SquareN(array, 32, array2);
			SecP192R1Field.Multiply(array2, array, array2);
			SecP192R1Field.SquareN(array2, 64, array);
			SecP192R1Field.Multiply(array, array2, array);
			SecP192R1Field.SquareN(array, 62, array);
			SecP192R1Field.Square(array, array2);
			return (!Nat192.Eq(y, array2)) ? null : new SecP192R1FieldElement(array);
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x0003D874 File Offset: 0x0003BA74
		public override bool Equals(object obj)
		{
			return this.Equals(obj as SecP192R1FieldElement);
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x0003D884 File Offset: 0x0003BA84
		public override bool Equals(ECFieldElement other)
		{
			return this.Equals(other as SecP192R1FieldElement);
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x0003D894 File Offset: 0x0003BA94
		public virtual bool Equals(SecP192R1FieldElement other)
		{
			return this == other || (other != null && Nat192.Eq(this.x, other.x));
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x0003D8B8 File Offset: 0x0003BAB8
		public override int GetHashCode()
		{
			return SecP192R1FieldElement.Q.GetHashCode() ^ Arrays.GetHashCode(this.x, 0, 6);
		}

		// Token: 0x040008C7 RID: 2247
		public static readonly BigInteger Q = SecP192R1Curve.q;

		// Token: 0x040008C8 RID: 2248
		protected internal readonly uint[] x;
	}
}
