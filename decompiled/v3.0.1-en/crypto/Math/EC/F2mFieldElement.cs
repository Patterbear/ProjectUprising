using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x020001EA RID: 490
	public class F2mFieldElement : ECFieldElement
	{
		// Token: 0x06000CA1 RID: 3233 RVA: 0x00045D10 File Offset: 0x00043F10
		public F2mFieldElement(int m, int k1, int k2, int k3, BigInteger x)
		{
			if (k2 == 0 && k3 == 0)
			{
				this.representation = 2;
				this.ks = new int[]
				{
					k1
				};
			}
			else
			{
				if (k2 >= k3)
				{
					throw new ArgumentException("k2 must be smaller than k3");
				}
				if (k2 <= 0)
				{
					throw new ArgumentException("k2 must be larger than 0");
				}
				this.representation = 3;
				this.ks = new int[]
				{
					k1,
					k2,
					k3
				};
			}
			this.m = m;
			this.x = new LongArray(x);
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x00045DA8 File Offset: 0x00043FA8
		private F2mFieldElement(int m, int[] ks, LongArray x)
		{
			this.m = m;
			this.representation = ((ks.Length != 1) ? 3 : 2);
			this.ks = ks;
			this.x = x;
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000CA3 RID: 3235 RVA: 0x00045DDC File Offset: 0x00043FDC
		public override int BitLength
		{
			get
			{
				return this.x.Degree();
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000CA4 RID: 3236 RVA: 0x00045DEC File Offset: 0x00043FEC
		public override bool IsOne
		{
			get
			{
				return this.x.IsOne();
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000CA5 RID: 3237 RVA: 0x00045DFC File Offset: 0x00043FFC
		public override bool IsZero
		{
			get
			{
				return this.x.IsZero();
			}
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x00045E0C File Offset: 0x0004400C
		public override bool TestBitZero()
		{
			return this.x.TestBitZero();
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x00045E1C File Offset: 0x0004401C
		public override BigInteger ToBigInteger()
		{
			return this.x.ToBigInteger();
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000CA8 RID: 3240 RVA: 0x00045E2C File Offset: 0x0004402C
		public override int FieldSize
		{
			get
			{
				return this.m;
			}
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x00045E34 File Offset: 0x00044034
		public static void CheckFieldElements(ECFieldElement a, ECFieldElement b)
		{
			if (!(a is F2mFieldElement) || !(b is F2mFieldElement))
			{
				throw new ArgumentException("Field elements are not both instances of F2mFieldElement");
			}
			F2mFieldElement f2mFieldElement = (F2mFieldElement)a;
			F2mFieldElement f2mFieldElement2 = (F2mFieldElement)b;
			if (f2mFieldElement.representation != f2mFieldElement2.representation)
			{
				throw new ArgumentException("One of the F2m field elements has incorrect representation");
			}
			if (f2mFieldElement.m != f2mFieldElement2.m || !Arrays.AreEqual(f2mFieldElement.ks, f2mFieldElement2.ks))
			{
				throw new ArgumentException("Field elements are not elements of the same field F2m");
			}
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x00045EC0 File Offset: 0x000440C0
		public override ECFieldElement Add(ECFieldElement b)
		{
			LongArray longArray = this.x.Copy();
			F2mFieldElement f2mFieldElement = (F2mFieldElement)b;
			longArray.AddShiftedByWords(f2mFieldElement.x, 0);
			return new F2mFieldElement(this.m, this.ks, longArray);
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x00045F00 File Offset: 0x00044100
		public override ECFieldElement AddOne()
		{
			return new F2mFieldElement(this.m, this.ks, this.x.AddOne());
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x00045F20 File Offset: 0x00044120
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			return this.Add(b);
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x00045F2C File Offset: 0x0004412C
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			return new F2mFieldElement(this.m, this.ks, this.x.ModMultiply(((F2mFieldElement)b).x, this.m, this.ks));
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x00045F64 File Offset: 0x00044164
		public override ECFieldElement MultiplyMinusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			return this.MultiplyPlusProduct(b, x, y);
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x00045F70 File Offset: 0x00044170
		public override ECFieldElement MultiplyPlusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			LongArray longArray = this.x;
			LongArray longArray2 = ((F2mFieldElement)b).x;
			LongArray longArray3 = ((F2mFieldElement)x).x;
			LongArray other = ((F2mFieldElement)y).x;
			LongArray longArray4 = longArray.Multiply(longArray2, this.m, this.ks);
			LongArray other2 = longArray3.Multiply(other, this.m, this.ks);
			if (longArray4 == longArray || longArray4 == longArray2)
			{
				longArray4 = longArray4.Copy();
			}
			longArray4.AddShiftedByWords(other2, 0);
			longArray4.Reduce(this.m, this.ks);
			return new F2mFieldElement(this.m, this.ks, longArray4);
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x0004601C File Offset: 0x0004421C
		public override ECFieldElement Divide(ECFieldElement b)
		{
			ECFieldElement b2 = b.Invert();
			return this.Multiply(b2);
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x00046038 File Offset: 0x00044238
		public override ECFieldElement Negate()
		{
			return this;
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x0004603C File Offset: 0x0004423C
		public override ECFieldElement Square()
		{
			return new F2mFieldElement(this.m, this.ks, this.x.ModSquare(this.m, this.ks));
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x00046068 File Offset: 0x00044268
		public override ECFieldElement SquarePlusProduct(ECFieldElement x, ECFieldElement y)
		{
			LongArray longArray = this.x;
			LongArray longArray2 = ((F2mFieldElement)x).x;
			LongArray other = ((F2mFieldElement)y).x;
			LongArray longArray3 = longArray.Square(this.m, this.ks);
			LongArray other2 = longArray2.Multiply(other, this.m, this.ks);
			if (longArray3 == longArray)
			{
				longArray3 = longArray3.Copy();
			}
			longArray3.AddShiftedByWords(other2, 0);
			longArray3.Reduce(this.m, this.ks);
			return new F2mFieldElement(this.m, this.ks, longArray3);
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x000460F8 File Offset: 0x000442F8
		public override ECFieldElement Invert()
		{
			return new F2mFieldElement(this.m, this.ks, this.x.ModInverse(this.m, this.ks));
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x00046124 File Offset: 0x00044324
		public override ECFieldElement Sqrt()
		{
			LongArray longArray = this.x;
			if (longArray.IsOne() || longArray.IsZero())
			{
				return this;
			}
			LongArray longArray2 = longArray.ModSquareN(this.m - 1, this.m, this.ks);
			return new F2mFieldElement(this.m, this.ks, longArray2);
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x00046180 File Offset: 0x00044380
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			F2mFieldElement f2mFieldElement = obj as F2mFieldElement;
			return f2mFieldElement != null && this.Equals(f2mFieldElement);
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x000461AC File Offset: 0x000443AC
		public virtual bool Equals(F2mFieldElement other)
		{
			return this.m == other.m && this.representation == other.representation && Arrays.AreEqual(this.ks, other.ks) && this.x.Equals(other.x);
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x00046208 File Offset: 0x00044408
		public override int GetHashCode()
		{
			return this.x.GetHashCode() ^ this.m ^ Arrays.GetHashCode(this.ks);
		}

		// Token: 0x04000931 RID: 2353
		public const int Gnb = 1;

		// Token: 0x04000932 RID: 2354
		public const int Tpb = 2;

		// Token: 0x04000933 RID: 2355
		public const int Ppb = 3;

		// Token: 0x04000934 RID: 2356
		private int representation;

		// Token: 0x04000935 RID: 2357
		private int m;

		// Token: 0x04000936 RID: 2358
		private int[] ks;

		// Token: 0x04000937 RID: 2359
		private LongArray x;
	}
}
