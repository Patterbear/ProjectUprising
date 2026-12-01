using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020001DC RID: 476
	internal class SecP521R1FieldElement : ECFieldElement
	{
		// Token: 0x06000BEA RID: 3050 RVA: 0x000433C0 File Offset: 0x000415C0
		public SecP521R1FieldElement(BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.CompareTo(SecP521R1FieldElement.Q) >= 0)
			{
				throw new ArgumentException("value invalid for SecP521R1FieldElement", "x");
			}
			this.x = SecP521R1Field.FromBigInteger(x);
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x00043414 File Offset: 0x00041614
		protected internal SecP521R1FieldElement(uint[] x)
		{
			this.x = x;
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000BED RID: 3053 RVA: 0x00043430 File Offset: 0x00041630
		public override bool IsZero
		{
			get
			{
				return Nat.IsZero(17, this.x);
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000BEE RID: 3054 RVA: 0x00043440 File Offset: 0x00041640
		public override bool IsOne
		{
			get
			{
				return Nat.IsOne(17, this.x);
			}
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x00043450 File Offset: 0x00041650
		public override bool TestBitZero()
		{
			return Nat.GetBit(this.x, 0) == 1U;
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x00043464 File Offset: 0x00041664
		public override BigInteger ToBigInteger()
		{
			return Nat.ToBigInteger(17, this.x);
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000BF1 RID: 3057 RVA: 0x00043474 File Offset: 0x00041674
		public override int FieldSize
		{
			get
			{
				return SecP521R1FieldElement.Q.BitLength;
			}
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x00043480 File Offset: 0x00041680
		public override ECFieldElement Add(ECFieldElement b)
		{
			uint[] z = Nat.Create(17);
			SecP521R1Field.Add(this.x, ((SecP521R1FieldElement)b).x, z);
			return new SecP521R1FieldElement(z);
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x000434B4 File Offset: 0x000416B4
		public override ECFieldElement AddOne()
		{
			uint[] z = Nat.Create(17);
			SecP521R1Field.AddOne(this.x, z);
			return new SecP521R1FieldElement(z);
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x000434DC File Offset: 0x000416DC
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			uint[] z = Nat.Create(17);
			SecP521R1Field.Subtract(this.x, ((SecP521R1FieldElement)b).x, z);
			return new SecP521R1FieldElement(z);
		}

		// Token: 0x06000BF5 RID: 3061 RVA: 0x00043510 File Offset: 0x00041710
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			uint[] z = Nat.Create(17);
			SecP521R1Field.Multiply(this.x, ((SecP521R1FieldElement)b).x, z);
			return new SecP521R1FieldElement(z);
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x00043544 File Offset: 0x00041744
		public override ECFieldElement Divide(ECFieldElement b)
		{
			uint[] z = Nat.Create(17);
			Mod.Invert(SecP521R1Field.P, ((SecP521R1FieldElement)b).x, z);
			SecP521R1Field.Multiply(z, this.x, z);
			return new SecP521R1FieldElement(z);
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x00043584 File Offset: 0x00041784
		public override ECFieldElement Negate()
		{
			uint[] z = Nat.Create(17);
			SecP521R1Field.Negate(this.x, z);
			return new SecP521R1FieldElement(z);
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x000435AC File Offset: 0x000417AC
		public override ECFieldElement Square()
		{
			uint[] z = Nat.Create(17);
			SecP521R1Field.Square(this.x, z);
			return new SecP521R1FieldElement(z);
		}

		// Token: 0x06000BF9 RID: 3065 RVA: 0x000435D4 File Offset: 0x000417D4
		public override ECFieldElement Invert()
		{
			uint[] z = Nat.Create(17);
			Mod.Invert(SecP521R1Field.P, this.x, z);
			return new SecP521R1FieldElement(z);
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x00043600 File Offset: 0x00041800
		public override ECFieldElement Sqrt()
		{
			uint[] array = this.x;
			if (Nat.IsZero(17, array) || Nat.IsOne(17, array))
			{
				return this;
			}
			uint[] z = Nat.Create(17);
			uint[] array2 = Nat.Create(17);
			SecP521R1Field.SquareN(array, 519, z);
			SecP521R1Field.Square(z, array2);
			return (!Nat.Eq(17, array, array2)) ? null : new SecP521R1FieldElement(z);
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x00043670 File Offset: 0x00041870
		public override bool Equals(object obj)
		{
			return this.Equals(obj as SecP521R1FieldElement);
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x00043680 File Offset: 0x00041880
		public override bool Equals(ECFieldElement other)
		{
			return this.Equals(other as SecP521R1FieldElement);
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x00043690 File Offset: 0x00041890
		public virtual bool Equals(SecP521R1FieldElement other)
		{
			return this == other || (other != null && Nat.Eq(17, this.x, other.x));
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x000436B8 File Offset: 0x000418B8
		public override int GetHashCode()
		{
			return SecP521R1FieldElement.Q.GetHashCode() ^ Arrays.GetHashCode(this.x, 0, 17);
		}

		// Token: 0x04000902 RID: 2306
		public static readonly BigInteger Q = SecP521R1Curve.q;

		// Token: 0x04000903 RID: 2307
		protected internal readonly uint[] x;
	}
}
