using System;
using Org.BouncyCastle.Math.EC.Custom.Sec;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC.Custom.Djb
{
	// Token: 0x020001B7 RID: 439
	internal class Curve25519FieldElement : ECFieldElement
	{
		// Token: 0x060009EE RID: 2542 RVA: 0x00037678 File Offset: 0x00035878
		public Curve25519FieldElement(BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.CompareTo(Curve25519FieldElement.Q) >= 0)
			{
				throw new ArgumentException("value invalid for Curve25519FieldElement", "x");
			}
			this.x = Curve25519Field.FromBigInteger(x);
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x000376CC File Offset: 0x000358CC
		public Curve25519FieldElement()
		{
			this.x = Nat256.Create();
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x000376E0 File Offset: 0x000358E0
		protected internal Curve25519FieldElement(uint[] x)
		{
			this.x = x;
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060009F2 RID: 2546 RVA: 0x00037714 File Offset: 0x00035914
		public override bool IsZero
		{
			get
			{
				return Nat256.IsZero(this.x);
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060009F3 RID: 2547 RVA: 0x00037724 File Offset: 0x00035924
		public override bool IsOne
		{
			get
			{
				return Nat256.IsOne(this.x);
			}
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x00037734 File Offset: 0x00035934
		public override bool TestBitZero()
		{
			return Nat256.GetBit(this.x, 0) == 1U;
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x00037748 File Offset: 0x00035948
		public override BigInteger ToBigInteger()
		{
			return Nat256.ToBigInteger(this.x);
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060009F6 RID: 2550 RVA: 0x00037758 File Offset: 0x00035958
		public override int FieldSize
		{
			get
			{
				return Curve25519FieldElement.Q.BitLength;
			}
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x00037764 File Offset: 0x00035964
		public override ECFieldElement Add(ECFieldElement b)
		{
			uint[] z = Nat256.Create();
			Curve25519Field.Add(this.x, ((Curve25519FieldElement)b).x, z);
			return new Curve25519FieldElement(z);
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x00037794 File Offset: 0x00035994
		public override ECFieldElement AddOne()
		{
			uint[] z = Nat256.Create();
			Curve25519Field.AddOne(this.x, z);
			return new Curve25519FieldElement(z);
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x000377BC File Offset: 0x000359BC
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			uint[] z = Nat256.Create();
			Curve25519Field.Subtract(this.x, ((Curve25519FieldElement)b).x, z);
			return new Curve25519FieldElement(z);
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x000377EC File Offset: 0x000359EC
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			uint[] z = Nat256.Create();
			Curve25519Field.Multiply(this.x, ((Curve25519FieldElement)b).x, z);
			return new Curve25519FieldElement(z);
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x0003781C File Offset: 0x00035A1C
		public override ECFieldElement Divide(ECFieldElement b)
		{
			uint[] z = Nat256.Create();
			Mod.Invert(Curve25519Field.P, ((Curve25519FieldElement)b).x, z);
			Curve25519Field.Multiply(z, this.x, z);
			return new Curve25519FieldElement(z);
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x00037858 File Offset: 0x00035A58
		public override ECFieldElement Negate()
		{
			uint[] z = Nat256.Create();
			Curve25519Field.Negate(this.x, z);
			return new Curve25519FieldElement(z);
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x00037880 File Offset: 0x00035A80
		public override ECFieldElement Square()
		{
			uint[] z = Nat256.Create();
			Curve25519Field.Square(this.x, z);
			return new Curve25519FieldElement(z);
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x000378A8 File Offset: 0x00035AA8
		public override ECFieldElement Invert()
		{
			uint[] z = Nat256.Create();
			Mod.Invert(Curve25519Field.P, this.x, z);
			return new Curve25519FieldElement(z);
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x000378D4 File Offset: 0x00035AD4
		public override ECFieldElement Sqrt()
		{
			uint[] y = this.x;
			if (Nat256.IsZero(y) || Nat256.IsOne(y))
			{
				return this;
			}
			uint[] array = Nat256.Create();
			Curve25519Field.Square(y, array);
			Curve25519Field.Multiply(array, y, array);
			uint[] array2 = array;
			Curve25519Field.Square(array, array2);
			Curve25519Field.Multiply(array2, y, array2);
			uint[] array3 = Nat256.Create();
			Curve25519Field.Square(array2, array3);
			Curve25519Field.Multiply(array3, y, array3);
			uint[] array4 = Nat256.Create();
			Curve25519Field.SquareN(array3, 3, array4);
			Curve25519Field.Multiply(array4, array2, array4);
			uint[] array5 = array2;
			Curve25519Field.SquareN(array4, 4, array5);
			Curve25519Field.Multiply(array5, array3, array5);
			uint[] array6 = array4;
			Curve25519Field.SquareN(array5, 4, array6);
			Curve25519Field.Multiply(array6, array3, array6);
			uint[] array7 = array3;
			Curve25519Field.SquareN(array6, 15, array7);
			Curve25519Field.Multiply(array7, array6, array7);
			uint[] array8 = array6;
			Curve25519Field.SquareN(array7, 30, array8);
			Curve25519Field.Multiply(array8, array7, array8);
			uint[] array9 = array7;
			Curve25519Field.SquareN(array8, 60, array9);
			Curve25519Field.Multiply(array9, array8, array9);
			uint[] z = array8;
			Curve25519Field.SquareN(array9, 11, z);
			Curve25519Field.Multiply(z, array5, z);
			uint[] array10 = array5;
			Curve25519Field.SquareN(z, 120, array10);
			Curve25519Field.Multiply(array10, array9, array10);
			uint[] z2 = array10;
			Curve25519Field.Square(z2, z2);
			uint[] array11 = array9;
			Curve25519Field.Square(z2, array11);
			if (Nat256.Eq(y, array11))
			{
				return new Curve25519FieldElement(z2);
			}
			Curve25519Field.Multiply(z2, Curve25519FieldElement.PRECOMP_POW2, z2);
			Curve25519Field.Square(z2, array11);
			if (Nat256.Eq(y, array11))
			{
				return new Curve25519FieldElement(z2);
			}
			return null;
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x00037A64 File Offset: 0x00035C64
		public override bool Equals(object obj)
		{
			return this.Equals(obj as Curve25519FieldElement);
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x00037A74 File Offset: 0x00035C74
		public override bool Equals(ECFieldElement other)
		{
			return this.Equals(other as Curve25519FieldElement);
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x00037A84 File Offset: 0x00035C84
		public virtual bool Equals(Curve25519FieldElement other)
		{
			return this == other || (other != null && Nat256.Eq(this.x, other.x));
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x00037AA8 File Offset: 0x00035CA8
		public override int GetHashCode()
		{
			return Curve25519FieldElement.Q.GetHashCode() ^ Arrays.GetHashCode(this.x, 0, 8);
		}

		// Token: 0x040008AE RID: 2222
		public static readonly BigInteger Q = Curve25519.q;

		// Token: 0x040008AF RID: 2223
		private static readonly uint[] PRECOMP_POW2 = new uint[]
		{
			1242472624U,
			3303938855U,
			2905597048U,
			792926214U,
			1039914919U,
			726466713U,
			1338105611U,
			730014848U
		};

		// Token: 0x040008B0 RID: 2224
		protected internal readonly uint[] x;
	}
}
