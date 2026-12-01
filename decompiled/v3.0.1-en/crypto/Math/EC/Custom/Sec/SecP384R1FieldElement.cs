using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020001D8 RID: 472
	internal class SecP384R1FieldElement : ECFieldElement
	{
		// Token: 0x06000BB6 RID: 2998 RVA: 0x000424F8 File Offset: 0x000406F8
		public SecP384R1FieldElement(BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.CompareTo(SecP384R1FieldElement.Q) >= 0)
			{
				throw new ArgumentException("value invalid for SecP384R1FieldElement", "x");
			}
			this.x = SecP384R1Field.FromBigInteger(x);
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x0004254C File Offset: 0x0004074C
		protected internal SecP384R1FieldElement(uint[] x)
		{
			this.x = x;
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000BB9 RID: 3001 RVA: 0x00042568 File Offset: 0x00040768
		public override bool IsZero
		{
			get
			{
				return Nat.IsZero(12, this.x);
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000BBA RID: 3002 RVA: 0x00042578 File Offset: 0x00040778
		public override bool IsOne
		{
			get
			{
				return Nat.IsOne(12, this.x);
			}
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x00042588 File Offset: 0x00040788
		public override bool TestBitZero()
		{
			return Nat.GetBit(this.x, 0) == 1U;
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x0004259C File Offset: 0x0004079C
		public override BigInteger ToBigInteger()
		{
			return Nat.ToBigInteger(12, this.x);
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000BBD RID: 3005 RVA: 0x000425AC File Offset: 0x000407AC
		public override int FieldSize
		{
			get
			{
				return SecP384R1FieldElement.Q.BitLength;
			}
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x000425B8 File Offset: 0x000407B8
		public override ECFieldElement Add(ECFieldElement b)
		{
			uint[] z = Nat.Create(12);
			SecP384R1Field.Add(this.x, ((SecP384R1FieldElement)b).x, z);
			return new SecP384R1FieldElement(z);
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x000425EC File Offset: 0x000407EC
		public override ECFieldElement AddOne()
		{
			uint[] z = Nat.Create(12);
			SecP384R1Field.AddOne(this.x, z);
			return new SecP384R1FieldElement(z);
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x00042614 File Offset: 0x00040814
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			uint[] z = Nat.Create(12);
			SecP384R1Field.Subtract(this.x, ((SecP384R1FieldElement)b).x, z);
			return new SecP384R1FieldElement(z);
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x00042648 File Offset: 0x00040848
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			uint[] z = Nat.Create(12);
			SecP384R1Field.Multiply(this.x, ((SecP384R1FieldElement)b).x, z);
			return new SecP384R1FieldElement(z);
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x0004267C File Offset: 0x0004087C
		public override ECFieldElement Divide(ECFieldElement b)
		{
			uint[] z = Nat.Create(12);
			Mod.Invert(SecP384R1Field.P, ((SecP384R1FieldElement)b).x, z);
			SecP384R1Field.Multiply(z, this.x, z);
			return new SecP384R1FieldElement(z);
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x000426BC File Offset: 0x000408BC
		public override ECFieldElement Negate()
		{
			uint[] z = Nat.Create(12);
			SecP384R1Field.Negate(this.x, z);
			return new SecP384R1FieldElement(z);
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x000426E4 File Offset: 0x000408E4
		public override ECFieldElement Square()
		{
			uint[] z = Nat.Create(12);
			SecP384R1Field.Square(this.x, z);
			return new SecP384R1FieldElement(z);
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x0004270C File Offset: 0x0004090C
		public override ECFieldElement Invert()
		{
			uint[] z = Nat.Create(12);
			Mod.Invert(SecP384R1Field.P, this.x, z);
			return new SecP384R1FieldElement(z);
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x00042738 File Offset: 0x00040938
		public override ECFieldElement Sqrt()
		{
			uint[] y = this.x;
			if (Nat.IsZero(12, y) || Nat.IsOne(12, y))
			{
				return this;
			}
			uint[] array = Nat.Create(12);
			uint[] array2 = Nat.Create(12);
			uint[] array3 = Nat.Create(12);
			uint[] array4 = Nat.Create(12);
			SecP384R1Field.Square(y, array);
			SecP384R1Field.Multiply(array, y, array);
			SecP384R1Field.SquareN(array, 2, array2);
			SecP384R1Field.Multiply(array2, array, array2);
			SecP384R1Field.Square(array2, array2);
			SecP384R1Field.Multiply(array2, y, array2);
			SecP384R1Field.SquareN(array2, 5, array3);
			SecP384R1Field.Multiply(array3, array2, array3);
			SecP384R1Field.SquareN(array3, 5, array4);
			SecP384R1Field.Multiply(array4, array2, array4);
			SecP384R1Field.SquareN(array4, 15, array2);
			SecP384R1Field.Multiply(array2, array4, array2);
			SecP384R1Field.SquareN(array2, 2, array3);
			SecP384R1Field.Multiply(array, array3, array);
			SecP384R1Field.SquareN(array3, 28, array3);
			SecP384R1Field.Multiply(array2, array3, array2);
			SecP384R1Field.SquareN(array2, 60, array3);
			SecP384R1Field.Multiply(array3, array2, array3);
			uint[] z = array2;
			SecP384R1Field.SquareN(array3, 120, z);
			SecP384R1Field.Multiply(z, array3, z);
			SecP384R1Field.SquareN(z, 15, z);
			SecP384R1Field.Multiply(z, array4, z);
			SecP384R1Field.SquareN(z, 33, z);
			SecP384R1Field.Multiply(z, array, z);
			SecP384R1Field.SquareN(z, 64, z);
			SecP384R1Field.Multiply(z, y, z);
			SecP384R1Field.SquareN(z, 30, array);
			SecP384R1Field.Square(array, array2);
			return (!Nat.Eq(12, y, array2)) ? null : new SecP384R1FieldElement(array);
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x000428A4 File Offset: 0x00040AA4
		public override bool Equals(object obj)
		{
			return this.Equals(obj as SecP384R1FieldElement);
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x000428B4 File Offset: 0x00040AB4
		public override bool Equals(ECFieldElement other)
		{
			return this.Equals(other as SecP384R1FieldElement);
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x000428C4 File Offset: 0x00040AC4
		public virtual bool Equals(SecP384R1FieldElement other)
		{
			return this == other || (other != null && Nat.Eq(12, this.x, other.x));
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x000428EC File Offset: 0x00040AEC
		public override int GetHashCode()
		{
			return SecP384R1FieldElement.Q.GetHashCode() ^ Arrays.GetHashCode(this.x, 0, 12);
		}

		// Token: 0x040008FB RID: 2299
		public static readonly BigInteger Q = SecP384R1Curve.q;

		// Token: 0x040008FC RID: 2300
		protected internal readonly uint[] x;
	}
}
