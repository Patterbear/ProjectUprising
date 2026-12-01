using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x020001ED RID: 493
	public class FpFieldElement : ECFieldElement
	{
		// Token: 0x06000CD3 RID: 3283 RVA: 0x000473A8 File Offset: 0x000455A8
		[Obsolete("Use ECCurve.FromBigInteger to construct field elements")]
		public FpFieldElement(BigInteger q, BigInteger x) : this(q, FpFieldElement.CalculateResidue(q), x)
		{
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x000473B8 File Offset: 0x000455B8
		internal FpFieldElement(BigInteger q, BigInteger r, BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.CompareTo(q) >= 0)
			{
				throw new ArgumentException("value invalid in Fp field element", "x");
			}
			this.q = q;
			this.r = r;
			this.x = x;
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x00047410 File Offset: 0x00045610
		internal static BigInteger CalculateResidue(BigInteger p)
		{
			int bitLength = p.BitLength;
			if (bitLength >= 96)
			{
				BigInteger bigInteger = p.ShiftRight(bitLength - 64);
				if (bigInteger.LongValue == -1L)
				{
					return BigInteger.One.ShiftLeft(bitLength).Subtract(p);
				}
				if ((bitLength & 7) == 0)
				{
					return BigInteger.One.ShiftLeft(bitLength << 1).Divide(p).Negate();
				}
			}
			return null;
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x00047478 File Offset: 0x00045678
		public override BigInteger ToBigInteger()
		{
			return this.x;
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000CD7 RID: 3287 RVA: 0x00047480 File Offset: 0x00045680
		public override int FieldSize
		{
			get
			{
				return this.q.BitLength;
			}
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x00047490 File Offset: 0x00045690
		public override ECFieldElement Add(ECFieldElement b)
		{
			return new FpFieldElement(this.q, this.r, this.ModAdd(this.x, b.ToBigInteger()));
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x000474B8 File Offset: 0x000456B8
		public override ECFieldElement AddOne()
		{
			BigInteger bigInteger = this.x.Add(BigInteger.One);
			if (bigInteger.CompareTo(this.q) == 0)
			{
				bigInteger = BigInteger.Zero;
			}
			return new FpFieldElement(this.q, this.r, bigInteger);
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x00047500 File Offset: 0x00045700
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			return new FpFieldElement(this.q, this.r, this.ModSubtract(this.x, b.ToBigInteger()));
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x00047528 File Offset: 0x00045728
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			return new FpFieldElement(this.q, this.r, this.ModMult(this.x, b.ToBigInteger()));
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x00047550 File Offset: 0x00045750
		public override ECFieldElement MultiplyMinusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			BigInteger bigInteger = this.x;
			BigInteger val = b.ToBigInteger();
			BigInteger bigInteger2 = x.ToBigInteger();
			BigInteger val2 = y.ToBigInteger();
			BigInteger bigInteger3 = bigInteger.Multiply(val);
			BigInteger n = bigInteger2.Multiply(val2);
			return new FpFieldElement(this.q, this.r, this.ModReduce(bigInteger3.Subtract(n)));
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x000475AC File Offset: 0x000457AC
		public override ECFieldElement MultiplyPlusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			BigInteger bigInteger = this.x;
			BigInteger val = b.ToBigInteger();
			BigInteger bigInteger2 = x.ToBigInteger();
			BigInteger val2 = y.ToBigInteger();
			BigInteger bigInteger3 = bigInteger.Multiply(val);
			BigInteger value = bigInteger2.Multiply(val2);
			BigInteger bigInteger4 = bigInteger3.Add(value);
			if (this.r != null && this.r.SignValue < 0 && bigInteger4.BitLength > this.q.BitLength << 1)
			{
				bigInteger4 = bigInteger4.Subtract(this.q.ShiftLeft(this.q.BitLength));
			}
			return new FpFieldElement(this.q, this.r, this.ModReduce(bigInteger4));
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x00047660 File Offset: 0x00045860
		public override ECFieldElement Divide(ECFieldElement b)
		{
			return new FpFieldElement(this.q, this.r, this.ModMult(this.x, this.ModInverse(b.ToBigInteger())));
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x0004768C File Offset: 0x0004588C
		public override ECFieldElement Negate()
		{
			return (this.x.SignValue != 0) ? new FpFieldElement(this.q, this.r, this.q.Subtract(this.x)) : this;
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x000476C8 File Offset: 0x000458C8
		public override ECFieldElement Square()
		{
			return new FpFieldElement(this.q, this.r, this.ModMult(this.x, this.x));
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x000476F0 File Offset: 0x000458F0
		public override ECFieldElement SquarePlusProduct(ECFieldElement x, ECFieldElement y)
		{
			BigInteger bigInteger = this.x;
			BigInteger bigInteger2 = x.ToBigInteger();
			BigInteger val = y.ToBigInteger();
			BigInteger bigInteger3 = bigInteger.Multiply(bigInteger);
			BigInteger value = bigInteger2.Multiply(val);
			BigInteger bigInteger4 = bigInteger3.Add(value);
			if (this.r != null && this.r.SignValue < 0 && bigInteger4.BitLength > this.q.BitLength << 1)
			{
				bigInteger4 = bigInteger4.Subtract(this.q.ShiftLeft(this.q.BitLength));
			}
			return new FpFieldElement(this.q, this.r, this.ModReduce(bigInteger4));
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x0004779C File Offset: 0x0004599C
		public override ECFieldElement Invert()
		{
			return new FpFieldElement(this.q, this.r, this.ModInverse(this.x));
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x000477BC File Offset: 0x000459BC
		public override ECFieldElement Sqrt()
		{
			if (this.IsZero || this.IsOne)
			{
				return this;
			}
			if (!this.q.TestBit(0))
			{
				throw Platform.CreateNotImplementedException("even value of q");
			}
			if (this.q.TestBit(1))
			{
				BigInteger e = this.q.ShiftRight(2).Add(BigInteger.One);
				return this.CheckSqrt(new FpFieldElement(this.q, this.r, this.x.ModPow(e, this.q)));
			}
			if (this.q.TestBit(2))
			{
				BigInteger bigInteger = this.x.ModPow(this.q.ShiftRight(3), this.q);
				BigInteger x = this.ModMult(bigInteger, this.x);
				BigInteger bigInteger2 = this.ModMult(x, bigInteger);
				if (bigInteger2.Equals(BigInteger.One))
				{
					return this.CheckSqrt(new FpFieldElement(this.q, this.r, x));
				}
				BigInteger x2 = BigInteger.Two.ModPow(this.q.ShiftRight(2), this.q);
				BigInteger bigInteger3 = this.ModMult(x, x2);
				return this.CheckSqrt(new FpFieldElement(this.q, this.r, bigInteger3));
			}
			else
			{
				BigInteger bigInteger4 = this.q.ShiftRight(1);
				if (!this.x.ModPow(bigInteger4, this.q).Equals(BigInteger.One))
				{
					return null;
				}
				BigInteger bigInteger5 = this.x;
				BigInteger bigInteger6 = this.ModDouble(this.ModDouble(bigInteger5));
				BigInteger k = bigInteger4.Add(BigInteger.One);
				BigInteger obj = this.q.Subtract(BigInteger.One);
				Random random = new Random();
				BigInteger bigInteger9;
				for (;;)
				{
					BigInteger bigInteger7 = new BigInteger(this.q.BitLength, random);
					if (bigInteger7.CompareTo(this.q) < 0 && this.ModReduce(bigInteger7.Multiply(bigInteger7).Subtract(bigInteger6)).ModPow(bigInteger4, this.q).Equals(obj))
					{
						BigInteger[] array = this.LucasSequence(bigInteger7, bigInteger5, k);
						BigInteger bigInteger8 = array[0];
						bigInteger9 = array[1];
						if (this.ModMult(bigInteger9, bigInteger9).Equals(bigInteger6))
						{
							break;
						}
						if (!bigInteger8.Equals(BigInteger.One) && !bigInteger8.Equals(obj))
						{
							goto Block_11;
						}
					}
				}
				return new FpFieldElement(this.q, this.r, this.ModHalfAbs(bigInteger9));
				Block_11:
				return null;
			}
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x00047A34 File Offset: 0x00045C34
		private ECFieldElement CheckSqrt(ECFieldElement z)
		{
			return (!z.Square().Equals(this)) ? null : z;
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x00047A50 File Offset: 0x00045C50
		private BigInteger[] LucasSequence(BigInteger P, BigInteger Q, BigInteger k)
		{
			int bitLength = k.BitLength;
			int lowestSetBit = k.GetLowestSetBit();
			BigInteger bigInteger = BigInteger.One;
			BigInteger bigInteger2 = BigInteger.Two;
			BigInteger bigInteger3 = P;
			BigInteger bigInteger4 = BigInteger.One;
			BigInteger bigInteger5 = BigInteger.One;
			for (int i = bitLength - 1; i >= lowestSetBit + 1; i--)
			{
				bigInteger4 = this.ModMult(bigInteger4, bigInteger5);
				if (k.TestBit(i))
				{
					bigInteger5 = this.ModMult(bigInteger4, Q);
					bigInteger = this.ModMult(bigInteger, bigInteger3);
					bigInteger2 = this.ModReduce(bigInteger3.Multiply(bigInteger2).Subtract(P.Multiply(bigInteger4)));
					bigInteger3 = this.ModReduce(bigInteger3.Multiply(bigInteger3).Subtract(bigInteger5.ShiftLeft(1)));
				}
				else
				{
					bigInteger5 = bigInteger4;
					bigInteger = this.ModReduce(bigInteger.Multiply(bigInteger2).Subtract(bigInteger4));
					bigInteger3 = this.ModReduce(bigInteger3.Multiply(bigInteger2).Subtract(P.Multiply(bigInteger4)));
					bigInteger2 = this.ModReduce(bigInteger2.Multiply(bigInteger2).Subtract(bigInteger4.ShiftLeft(1)));
				}
			}
			bigInteger4 = this.ModMult(bigInteger4, bigInteger5);
			bigInteger5 = this.ModMult(bigInteger4, Q);
			bigInteger = this.ModReduce(bigInteger.Multiply(bigInteger2).Subtract(bigInteger4));
			bigInteger2 = this.ModReduce(bigInteger3.Multiply(bigInteger2).Subtract(P.Multiply(bigInteger4)));
			bigInteger4 = this.ModMult(bigInteger4, bigInteger5);
			for (int j = 1; j <= lowestSetBit; j++)
			{
				bigInteger = this.ModMult(bigInteger, bigInteger2);
				bigInteger2 = this.ModReduce(bigInteger2.Multiply(bigInteger2).Subtract(bigInteger4.ShiftLeft(1)));
				bigInteger4 = this.ModMult(bigInteger4, bigInteger4);
			}
			return new BigInteger[]
			{
				bigInteger,
				bigInteger2
			};
		}

		// Token: 0x06000CE6 RID: 3302 RVA: 0x00047C08 File Offset: 0x00045E08
		protected virtual BigInteger ModAdd(BigInteger x1, BigInteger x2)
		{
			BigInteger bigInteger = x1.Add(x2);
			if (bigInteger.CompareTo(this.q) >= 0)
			{
				bigInteger = bigInteger.Subtract(this.q);
			}
			return bigInteger;
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x00047C40 File Offset: 0x00045E40
		protected virtual BigInteger ModDouble(BigInteger x)
		{
			BigInteger bigInteger = x.ShiftLeft(1);
			if (bigInteger.CompareTo(this.q) >= 0)
			{
				bigInteger = bigInteger.Subtract(this.q);
			}
			return bigInteger;
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x00047C78 File Offset: 0x00045E78
		protected virtual BigInteger ModHalfAbs(BigInteger x)
		{
			if (x.TestBit(0))
			{
				x = this.q.Subtract(x);
			}
			return x.ShiftRight(1);
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x00047C9C File Offset: 0x00045E9C
		protected virtual BigInteger ModInverse(BigInteger x)
		{
			int fieldSize = this.FieldSize;
			int len = fieldSize + 31 >> 5;
			uint[] p = Nat.FromBigInteger(fieldSize, this.q);
			uint[] array = Nat.FromBigInteger(fieldSize, x);
			uint[] z = Nat.Create(len);
			Mod.Invert(p, array, z);
			return Nat.ToBigInteger(len, z);
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x00047CE8 File Offset: 0x00045EE8
		protected virtual BigInteger ModMult(BigInteger x1, BigInteger x2)
		{
			return this.ModReduce(x1.Multiply(x2));
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x00047CF8 File Offset: 0x00045EF8
		protected virtual BigInteger ModReduce(BigInteger x)
		{
			if (this.r == null)
			{
				x = x.Mod(this.q);
			}
			else
			{
				bool flag = x.SignValue < 0;
				if (flag)
				{
					x = x.Abs();
				}
				int bitLength = this.q.BitLength;
				if (this.r.SignValue > 0)
				{
					BigInteger n = BigInteger.One.ShiftLeft(bitLength);
					bool flag2 = this.r.Equals(BigInteger.One);
					while (x.BitLength > bitLength + 1)
					{
						BigInteger bigInteger = x.ShiftRight(bitLength);
						BigInteger value = x.Remainder(n);
						if (!flag2)
						{
							bigInteger = bigInteger.Multiply(this.r);
						}
						x = bigInteger.Add(value);
					}
				}
				else
				{
					int num = (bitLength - 1 & 31) + 1;
					BigInteger bigInteger2 = this.r.Negate();
					BigInteger bigInteger3 = bigInteger2.Multiply(x.ShiftRight(bitLength - num));
					BigInteger bigInteger4 = bigInteger3.ShiftRight(bitLength + num);
					BigInteger bigInteger5 = bigInteger4.Multiply(this.q);
					BigInteger bigInteger6 = BigInteger.One.ShiftLeft(bitLength + num);
					bigInteger5 = bigInteger5.Remainder(bigInteger6);
					x = x.Remainder(bigInteger6);
					x = x.Subtract(bigInteger5);
					if (x.SignValue < 0)
					{
						x = x.Add(bigInteger6);
					}
				}
				while (x.CompareTo(this.q) >= 0)
				{
					x = x.Subtract(this.q);
				}
				if (flag && x.SignValue != 0)
				{
					x = this.q.Subtract(x);
				}
			}
			return x;
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x00047E90 File Offset: 0x00046090
		protected virtual BigInteger ModSubtract(BigInteger x1, BigInteger x2)
		{
			BigInteger bigInteger = x1.Subtract(x2);
			if (bigInteger.SignValue < 0)
			{
				bigInteger = bigInteger.Add(this.q);
			}
			return bigInteger;
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x00047EC0 File Offset: 0x000460C0
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			FpFieldElement fpFieldElement = obj as FpFieldElement;
			return fpFieldElement != null && this.Equals(fpFieldElement);
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x00047EEC File Offset: 0x000460EC
		public virtual bool Equals(FpFieldElement other)
		{
			return this.q.Equals(other.q) && base.Equals(other);
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x00047F10 File Offset: 0x00046110
		public override int GetHashCode()
		{
			return this.q.GetHashCode() ^ base.GetHashCode();
		}

		// Token: 0x0400093C RID: 2364
		private readonly BigInteger q;

		// Token: 0x0400093D RID: 2365
		private readonly BigInteger r;

		// Token: 0x0400093E RID: 2366
		private readonly BigInteger x;
	}
}
