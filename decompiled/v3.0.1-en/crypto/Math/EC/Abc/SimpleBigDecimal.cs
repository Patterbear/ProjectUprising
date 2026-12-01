using System;
using System.Text;

namespace Org.BouncyCastle.Math.EC.Abc
{
	// Token: 0x020001AE RID: 430
	internal class SimpleBigDecimal
	{
		// Token: 0x060009AE RID: 2478 RVA: 0x0003604C File Offset: 0x0003424C
		public SimpleBigDecimal(BigInteger bigInt, int scale)
		{
			if (scale < 0)
			{
				throw new ArgumentException("scale may not be negative");
			}
			this.bigInt = bigInt;
			this.scale = scale;
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x00036074 File Offset: 0x00034274
		private void CheckScale(SimpleBigDecimal b)
		{
			if (this.scale != b.scale)
			{
				throw new ArgumentException("Only SimpleBigDecimal of same scale allowed in arithmetic operations");
			}
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x00036094 File Offset: 0x00034294
		public SimpleBigDecimal AdjustScale(int newScale)
		{
			if (newScale < 0)
			{
				throw new ArgumentException("scale may not be negative");
			}
			if (newScale == this.scale)
			{
				return this;
			}
			return new SimpleBigDecimal(this.bigInt.ShiftLeft(newScale - this.scale), newScale);
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x000360D0 File Offset: 0x000342D0
		public SimpleBigDecimal Add(SimpleBigDecimal b)
		{
			this.CheckScale(b);
			return new SimpleBigDecimal(this.bigInt.Add(b.bigInt), this.scale);
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x000360F8 File Offset: 0x000342F8
		public SimpleBigDecimal Negate()
		{
			return new SimpleBigDecimal(this.bigInt.Negate(), this.scale);
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x00036110 File Offset: 0x00034310
		public SimpleBigDecimal Subtract(SimpleBigDecimal b)
		{
			return this.Add(b.Negate());
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x00036120 File Offset: 0x00034320
		public SimpleBigDecimal Subtract(BigInteger b)
		{
			return new SimpleBigDecimal(this.bigInt.Subtract(b.ShiftLeft(this.scale)), this.scale);
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x00036144 File Offset: 0x00034344
		public int CompareTo(BigInteger val)
		{
			return this.bigInt.CompareTo(val.ShiftLeft(this.scale));
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x00036160 File Offset: 0x00034360
		public BigInteger Floor()
		{
			return this.bigInt.ShiftRight(this.scale);
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x00036174 File Offset: 0x00034374
		public BigInteger Round()
		{
			SimpleBigDecimal simpleBigDecimal = new SimpleBigDecimal(BigInteger.One, 1);
			return this.Add(simpleBigDecimal.AdjustScale(this.scale)).Floor();
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060009B8 RID: 2488 RVA: 0x000361A4 File Offset: 0x000343A4
		public int Scale
		{
			get
			{
				return this.scale;
			}
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x000361AC File Offset: 0x000343AC
		public override string ToString()
		{
			if (this.scale == 0)
			{
				return this.bigInt.ToString();
			}
			BigInteger bigInteger = this.Floor();
			BigInteger bigInteger2 = this.bigInt.Subtract(bigInteger.ShiftLeft(this.scale));
			if (this.bigInt.SignValue < 0)
			{
				bigInteger2 = BigInteger.One.ShiftLeft(this.scale).Subtract(bigInteger2);
			}
			if (bigInteger.SignValue == -1 && !bigInteger2.Equals(BigInteger.Zero))
			{
				bigInteger = bigInteger.Add(BigInteger.One);
			}
			string value = bigInteger.ToString();
			char[] array = new char[this.scale];
			string text = bigInteger2.ToString(2);
			int length = text.Length;
			int num = this.scale - length;
			for (int i = 0; i < num; i++)
			{
				array[i] = '0';
			}
			for (int j = 0; j < length; j++)
			{
				array[num + j] = text[j];
			}
			string value2 = new string(array);
			StringBuilder stringBuilder = new StringBuilder(value);
			stringBuilder.Append(".");
			stringBuilder.Append(value2);
			return stringBuilder.ToString();
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x000362E4 File Offset: 0x000344E4
		public override bool Equals(object obj)
		{
			if (this == obj)
			{
				return true;
			}
			SimpleBigDecimal simpleBigDecimal = obj as SimpleBigDecimal;
			return simpleBigDecimal != null && this.bigInt.Equals(simpleBigDecimal.bigInt) && this.scale == simpleBigDecimal.scale;
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x00036330 File Offset: 0x00034530
		public override int GetHashCode()
		{
			return this.bigInt.GetHashCode() ^ this.scale;
		}

		// Token: 0x04000899 RID: 2201
		private readonly BigInteger bigInt;

		// Token: 0x0400089A RID: 2202
		private readonly int scale;
	}
}
