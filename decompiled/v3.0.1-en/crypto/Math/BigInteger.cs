using System;
using System.Collections;
using System.Globalization;
using System.Text;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math
{
	// Token: 0x020001AD RID: 429
	[Serializable]
	public class BigInteger
	{
		// Token: 0x06000953 RID: 2387 RVA: 0x000320A4 File Offset: 0x000302A4
		private BigInteger(int signum, int[] mag, bool checkMag)
		{
			if (checkMag)
			{
				int num = 0;
				while (num < mag.Length && mag[num] == 0)
				{
					num++;
				}
				if (num == mag.Length)
				{
					this.sign = 0;
					this.magnitude = BigInteger.ZeroMagnitude;
				}
				else
				{
					this.sign = signum;
					if (num == 0)
					{
						this.magnitude = mag;
					}
					else
					{
						this.magnitude = new int[mag.Length - num];
						Array.Copy(mag, num, this.magnitude, 0, this.magnitude.Length);
					}
				}
			}
			else
			{
				this.sign = signum;
				this.magnitude = mag;
			}
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x00032160 File Offset: 0x00030360
		public BigInteger(string value) : this(value, 10)
		{
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x0003216C File Offset: 0x0003036C
		public BigInteger(string str, int radix)
		{
			if (str.Length == 0)
			{
				throw new FormatException("Zero length BigInteger");
			}
			NumberStyles style;
			int num;
			BigInteger bigInteger;
			BigInteger val;
			switch (radix)
			{
			case 8:
				style = NumberStyles.Integer;
				num = 1;
				bigInteger = BigInteger.radix8;
				val = BigInteger.radix8E;
				break;
			default:
				if (radix != 2)
				{
					if (radix != 16)
					{
						throw new FormatException("Only bases 2, 8, 10, or 16 allowed");
					}
					style = NumberStyles.AllowHexSpecifier;
					num = 16;
					bigInteger = BigInteger.radix16;
					val = BigInteger.radix16E;
				}
				else
				{
					style = NumberStyles.Integer;
					num = 1;
					bigInteger = BigInteger.radix2;
					val = BigInteger.radix2E;
				}
				break;
			case 10:
				style = NumberStyles.Integer;
				num = 19;
				bigInteger = BigInteger.radix10;
				val = BigInteger.radix10E;
				break;
			}
			int num2 = 0;
			this.sign = 1;
			if (str[0] == '-')
			{
				if (str.Length == 1)
				{
					throw new FormatException("Zero length BigInteger");
				}
				this.sign = -1;
				num2 = 1;
			}
			while (num2 < str.Length && int.Parse(str[num2].ToString(), style) == 0)
			{
				num2++;
			}
			if (num2 >= str.Length)
			{
				this.sign = 0;
				this.magnitude = BigInteger.ZeroMagnitude;
				return;
			}
			BigInteger bigInteger2 = BigInteger.Zero;
			int num3 = num2 + num;
			if (num3 <= str.Length)
			{
				string text;
				for (;;)
				{
					text = str.Substring(num2, num);
					ulong num4 = ulong.Parse(text, style);
					BigInteger value = BigInteger.CreateUValueOf(num4);
					if (radix != 2)
					{
						if (radix != 8)
						{
							if (radix != 16)
							{
								bigInteger2 = bigInteger2.Multiply(val);
							}
							else
							{
								bigInteger2 = bigInteger2.ShiftLeft(64);
							}
						}
						else
						{
							if (num4 >= 8UL)
							{
								goto Block_12;
							}
							bigInteger2 = bigInteger2.ShiftLeft(3);
						}
					}
					else
					{
						if (num4 >= 2UL)
						{
							break;
						}
						bigInteger2 = bigInteger2.ShiftLeft(1);
					}
					bigInteger2 = bigInteger2.Add(value);
					num2 = num3;
					num3 += num;
					if (num3 > str.Length)
					{
						goto IL_23F;
					}
				}
				throw new FormatException("Bad character in radix 2 string: " + text);
				Block_12:
				throw new FormatException("Bad character in radix 8 string: " + text);
			}
			IL_23F:
			if (num2 < str.Length)
			{
				string text2 = str.Substring(num2);
				ulong value2 = ulong.Parse(text2, style);
				BigInteger bigInteger3 = BigInteger.CreateUValueOf(value2);
				if (bigInteger2.sign > 0)
				{
					if (radix != 2)
					{
						if (radix != 8)
						{
							if (radix == 16)
							{
								bigInteger2 = bigInteger2.ShiftLeft(text2.Length << 2);
							}
							else
							{
								bigInteger2 = bigInteger2.Multiply(bigInteger.Pow(text2.Length));
							}
						}
					}
					bigInteger2 = bigInteger2.Add(bigInteger3);
				}
				else
				{
					bigInteger2 = bigInteger3;
				}
			}
			this.magnitude = bigInteger2.magnitude;
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x00032460 File Offset: 0x00030660
		public BigInteger(byte[] bytes) : this(bytes, 0, bytes.Length)
		{
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x00032470 File Offset: 0x00030670
		public BigInteger(byte[] bytes, int offset, int length)
		{
			if (length == 0)
			{
				throw new FormatException("Zero length BigInteger");
			}
			if ((int)((sbyte)bytes[offset]) < 0)
			{
				this.sign = -1;
				int num = offset + length;
				int num2 = offset;
				while (num2 < num && (int)((sbyte)bytes[num2]) == -1)
				{
					num2++;
				}
				if (num2 >= num)
				{
					this.magnitude = BigInteger.One.magnitude;
				}
				else
				{
					int num3 = num - num2;
					byte[] array = new byte[num3];
					int i = 0;
					while (i < num3)
					{
						array[i++] = ~bytes[num2++];
					}
					while (array[--i] == 255)
					{
						array[i] = 0;
					}
					byte[] array2 = array;
					int num4 = i;
					array2[num4] += 1;
					this.magnitude = BigInteger.MakeMagnitude(array, 0, array.Length);
				}
			}
			else
			{
				this.magnitude = BigInteger.MakeMagnitude(bytes, offset, length);
				this.sign = ((this.magnitude.Length <= 0) ? 0 : 1);
			}
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x00032590 File Offset: 0x00030790
		public BigInteger(int sign, byte[] bytes) : this(sign, bytes, 0, bytes.Length)
		{
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x000325A0 File Offset: 0x000307A0
		public BigInteger(int sign, byte[] bytes, int offset, int length)
		{
			if (sign < -1 || sign > 1)
			{
				throw new FormatException("Invalid sign value");
			}
			if (sign == 0)
			{
				this.sign = 0;
				this.magnitude = BigInteger.ZeroMagnitude;
			}
			else
			{
				this.magnitude = BigInteger.MakeMagnitude(bytes, offset, length);
				this.sign = ((this.magnitude.Length >= 1) ? sign : 0);
			}
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x00032628 File Offset: 0x00030828
		public BigInteger(int sizeInBits, Random random)
		{
			if (sizeInBits < 0)
			{
				throw new ArgumentException("sizeInBits must be non-negative");
			}
			this.nBits = -1;
			this.nBitLength = -1;
			if (sizeInBits == 0)
			{
				this.sign = 0;
				this.magnitude = BigInteger.ZeroMagnitude;
				return;
			}
			int byteLength = BigInteger.GetByteLength(sizeInBits);
			byte[] array = new byte[byteLength];
			random.NextBytes(array);
			int num = 8 * byteLength - sizeInBits;
			byte[] array2 = array;
			int num2 = 0;
			array2[num2] &= (byte)(255U >> num);
			this.magnitude = BigInteger.MakeMagnitude(array, 0, array.Length);
			this.sign = ((this.magnitude.Length >= 1) ? 1 : 0);
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x000326E8 File Offset: 0x000308E8
		static BigInteger()
		{
			BigInteger.Zero = new BigInteger(0, BigInteger.ZeroMagnitude, false);
			BigInteger.Zero.nBits = 0;
			BigInteger.Zero.nBitLength = 0;
			BigInteger.SMALL_CONSTANTS[0] = BigInteger.Zero;
			uint num = 1U;
			while ((ulong)num < (ulong)((long)BigInteger.SMALL_CONSTANTS.Length))
			{
				BigInteger.SMALL_CONSTANTS[(int)((UIntPtr)num)] = BigInteger.CreateUValueOf((ulong)num);
				num += 1U;
			}
			BigInteger.One = BigInteger.SMALL_CONSTANTS[1];
			BigInteger.Two = BigInteger.SMALL_CONSTANTS[2];
			BigInteger.Three = BigInteger.SMALL_CONSTANTS[3];
			BigInteger.Ten = BigInteger.SMALL_CONSTANTS[10];
			BigInteger.radix2 = BigInteger.ValueOf(2L);
			BigInteger.radix2E = BigInteger.radix2.Pow(1);
			BigInteger.radix8 = BigInteger.ValueOf(8L);
			BigInteger.radix8E = BigInteger.radix8.Pow(1);
			BigInteger.radix10 = BigInteger.ValueOf(10L);
			BigInteger.radix10E = BigInteger.radix10.Pow(19);
			BigInteger.radix16 = BigInteger.ValueOf(16L);
			BigInteger.radix16E = BigInteger.radix16.Pow(16);
			BigInteger.primeProducts = new int[BigInteger.primeLists.Length];
			for (int i = 0; i < BigInteger.primeLists.Length; i++)
			{
				int[] array = BigInteger.primeLists[i];
				int num2 = array[0];
				for (int j = 1; j < array.Length; j++)
				{
					num2 *= array[j];
				}
				BigInteger.primeProducts[i] = num2;
			}
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x00032DF4 File Offset: 0x00030FF4
		private static int GetByteLength(int nBits)
		{
			return (nBits + 8 - 1) / 8;
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x00032E00 File Offset: 0x00031000
		private static int[] MakeMagnitude(byte[] bytes, int offset, int length)
		{
			int num = offset + length;
			int num2 = offset;
			while (num2 < num && bytes[num2] == 0)
			{
				num2++;
			}
			if (num2 >= num)
			{
				return BigInteger.ZeroMagnitude;
			}
			int num3 = (num - num2 + 3) / 4;
			int num4 = (num - num2) % 4;
			if (num4 == 0)
			{
				num4 = 4;
			}
			if (num3 < 1)
			{
				return BigInteger.ZeroMagnitude;
			}
			int[] array = new int[num3];
			int num5 = 0;
			int num6 = 0;
			for (int i = num2; i < num; i++)
			{
				num5 <<= 8;
				num5 |= (int)(bytes[i] & byte.MaxValue);
				num4--;
				if (num4 <= 0)
				{
					array[num6] = num5;
					num6++;
					num4 = 4;
					num5 = 0;
				}
			}
			if (num6 < array.Length)
			{
				array[num6] = num5;
			}
			return array;
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x00032EC8 File Offset: 0x000310C8
		public BigInteger Abs()
		{
			return (this.sign < 0) ? this.Negate() : this;
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x00032EE4 File Offset: 0x000310E4
		private static int[] AddMagnitudes(int[] a, int[] b)
		{
			int num = a.Length - 1;
			int i = b.Length - 1;
			long num2 = 0L;
			while (i >= 0)
			{
				num2 += (long)((ulong)a[num] + (ulong)b[i--]);
				a[num--] = (int)num2;
				num2 = (long)((ulong)num2 >> 32);
			}
			if (num2 != 0L)
			{
				while (num >= 0 && ++a[num--] == 0)
				{
				}
			}
			return a;
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x00032F58 File Offset: 0x00031158
		public BigInteger Add(BigInteger value)
		{
			if (this.sign == 0)
			{
				return value;
			}
			if (this.sign == value.sign)
			{
				return this.AddToMagnitude(value.magnitude);
			}
			if (value.sign == 0)
			{
				return this;
			}
			if (value.sign < 0)
			{
				return this.Subtract(value.Negate());
			}
			return value.Subtract(this.Negate());
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x00032FC4 File Offset: 0x000311C4
		private BigInteger AddToMagnitude(int[] magToAdd)
		{
			int[] array;
			int[] array2;
			if (this.magnitude.Length < magToAdd.Length)
			{
				array = magToAdd;
				array2 = this.magnitude;
			}
			else
			{
				array = this.magnitude;
				array2 = magToAdd;
			}
			uint num = uint.MaxValue;
			if (array.Length == array2.Length)
			{
				num -= (uint)array2[0];
			}
			bool flag = array[0] >= (int)num;
			int[] array3;
			if (flag)
			{
				array3 = new int[array.Length + 1];
				array.CopyTo(array3, 1);
			}
			else
			{
				array3 = (int[])array.Clone();
			}
			array3 = BigInteger.AddMagnitudes(array3, array2);
			return new BigInteger(this.sign, array3, flag);
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000962 RID: 2402 RVA: 0x0003305C File Offset: 0x0003125C
		public int BitCount
		{
			get
			{
				if (this.nBits == -1)
				{
					if (this.sign < 0)
					{
						this.nBits = this.Not().BitCount;
					}
					else
					{
						int num = 0;
						for (int i = 0; i < this.magnitude.Length; i++)
						{
							num += BigInteger.BitCnt(this.magnitude[i]);
						}
						this.nBits = num;
					}
				}
				return this.nBits;
			}
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x000330D0 File Offset: 0x000312D0
		public static int BitCnt(int i)
		{
			uint num = (uint)(i - (int)((uint)i >> 1 & 1431655765U));
			num = (num & 858993459U) + (num >> 2 & 858993459U);
			num = (num + (num >> 4) & 252645135U);
			num += num >> 8;
			num += num >> 16;
			return (int)(num & 63U);
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x0003311C File Offset: 0x0003131C
		private static int CalcBitLength(int sign, int indx, int[] mag)
		{
			while (indx < mag.Length)
			{
				if (mag[indx] != 0)
				{
					int num = 32 * (mag.Length - indx - 1);
					int num2 = mag[indx];
					num += BigInteger.BitLen(num2);
					if (sign < 0 && (num2 & -num2) == num2)
					{
						while (++indx < mag.Length)
						{
							if (mag[indx] != 0)
							{
								return num;
							}
						}
						num--;
					}
					return num;
				}
				indx++;
			}
			return 0;
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000965 RID: 2405 RVA: 0x0003319C File Offset: 0x0003139C
		public int BitLength
		{
			get
			{
				if (this.nBitLength == -1)
				{
					this.nBitLength = ((this.sign != 0) ? BigInteger.CalcBitLength(this.sign, 0, this.magnitude) : 0);
				}
				return this.nBitLength;
			}
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x000331DC File Offset: 0x000313DC
		private static int BitLen(int w)
		{
			uint num = (uint)w >> 24;
			if (num != 0U)
			{
				return (int)(24 + BigInteger.BitLengthTable[(int)((UIntPtr)num)]);
			}
			num = (uint)w >> 16;
			if (num != 0U)
			{
				return (int)(16 + BigInteger.BitLengthTable[(int)((UIntPtr)num)]);
			}
			num = (uint)w >> 8;
			if (num != 0U)
			{
				return (int)(8 + BigInteger.BitLengthTable[(int)((UIntPtr)num)]);
			}
			return (int)BigInteger.BitLengthTable[(int)((UIntPtr)w)];
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x00033238 File Offset: 0x00031438
		private bool QuickPow2Check()
		{
			return this.sign > 0 && this.nBits == 1;
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x00033254 File Offset: 0x00031454
		private static int CompareTo(int xIndx, int[] x, int yIndx, int[] y)
		{
			while (xIndx != x.Length && x[xIndx] == 0)
			{
				xIndx++;
			}
			while (yIndx != y.Length && y[yIndx] == 0)
			{
				yIndx++;
			}
			return BigInteger.CompareNoLeadingZeroes(xIndx, x, yIndx, y);
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x000332A0 File Offset: 0x000314A0
		private static int CompareNoLeadingZeroes(int xIndx, int[] x, int yIndx, int[] y)
		{
			int num = x.Length - y.Length - (xIndx - yIndx);
			if (num != 0)
			{
				return (num >= 0) ? 1 : -1;
			}
			while (xIndx < x.Length)
			{
				uint num2 = (uint)x[xIndx++];
				uint num3 = (uint)y[yIndx++];
				if (num2 != num3)
				{
					return (num2 >= num3) ? 1 : -1;
				}
			}
			return 0;
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x00033308 File Offset: 0x00031508
		public int CompareTo(BigInteger value)
		{
			return (this.sign >= value.sign) ? ((this.sign <= value.sign) ? ((this.sign != 0) ? (this.sign * BigInteger.CompareNoLeadingZeroes(0, this.magnitude, 0, value.magnitude)) : 0) : 1) : -1;
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x00033370 File Offset: 0x00031570
		private int[] Divide(int[] x, int[] y)
		{
			int num = 0;
			while (num < x.Length && x[num] == 0)
			{
				num++;
			}
			int num2 = 0;
			while (num2 < y.Length && y[num2] == 0)
			{
				num2++;
			}
			int num3 = BigInteger.CompareNoLeadingZeroes(num, x, num2, y);
			int[] array3;
			if (num3 > 0)
			{
				int num4 = BigInteger.CalcBitLength(1, num2, y);
				int num5 = BigInteger.CalcBitLength(1, num, x);
				int num6 = num5 - num4;
				int num7 = 0;
				int num8 = 0;
				int num9 = num4;
				int[] array;
				int[] array2;
				if (num6 > 0)
				{
					array = new int[(num6 >> 5) + 1];
					array[0] = 1 << num6 % 32;
					array2 = BigInteger.ShiftLeft(y, num6);
					num9 += num6;
				}
				else
				{
					array = new int[]
					{
						1
					};
					int num10 = y.Length - num2;
					array2 = new int[num10];
					Array.Copy(y, num2, array2, 0, num10);
				}
				array3 = new int[array.Length];
				for (;;)
				{
					if (num9 < num5 || BigInteger.CompareNoLeadingZeroes(num, x, num8, array2) >= 0)
					{
						BigInteger.Subtract(num, x, num8, array2);
						BigInteger.AddMagnitudes(array3, array);
						while (x[num] == 0)
						{
							if (++num == x.Length)
							{
								return array3;
							}
						}
						num5 = 32 * (x.Length - num - 1) + BigInteger.BitLen(x[num]);
						if (num5 <= num4)
						{
							if (num5 < num4)
							{
								return array3;
							}
							num3 = BigInteger.CompareNoLeadingZeroes(num, x, num2, y);
							if (num3 <= 0)
							{
								goto Block_10;
							}
						}
					}
					num6 = num9 - num5;
					if (num6 == 1)
					{
						uint num11 = (uint)array2[num8] >> 1;
						uint num12 = (uint)x[num];
						if (num11 > num12)
						{
							num6++;
						}
					}
					if (num6 < 2)
					{
						BigInteger.ShiftRightOneInPlace(num8, array2);
						num9--;
						BigInteger.ShiftRightOneInPlace(num7, array);
					}
					else
					{
						BigInteger.ShiftRightInPlace(num8, array2, num6);
						num9 -= num6;
						BigInteger.ShiftRightInPlace(num7, array, num6);
					}
					while (array2[num8] == 0)
					{
						num8++;
					}
					while (array[num7] == 0)
					{
						num7++;
					}
				}
				return array3;
				Block_10:;
			}
			else
			{
				array3 = new int[1];
			}
			if (num3 == 0)
			{
				BigInteger.AddMagnitudes(array3, BigInteger.One.magnitude);
				Array.Clear(x, num, x.Length - num);
			}
			return array3;
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x000335B4 File Offset: 0x000317B4
		public BigInteger Divide(BigInteger val)
		{
			if (val.sign == 0)
			{
				throw new ArithmeticException("Division by zero error");
			}
			if (this.sign == 0)
			{
				return BigInteger.Zero;
			}
			if (val.QuickPow2Check())
			{
				BigInteger bigInteger = this.Abs().ShiftRight(val.Abs().BitLength - 1);
				return (val.sign != this.sign) ? bigInteger.Negate() : bigInteger;
			}
			int[] x = (int[])this.magnitude.Clone();
			return new BigInteger(this.sign * val.sign, this.Divide(x, val.magnitude), true);
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x0003365C File Offset: 0x0003185C
		public BigInteger[] DivideAndRemainder(BigInteger val)
		{
			if (val.sign == 0)
			{
				throw new ArithmeticException("Division by zero error");
			}
			BigInteger[] array = new BigInteger[2];
			if (this.sign == 0)
			{
				array[0] = BigInteger.Zero;
				array[1] = BigInteger.Zero;
			}
			else if (val.QuickPow2Check())
			{
				int n = val.Abs().BitLength - 1;
				BigInteger bigInteger = this.Abs().ShiftRight(n);
				int[] mag = this.LastNBits(n);
				array[0] = ((val.sign != this.sign) ? bigInteger.Negate() : bigInteger);
				array[1] = new BigInteger(this.sign, mag, true);
			}
			else
			{
				int[] array2 = (int[])this.magnitude.Clone();
				int[] mag2 = this.Divide(array2, val.magnitude);
				array[0] = new BigInteger(this.sign * val.sign, mag2, true);
				array[1] = new BigInteger(this.sign, array2, true);
			}
			return array;
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x00033758 File Offset: 0x00031958
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			BigInteger bigInteger = obj as BigInteger;
			return bigInteger != null && this.sign == bigInteger.sign && this.IsEqualMagnitude(bigInteger);
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x00033798 File Offset: 0x00031998
		private bool IsEqualMagnitude(BigInteger x)
		{
			int[] array = x.magnitude;
			if (this.magnitude.Length != x.magnitude.Length)
			{
				return false;
			}
			for (int i = 0; i < this.magnitude.Length; i++)
			{
				if (this.magnitude[i] != x.magnitude[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x000337F4 File Offset: 0x000319F4
		public override int GetHashCode()
		{
			int num = this.magnitude.Length;
			if (this.magnitude.Length > 0)
			{
				num ^= this.magnitude[0];
				if (this.magnitude.Length > 1)
				{
					num ^= this.magnitude[this.magnitude.Length - 1];
				}
			}
			return (this.sign >= 0) ? num : (~num);
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x0003385C File Offset: 0x00031A5C
		private BigInteger Inc()
		{
			if (this.sign == 0)
			{
				return BigInteger.One;
			}
			if (this.sign < 0)
			{
				return new BigInteger(-1, BigInteger.doSubBigLil(this.magnitude, BigInteger.One.magnitude), true);
			}
			return this.AddToMagnitude(BigInteger.One.magnitude);
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000972 RID: 2418 RVA: 0x000338B4 File Offset: 0x00031AB4
		public int IntValue
		{
			get
			{
				if (this.sign == 0)
				{
					return 0;
				}
				int num = this.magnitude.Length;
				int num2 = this.magnitude[num - 1];
				return (this.sign >= 0) ? num2 : (-num2);
			}
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x000338F8 File Offset: 0x00031AF8
		public bool IsProbablePrime(int certainty)
		{
			if (certainty <= 0)
			{
				return true;
			}
			BigInteger bigInteger = this.Abs();
			if (!bigInteger.TestBit(0))
			{
				return bigInteger.Equals(BigInteger.Two);
			}
			return !bigInteger.Equals(BigInteger.One) && bigInteger.CheckProbablePrime(certainty, BigInteger.RandomSource);
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x0003394C File Offset: 0x00031B4C
		private bool CheckProbablePrime(int certainty, Random random)
		{
			int num = Math.Min(this.BitLength - 1, BigInteger.primeLists.Length);
			for (int i = 0; i < num; i++)
			{
				int num2 = this.Remainder(BigInteger.primeProducts[i]);
				foreach (int num3 in BigInteger.primeLists[i])
				{
					if (num2 % num3 == 0)
					{
						return this.BitLength < 16 && this.IntValue == num3;
					}
				}
			}
			return this.RabinMillerTest(certainty, random);
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x000339E4 File Offset: 0x00031BE4
		public bool RabinMillerTest(int certainty, Random random)
		{
			int lowestSetBitMaskFirst = this.GetLowestSetBitMaskFirst(-2);
			BigInteger e = this.ShiftRight(lowestSetBitMaskFirst);
			BigInteger bigInteger = BigInteger.One.ShiftLeft(32 * this.magnitude.Length).Remainder(this);
			BigInteger bigInteger2 = this.Subtract(bigInteger);
			for (;;)
			{
				BigInteger bigInteger3 = new BigInteger(this.BitLength, random);
				if (bigInteger3.sign != 0 && bigInteger3.CompareTo(this) < 0 && !bigInteger3.IsEqualMagnitude(bigInteger) && !bigInteger3.IsEqualMagnitude(bigInteger2))
				{
					BigInteger bigInteger4 = BigInteger.ModPowMonty(bigInteger3, e, this, false);
					if (!bigInteger4.Equals(bigInteger))
					{
						int num = 0;
						while (!bigInteger4.Equals(bigInteger2))
						{
							if (++num == lowestSetBitMaskFirst)
							{
								return false;
							}
							bigInteger4 = BigInteger.ModPowMonty(bigInteger4, BigInteger.Two, this, false);
							if (bigInteger4.Equals(bigInteger))
							{
								return false;
							}
						}
					}
					certainty -= 2;
					if (certainty <= 0)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000976 RID: 2422 RVA: 0x00033AD8 File Offset: 0x00031CD8
		public long LongValue
		{
			get
			{
				if (this.sign == 0)
				{
					return 0L;
				}
				int num = this.magnitude.Length;
				long num2 = (long)this.magnitude[num - 1] & (long)((ulong)-1);
				if (num > 1)
				{
					num2 |= ((long)this.magnitude[num - 2] & (long)((ulong)-1)) << 32;
				}
				return (this.sign >= 0) ? num2 : (-num2);
			}
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x00033B3C File Offset: 0x00031D3C
		public BigInteger Mod(BigInteger m)
		{
			if (m.sign < 1)
			{
				throw new ArithmeticException("Modulus must be positive");
			}
			BigInteger bigInteger = this.Remainder(m);
			return (bigInteger.sign < 0) ? bigInteger.Add(m) : bigInteger;
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x00033B84 File Offset: 0x00031D84
		public BigInteger ModInverse(BigInteger m)
		{
			if (m.sign < 1)
			{
				throw new ArithmeticException("Modulus must be positive");
			}
			if (m.QuickPow2Check())
			{
				return this.ModInversePow2(m);
			}
			BigInteger a = this.Remainder(m);
			BigInteger bigInteger2;
			BigInteger bigInteger = BigInteger.ExtEuclid(a, m, out bigInteger2);
			if (!bigInteger.Equals(BigInteger.One))
			{
				throw new ArithmeticException("Numbers not relatively prime.");
			}
			if (bigInteger2.sign < 0)
			{
				bigInteger2 = bigInteger2.Add(m);
			}
			return bigInteger2;
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x00033C00 File Offset: 0x00031E00
		private BigInteger ModInversePow2(BigInteger m)
		{
			if (!this.TestBit(0))
			{
				throw new ArithmeticException("Numbers not relatively prime.");
			}
			int num = m.BitLength - 1;
			long num2 = BigInteger.ModInverse64(this.LongValue);
			if (num < 64)
			{
				num2 &= (1L << num) - 1L;
			}
			BigInteger bigInteger = BigInteger.ValueOf(num2);
			if (num > 64)
			{
				BigInteger val = this.Remainder(m);
				int num3 = 64;
				do
				{
					BigInteger n = bigInteger.Multiply(val).Remainder(m);
					bigInteger = bigInteger.Multiply(BigInteger.Two.Subtract(n)).Remainder(m);
					num3 <<= 1;
				}
				while (num3 < num);
			}
			if (bigInteger.sign < 0)
			{
				bigInteger = bigInteger.Add(m);
			}
			return bigInteger;
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x00033CB4 File Offset: 0x00031EB4
		private static int ModInverse32(int d)
		{
			int num = d + ((d + 1 & 4) << 1);
			num *= 2 - d * num;
			num *= 2 - d * num;
			return num * (2 - d * num);
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x00033CE4 File Offset: 0x00031EE4
		private static long ModInverse64(long d)
		{
			long num = d + ((d + 1L & 4L) << 1);
			num *= 2L - d * num;
			num *= 2L - d * num;
			num *= 2L - d * num;
			return num * (2L - d * num);
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x00033D24 File Offset: 0x00031F24
		private static BigInteger ExtEuclid(BigInteger a, BigInteger b, out BigInteger u1Out)
		{
			BigInteger bigInteger = BigInteger.One;
			BigInteger bigInteger2 = BigInteger.Zero;
			BigInteger bigInteger3 = a;
			BigInteger bigInteger4 = b;
			if (bigInteger4.sign > 0)
			{
				for (;;)
				{
					BigInteger[] array = bigInteger3.DivideAndRemainder(bigInteger4);
					bigInteger3 = bigInteger4;
					bigInteger4 = array[1];
					BigInteger bigInteger5 = bigInteger;
					bigInteger = bigInteger2;
					if (bigInteger4.sign <= 0)
					{
						break;
					}
					bigInteger2 = bigInteger5.Subtract(bigInteger2.Multiply(array[0]));
				}
			}
			u1Out = bigInteger;
			return bigInteger3;
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x00033D94 File Offset: 0x00031F94
		public BigInteger ModPow(BigInteger e, BigInteger m)
		{
			if (m.sign < 1)
			{
				throw new ArithmeticException("Modulus must be positive");
			}
			if (m.Equals(BigInteger.One))
			{
				return BigInteger.Zero;
			}
			if (e.sign == 0)
			{
				return BigInteger.One;
			}
			if (this.sign == 0)
			{
				return BigInteger.Zero;
			}
			bool flag = e.sign < 0;
			if (flag)
			{
				e = e.Negate();
			}
			BigInteger bigInteger = this.Mod(m);
			if (!e.Equals(BigInteger.One))
			{
				if ((m.magnitude[m.magnitude.Length - 1] & 1) == 0)
				{
					bigInteger = BigInteger.ModPowBarrett(bigInteger, e, m);
				}
				else
				{
					bigInteger = BigInteger.ModPowMonty(bigInteger, e, m, true);
				}
			}
			if (flag)
			{
				bigInteger = bigInteger.ModInverse(m);
			}
			return bigInteger;
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x00033E60 File Offset: 0x00032060
		private static BigInteger ModPowBarrett(BigInteger b, BigInteger e, BigInteger m)
		{
			int num = m.magnitude.Length;
			BigInteger mr = BigInteger.One.ShiftLeft(num + 1 << 5);
			BigInteger yu = BigInteger.One.ShiftLeft(num << 6).Divide(m);
			int num2 = 0;
			int i = e.BitLength;
			while (i > BigInteger.ExpWindowThresholds[num2])
			{
				num2++;
			}
			int num3 = 1 << num2;
			BigInteger[] array = new BigInteger[num3];
			array[0] = b;
			BigInteger bigInteger = BigInteger.ReduceBarrett(b.Square(), m, mr, yu);
			for (int j = 1; j < num3; j++)
			{
				array[j] = BigInteger.ReduceBarrett(array[j - 1].Multiply(bigInteger), m, mr, yu);
			}
			int[] windowList = BigInteger.GetWindowList(e.magnitude, num2);
			int num4 = windowList[0];
			int num5 = num4 & 255;
			int num6 = num4 >> 8;
			BigInteger bigInteger2;
			if (num5 == 1)
			{
				bigInteger2 = bigInteger;
				num6--;
			}
			else
			{
				bigInteger2 = array[num5 >> 1];
			}
			int num7 = 1;
			while ((num4 = windowList[num7++]) != -1)
			{
				num5 = (num4 & 255);
				int num8 = num6 + (int)BigInteger.BitLengthTable[num5];
				for (int k = 0; k < num8; k++)
				{
					bigInteger2 = BigInteger.ReduceBarrett(bigInteger2.Square(), m, mr, yu);
				}
				bigInteger2 = BigInteger.ReduceBarrett(bigInteger2.Multiply(array[num5 >> 1]), m, mr, yu);
				num6 = num4 >> 8;
			}
			for (int l = 0; l < num6; l++)
			{
				bigInteger2 = BigInteger.ReduceBarrett(bigInteger2.Square(), m, mr, yu);
			}
			return bigInteger2;
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x00033FFC File Offset: 0x000321FC
		private static BigInteger ReduceBarrett(BigInteger x, BigInteger m, BigInteger mr, BigInteger yu)
		{
			int bitLength = x.BitLength;
			int bitLength2 = m.BitLength;
			if (bitLength < bitLength2)
			{
				return x;
			}
			if (bitLength - bitLength2 > 1)
			{
				int num = m.magnitude.Length;
				BigInteger bigInteger = x.DivideWords(num - 1);
				BigInteger bigInteger2 = bigInteger.Multiply(yu);
				BigInteger bigInteger3 = bigInteger2.DivideWords(num + 1);
				BigInteger bigInteger4 = x.RemainderWords(num + 1);
				BigInteger bigInteger5 = bigInteger3.Multiply(m);
				BigInteger n = bigInteger5.RemainderWords(num + 1);
				x = bigInteger4.Subtract(n);
				if (x.sign < 0)
				{
					x = x.Add(mr);
				}
			}
			while (x.CompareTo(m) >= 0)
			{
				x = x.Subtract(m);
			}
			return x;
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x000340B0 File Offset: 0x000322B0
		private static BigInteger ModPowMonty(BigInteger b, BigInteger e, BigInteger m, bool convert)
		{
			int num = m.magnitude.Length;
			int num2 = 32 * num;
			bool flag = m.BitLength + 2 <= num2;
			uint mquote = (uint)m.GetMQuote();
			if (convert)
			{
				b = b.ShiftLeft(num2).Remainder(m);
			}
			int[] a = new int[num + 1];
			int[] array = b.magnitude;
			if (array.Length < num)
			{
				int[] array2 = new int[num];
				array.CopyTo(array2, num - array.Length);
				array = array2;
			}
			int num3 = 0;
			if (e.magnitude.Length > 1 || e.BitCount > 2)
			{
				int i = e.BitLength;
				while (i > BigInteger.ExpWindowThresholds[num3])
				{
					num3++;
				}
			}
			int num4 = 1 << num3;
			int[][] array3 = new int[num4][];
			array3[0] = array;
			int[] array4 = Arrays.Clone(array);
			BigInteger.SquareMonty(a, array4, m.magnitude, mquote, flag);
			for (int j = 1; j < num4; j++)
			{
				array3[j] = Arrays.Clone(array3[j - 1]);
				BigInteger.MultiplyMonty(a, array3[j], array4, m.magnitude, mquote, flag);
			}
			int[] windowList = BigInteger.GetWindowList(e.magnitude, num3);
			int num5 = windowList[0];
			int num6 = num5 & 255;
			int num7 = num5 >> 8;
			int[] array5;
			if (num6 == 1)
			{
				array5 = array4;
				num7--;
			}
			else
			{
				array5 = Arrays.Clone(array3[num6 >> 1]);
			}
			int num8 = 1;
			while ((num5 = windowList[num8++]) != -1)
			{
				num6 = (num5 & 255);
				int num9 = num7 + (int)BigInteger.BitLengthTable[num6];
				for (int k = 0; k < num9; k++)
				{
					BigInteger.SquareMonty(a, array5, m.magnitude, mquote, flag);
				}
				BigInteger.MultiplyMonty(a, array5, array3[num6 >> 1], m.magnitude, mquote, flag);
				num7 = num5 >> 8;
			}
			for (int l = 0; l < num7; l++)
			{
				BigInteger.SquareMonty(a, array5, m.magnitude, mquote, flag);
			}
			if (convert)
			{
				BigInteger.MontgomeryReduce(array5, m.magnitude, mquote);
			}
			else if (flag && BigInteger.CompareTo(0, array5, 0, m.magnitude) >= 0)
			{
				BigInteger.Subtract(0, array5, 0, m.magnitude);
			}
			return new BigInteger(1, array5, true);
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x00034314 File Offset: 0x00032514
		private static int[] GetWindowList(int[] mag, int extraBits)
		{
			int num = mag[0];
			int num2 = BigInteger.BitLen(num);
			int num3 = ((mag.Length - 1 << 5) + num2) / (1 + extraBits) + 2;
			int[] array = new int[num3];
			int num4 = 0;
			int i = 33 - num2;
			num <<= i;
			int num5 = 1;
			int num6 = 1 << extraBits;
			int num7 = 0;
			int num8 = 0;
			for (;;)
			{
				while (i < 32)
				{
					if (num5 < num6)
					{
						num5 = (num5 << 1 | (int)((uint)num >> 31));
					}
					else if (num < 0)
					{
						array[num4++] = BigInteger.CreateWindowEntry(num5, num7);
						num5 = 1;
						num7 = 0;
					}
					else
					{
						num7++;
					}
					num <<= 1;
					i++;
				}
				if (++num8 == mag.Length)
				{
					break;
				}
				num = mag[num8];
				i = 0;
			}
			array[num4++] = BigInteger.CreateWindowEntry(num5, num7);
			array[num4] = -1;
			return array;
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x00034400 File Offset: 0x00032600
		private static int CreateWindowEntry(int mult, int zeroes)
		{
			while ((mult & 1) == 0)
			{
				mult >>= 1;
				zeroes++;
			}
			return mult | zeroes << 8;
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x00034420 File Offset: 0x00032620
		private static int[] Square(int[] w, int[] x)
		{
			int num = w.Length - 1;
			ulong num3;
			for (int i = x.Length - 1; i > 0; i--)
			{
				ulong num2 = (ulong)x[i];
				num3 = num2 * num2 + (ulong)w[num];
				w[num] = (int)num3;
				num3 >>= 32;
				for (int j = i - 1; j >= 0; j--)
				{
					ulong num4 = num2 * (ulong)x[j];
					num3 += ((ulong)w[--num] & (ulong)-1) + (ulong)((ulong)((uint)num4) << 1);
					w[num] = (int)num3;
					num3 = (num3 >> 32) + (num4 >> 31);
				}
				num3 += (ulong)w[--num];
				w[num] = (int)num3;
				if (--num >= 0)
				{
					w[num] = (int)(num3 >> 32);
				}
				num += i;
			}
			num3 = (ulong)x[0];
			num3 = num3 * num3 + (ulong)w[num];
			w[num] = (int)num3;
			if (--num >= 0)
			{
				w[num] += (int)(num3 >> 32);
			}
			return w;
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x00034508 File Offset: 0x00032708
		private static int[] Multiply(int[] x, int[] y, int[] z)
		{
			int num = z.Length;
			if (num < 1)
			{
				return x;
			}
			int num2 = x.Length - y.Length;
			do
			{
				long num3 = (long)z[--num] & (long)((ulong)-1);
				long num4 = 0L;
				if (num3 != 0L)
				{
					for (int i = y.Length - 1; i >= 0; i--)
					{
						num4 += num3 * ((long)y[i] & (long)((ulong)-1)) + ((long)x[num2 + i] & (long)((ulong)-1));
						x[num2 + i] = (int)num4;
						num4 = (long)((ulong)num4 >> 32);
					}
				}
				num2--;
				if (num2 >= 0)
				{
					x[num2] = (int)num4;
				}
			}
			while (num > 0);
			return x;
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x000345A0 File Offset: 0x000327A0
		private int GetMQuote()
		{
			if (this.mQuote != 0)
			{
				return this.mQuote;
			}
			int d = -this.magnitude[this.magnitude.Length - 1];
			return this.mQuote = BigInteger.ModInverse32(d);
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x000345E4 File Offset: 0x000327E4
		private static void MontgomeryReduce(int[] x, int[] m, uint mDash)
		{
			int num = m.Length;
			for (int i = num - 1; i >= 0; i--)
			{
				uint num2 = (uint)x[num - 1];
				ulong num3 = (ulong)(num2 * mDash);
				ulong num4 = num3 * (ulong)m[num - 1] + (ulong)num2;
				num4 >>= 32;
				for (int j = num - 2; j >= 0; j--)
				{
					num4 += num3 * (ulong)m[j] + (ulong)x[j];
					x[j + 1] = (int)num4;
					num4 >>= 32;
				}
				x[0] = (int)num4;
			}
			if (BigInteger.CompareTo(0, x, 0, m) >= 0)
			{
				BigInteger.Subtract(0, x, 0, m);
			}
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x00034684 File Offset: 0x00032884
		private static void MultiplyMonty(int[] a, int[] x, int[] y, int[] m, uint mDash, bool smallMontyModulus)
		{
			int num = m.Length;
			if (num == 1)
			{
				x[0] = (int)BigInteger.MultiplyMontyNIsOne((uint)x[0], (uint)y[0], (uint)m[0], mDash);
				return;
			}
			uint num2 = (uint)y[num - 1];
			ulong num3 = (ulong)x[num - 1];
			ulong num4 = num3 * (ulong)num2;
			ulong num5 = (ulong)((uint)num4 * mDash);
			ulong num6 = num5 * (ulong)m[num - 1];
			num4 += (ulong)((uint)num6);
			num4 = (num4 >> 32) + (num6 >> 32);
			for (int i = num - 2; i >= 0; i--)
			{
				ulong num7 = num3 * (ulong)y[i];
				num6 = num5 * (ulong)m[i];
				num4 += (num7 & (ulong)-1) + (ulong)((uint)num6);
				a[i + 2] = (int)num4;
				num4 = (num4 >> 32) + (num7 >> 32) + (num6 >> 32);
			}
			a[1] = (int)num4;
			int num8 = (int)(num4 >> 32);
			for (int j = num - 2; j >= 0; j--)
			{
				uint num9 = (uint)a[num];
				ulong num10 = (ulong)x[j];
				ulong num11 = num10 * (ulong)num2;
				ulong num12 = (num11 & (ulong)-1) + (ulong)num9;
				ulong num13 = (ulong)((uint)num12 * mDash);
				ulong num14 = num13 * (ulong)m[num - 1];
				num12 += (ulong)((uint)num14);
				num12 = (num12 >> 32) + (num11 >> 32) + (num14 >> 32);
				for (int k = num - 2; k >= 0; k--)
				{
					num11 = num10 * (ulong)y[k];
					num14 = num13 * (ulong)m[k];
					num12 += (num11 & (ulong)-1) + (ulong)((uint)num14) + (ulong)a[k + 1];
					a[k + 2] = (int)num12;
					num12 = (num12 >> 32) + (num11 >> 32) + (num14 >> 32);
				}
				num12 += (ulong)num8;
				a[1] = (int)num12;
				num8 = (int)(num12 >> 32);
			}
			a[0] = num8;
			if (!smallMontyModulus && BigInteger.CompareTo(0, a, 0, m) >= 0)
			{
				BigInteger.Subtract(0, a, 0, m);
			}
			Array.Copy(a, 1, x, 0, num);
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x00034858 File Offset: 0x00032A58
		private static void SquareMonty(int[] a, int[] x, int[] m, uint mDash, bool smallMontyModulus)
		{
			int num = m.Length;
			if (num == 1)
			{
				uint num2 = (uint)x[0];
				x[0] = (int)BigInteger.MultiplyMontyNIsOne(num2, num2, (uint)m[0], mDash);
				return;
			}
			ulong num3 = (ulong)x[num - 1];
			ulong num4 = num3 * num3;
			ulong num5 = (ulong)((uint)num4 * mDash);
			ulong num6 = num5 * (ulong)m[num - 1];
			num4 += (ulong)((uint)num6);
			num4 = (num4 >> 32) + (num6 >> 32);
			for (int i = num - 2; i >= 0; i--)
			{
				ulong num7 = num3 * (ulong)x[i];
				num6 = num5 * (ulong)m[i];
				num4 += (num6 & (ulong)-1) + (ulong)((ulong)((uint)num7) << 1);
				a[i + 2] = (int)num4;
				num4 = (num4 >> 32) + (num7 >> 31) + (num6 >> 32);
			}
			a[1] = (int)num4;
			int num8 = (int)(num4 >> 32);
			for (int j = num - 2; j >= 0; j--)
			{
				uint num9 = (uint)a[num];
				ulong num10 = (ulong)(num9 * mDash);
				ulong num11 = num10 * (ulong)m[num - 1] + (ulong)num9;
				num11 >>= 32;
				for (int k = num - 2; k > j; k--)
				{
					num11 += num10 * (ulong)m[k] + (ulong)a[k + 1];
					a[k + 2] = (int)num11;
					num11 >>= 32;
				}
				ulong num12 = (ulong)x[j];
				ulong num13 = num12 * num12;
				ulong num14 = num10 * (ulong)m[j];
				num11 += (num13 & (ulong)-1) + (ulong)((uint)num14) + (ulong)a[j + 1];
				a[j + 2] = (int)num11;
				num11 = (num11 >> 32) + (num13 >> 32) + (num14 >> 32);
				for (int l = j - 1; l >= 0; l--)
				{
					ulong num15 = num12 * (ulong)x[l];
					ulong num16 = num10 * (ulong)m[l];
					num11 += (num16 & (ulong)-1) + (ulong)((ulong)((uint)num15) << 1) + (ulong)a[l + 1];
					a[l + 2] = (int)num11;
					num11 = (num11 >> 32) + (num15 >> 31) + (num16 >> 32);
				}
				num11 += (ulong)num8;
				a[1] = (int)num11;
				num8 = (int)(num11 >> 32);
			}
			a[0] = num8;
			if (!smallMontyModulus && BigInteger.CompareTo(0, a, 0, m) >= 0)
			{
				BigInteger.Subtract(0, a, 0, m);
			}
			Array.Copy(a, 1, x, 0, num);
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x00034A84 File Offset: 0x00032C84
		private static uint MultiplyMontyNIsOne(uint x, uint y, uint m, uint mDash)
		{
			ulong num = (ulong)x * (ulong)y;
			uint num2 = (uint)num * mDash;
			ulong num3 = (ulong)m;
			ulong num4 = num3 * (ulong)num2;
			num += (ulong)((uint)num4);
			num = (num >> 32) + (num4 >> 32);
			if (num > num3)
			{
				num -= num3;
			}
			return (uint)num;
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x00034AC4 File Offset: 0x00032CC4
		public BigInteger Multiply(BigInteger val)
		{
			if (val == this)
			{
				return this.Square();
			}
			if ((this.sign & val.sign) == 0)
			{
				return BigInteger.Zero;
			}
			if (val.QuickPow2Check())
			{
				BigInteger bigInteger = this.ShiftLeft(val.Abs().BitLength - 1);
				return (val.sign <= 0) ? bigInteger.Negate() : bigInteger;
			}
			if (this.QuickPow2Check())
			{
				BigInteger bigInteger2 = val.ShiftLeft(this.Abs().BitLength - 1);
				return (this.sign <= 0) ? bigInteger2.Negate() : bigInteger2;
			}
			int num = this.magnitude.Length + val.magnitude.Length;
			int[] array = new int[num];
			BigInteger.Multiply(array, this.magnitude, val.magnitude);
			int signum = this.sign ^ val.sign ^ 1;
			return new BigInteger(signum, array, true);
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x00034BB0 File Offset: 0x00032DB0
		public BigInteger Square()
		{
			if (this.sign == 0)
			{
				return BigInteger.Zero;
			}
			if (this.QuickPow2Check())
			{
				return this.ShiftLeft(this.Abs().BitLength - 1);
			}
			int num = this.magnitude.Length << 1;
			if ((uint)this.magnitude[0] >> 16 == 0U)
			{
				num--;
			}
			int[] array = new int[num];
			BigInteger.Square(array, this.magnitude);
			return new BigInteger(1, array, false);
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x00034C28 File Offset: 0x00032E28
		public BigInteger Negate()
		{
			if (this.sign == 0)
			{
				return this;
			}
			return new BigInteger(-this.sign, this.magnitude, false);
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x00034C4C File Offset: 0x00032E4C
		public BigInteger Not()
		{
			return this.Inc().Negate();
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x00034C5C File Offset: 0x00032E5C
		public BigInteger Pow(int exp)
		{
			if (exp <= 0)
			{
				if (exp < 0)
				{
					throw new ArithmeticException("Negative exponent");
				}
				return BigInteger.One;
			}
			else
			{
				if (this.sign == 0)
				{
					return this;
				}
				if (!this.QuickPow2Check())
				{
					BigInteger bigInteger = BigInteger.One;
					BigInteger bigInteger2 = this;
					for (;;)
					{
						if ((exp & 1) == 1)
						{
							bigInteger = bigInteger.Multiply(bigInteger2);
						}
						exp >>= 1;
						if (exp == 0)
						{
							break;
						}
						bigInteger2 = bigInteger2.Multiply(bigInteger2);
					}
					return bigInteger;
				}
				long num = (long)exp * (long)(this.BitLength - 1);
				if (num > 2147483647L)
				{
					throw new ArithmeticException("Result too large");
				}
				return BigInteger.One.ShiftLeft((int)num);
			}
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x00034D10 File Offset: 0x00032F10
		private int Remainder(int m)
		{
			long num = 0L;
			for (int i = 0; i < this.magnitude.Length; i++)
			{
				long num2 = (long)((ulong)this.magnitude[i]);
				num = (num << 32 | num2) % (long)m;
			}
			return (int)num;
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x00034D50 File Offset: 0x00032F50
		private static int[] Remainder(int[] x, int[] y)
		{
			int num = 0;
			while (num < x.Length && x[num] == 0)
			{
				num++;
			}
			int num2 = 0;
			while (num2 < y.Length && y[num2] == 0)
			{
				num2++;
			}
			int num3 = BigInteger.CompareNoLeadingZeroes(num, x, num2, y);
			if (num3 > 0)
			{
				int num4 = BigInteger.CalcBitLength(1, num2, y);
				int num5 = BigInteger.CalcBitLength(1, num, x);
				int num6 = num5 - num4;
				int num7 = 0;
				int num8 = num4;
				int[] array;
				if (num6 > 0)
				{
					array = BigInteger.ShiftLeft(y, num6);
					num8 += num6;
				}
				else
				{
					int num9 = y.Length - num2;
					array = new int[num9];
					Array.Copy(y, num2, array, 0, num9);
				}
				for (;;)
				{
					if (num8 < num5 || BigInteger.CompareNoLeadingZeroes(num, x, num7, array) >= 0)
					{
						BigInteger.Subtract(num, x, num7, array);
						while (x[num] == 0)
						{
							if (++num == x.Length)
							{
								return x;
							}
						}
						num5 = 32 * (x.Length - num - 1) + BigInteger.BitLen(x[num]);
						if (num5 <= num4)
						{
							if (num5 < num4)
							{
								return x;
							}
							num3 = BigInteger.CompareNoLeadingZeroes(num, x, num2, y);
							if (num3 <= 0)
							{
								goto Block_10;
							}
						}
					}
					num6 = num8 - num5;
					if (num6 == 1)
					{
						uint num10 = (uint)array[num7] >> 1;
						uint num11 = (uint)x[num];
						if (num10 > num11)
						{
							num6++;
						}
					}
					if (num6 < 2)
					{
						BigInteger.ShiftRightOneInPlace(num7, array);
						num8--;
					}
					else
					{
						BigInteger.ShiftRightInPlace(num7, array, num6);
						num8 -= num6;
					}
					while (array[num7] == 0)
					{
						num7++;
					}
				}
				return x;
				Block_10:;
			}
			if (num3 == 0)
			{
				Array.Clear(x, num, x.Length - num);
			}
			return x;
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x00034F0C File Offset: 0x0003310C
		public BigInteger Remainder(BigInteger n)
		{
			if (n.sign == 0)
			{
				throw new ArithmeticException("Division by zero error");
			}
			if (this.sign == 0)
			{
				return BigInteger.Zero;
			}
			if (n.magnitude.Length == 1)
			{
				int num = n.magnitude[0];
				if (num > 0)
				{
					if (num == 1)
					{
						return BigInteger.Zero;
					}
					int num2 = this.Remainder(num);
					return (num2 != 0) ? new BigInteger(this.sign, new int[]
					{
						num2
					}, false) : BigInteger.Zero;
				}
			}
			if (BigInteger.CompareNoLeadingZeroes(0, this.magnitude, 0, n.magnitude) < 0)
			{
				return this;
			}
			int[] array;
			if (n.QuickPow2Check())
			{
				array = this.LastNBits(n.Abs().BitLength - 1);
			}
			else
			{
				array = (int[])this.magnitude.Clone();
				array = BigInteger.Remainder(array, n.magnitude);
			}
			return new BigInteger(this.sign, array, true);
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x00035004 File Offset: 0x00033204
		private int[] LastNBits(int n)
		{
			if (n < 1)
			{
				return BigInteger.ZeroMagnitude;
			}
			int num = (n + 32 - 1) / 32;
			num = Math.Min(num, this.magnitude.Length);
			int[] array = new int[num];
			Array.Copy(this.magnitude, this.magnitude.Length - num, array, 0, num);
			int num2 = (num << 5) - n;
			if (num2 > 0)
			{
				array[0] &= (int)(uint.MaxValue >> num2);
			}
			return array;
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x00035078 File Offset: 0x00033278
		private BigInteger DivideWords(int w)
		{
			int num = this.magnitude.Length;
			if (w >= num)
			{
				return BigInteger.Zero;
			}
			int[] array = new int[num - w];
			Array.Copy(this.magnitude, 0, array, 0, num - w);
			return new BigInteger(this.sign, array, false);
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x000350C4 File Offset: 0x000332C4
		private BigInteger RemainderWords(int w)
		{
			int num = this.magnitude.Length;
			if (w >= num)
			{
				return this;
			}
			int[] array = new int[w];
			Array.Copy(this.magnitude, num - w, array, 0, w);
			return new BigInteger(this.sign, array, false);
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x00035108 File Offset: 0x00033308
		private static int[] ShiftLeft(int[] mag, int n)
		{
			int num = (int)((uint)n >> 5);
			int num2 = n & 31;
			int num3 = mag.Length;
			int[] array;
			if (num2 == 0)
			{
				array = new int[num3 + num];
				mag.CopyTo(array, 0);
			}
			else
			{
				int num4 = 0;
				int num5 = 32 - num2;
				int num6 = (int)((uint)mag[0] >> num5);
				if (num6 != 0)
				{
					array = new int[num3 + num + 1];
					array[num4++] = num6;
				}
				else
				{
					array = new int[num3 + num];
				}
				int num7 = mag[0];
				for (int i = 0; i < num3 - 1; i++)
				{
					int num8 = mag[i + 1];
					array[num4++] = (num7 << num2 | (int)((uint)num8 >> num5));
					num7 = num8;
				}
				array[num4] = mag[num3 - 1] << num2;
			}
			return array;
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x000351D0 File Offset: 0x000333D0
		public BigInteger ShiftLeft(int n)
		{
			if (this.sign == 0 || this.magnitude.Length == 0)
			{
				return BigInteger.Zero;
			}
			if (n == 0)
			{
				return this;
			}
			if (n < 0)
			{
				return this.ShiftRight(-n);
			}
			BigInteger bigInteger = new BigInteger(this.sign, BigInteger.ShiftLeft(this.magnitude, n), true);
			if (this.nBits != -1)
			{
				bigInteger.nBits = ((this.sign <= 0) ? (this.nBits + n) : this.nBits);
			}
			if (this.nBitLength != -1)
			{
				bigInteger.nBitLength = this.nBitLength + n;
			}
			return bigInteger;
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x00035278 File Offset: 0x00033478
		private static void ShiftRightInPlace(int start, int[] mag, int n)
		{
			int num = (int)(((uint)n >> 5) + (uint)start);
			int num2 = n & 31;
			int num3 = mag.Length - 1;
			if (num != start)
			{
				int num4 = num - start;
				for (int i = num3; i >= num; i--)
				{
					mag[i] = mag[i - num4];
				}
				for (int j = num - 1; j >= start; j--)
				{
					mag[j] = 0;
				}
			}
			if (num2 != 0)
			{
				int num5 = 32 - num2;
				int num6 = mag[num3];
				for (int k = num3; k > num; k--)
				{
					int num7 = mag[k - 1];
					mag[k] = (int)((uint)num6 >> num2 | (uint)((uint)num7 << num5));
					num6 = num7;
				}
				mag[num] = (int)((uint)mag[num] >> num2);
			}
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x00035330 File Offset: 0x00033530
		private static void ShiftRightOneInPlace(int start, int[] mag)
		{
			int num = mag.Length;
			int num2 = mag[num - 1];
			while (--num > start)
			{
				int num3 = mag[num - 1];
				mag[num] = (int)((uint)num2 >> 1 | (uint)((uint)num3 << 31));
				num2 = num3;
			}
			mag[start] = (int)((uint)mag[start] >> 1);
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x00035374 File Offset: 0x00033574
		public BigInteger ShiftRight(int n)
		{
			if (n == 0)
			{
				return this;
			}
			if (n < 0)
			{
				return this.ShiftLeft(-n);
			}
			if (n >= this.BitLength)
			{
				return (this.sign >= 0) ? BigInteger.Zero : BigInteger.One.Negate();
			}
			int num = this.BitLength - n + 31 >> 5;
			int[] array = new int[num];
			int num2 = n >> 5;
			int num3 = n & 31;
			if (num3 == 0)
			{
				Array.Copy(this.magnitude, 0, array, 0, array.Length);
			}
			else
			{
				int num4 = 32 - num3;
				int num5 = this.magnitude.Length - 1 - num2;
				for (int i = num - 1; i >= 0; i--)
				{
					array[i] = (int)((uint)this.magnitude[num5--] >> (num3 & 31));
					if (num5 >= 0)
					{
						array[i] |= this.magnitude[num5] << num4;
					}
				}
			}
			return new BigInteger(this.sign, array, false);
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600099A RID: 2458 RVA: 0x00035474 File Offset: 0x00033674
		public int SignValue
		{
			get
			{
				return this.sign;
			}
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x0003547C File Offset: 0x0003367C
		private static int[] Subtract(int xStart, int[] x, int yStart, int[] y)
		{
			int num = x.Length;
			int num2 = y.Length;
			int num3 = 0;
			do
			{
				long num4 = ((long)x[--num] & (long)((ulong)-1)) - ((long)y[--num2] & (long)((ulong)-1)) + (long)num3;
				x[num] = (int)num4;
				num3 = (int)(num4 >> 63);
			}
			while (num2 > yStart);
			if (num3 != 0)
			{
				while (--x[--num] == -1)
				{
				}
			}
			return x;
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x000354E8 File Offset: 0x000336E8
		public BigInteger Subtract(BigInteger n)
		{
			if (n.sign == 0)
			{
				return this;
			}
			if (this.sign == 0)
			{
				return n.Negate();
			}
			if (this.sign != n.sign)
			{
				return this.Add(n.Negate());
			}
			int num = BigInteger.CompareNoLeadingZeroes(0, this.magnitude, 0, n.magnitude);
			if (num == 0)
			{
				return BigInteger.Zero;
			}
			BigInteger bigInteger;
			BigInteger bigInteger2;
			if (num < 0)
			{
				bigInteger = n;
				bigInteger2 = this;
			}
			else
			{
				bigInteger = this;
				bigInteger2 = n;
			}
			return new BigInteger(this.sign * num, BigInteger.doSubBigLil(bigInteger.magnitude, bigInteger2.magnitude), true);
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x00035588 File Offset: 0x00033788
		private static int[] doSubBigLil(int[] bigMag, int[] lilMag)
		{
			int[] x = (int[])bigMag.Clone();
			return BigInteger.Subtract(0, x, 0, lilMag);
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x000355AC File Offset: 0x000337AC
		public byte[] ToByteArray()
		{
			return this.ToByteArray(false);
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x000355B8 File Offset: 0x000337B8
		public byte[] ToByteArrayUnsigned()
		{
			return this.ToByteArray(true);
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x000355C4 File Offset: 0x000337C4
		private byte[] ToByteArray(bool unsigned)
		{
			if (this.sign == 0)
			{
				return (!unsigned) ? new byte[1] : BigInteger.ZeroEncoding;
			}
			int num = (!unsigned || this.sign <= 0) ? (this.BitLength + 1) : this.BitLength;
			int byteLength = BigInteger.GetByteLength(num);
			byte[] array = new byte[byteLength];
			int i = this.magnitude.Length;
			int num2 = array.Length;
			if (this.sign > 0)
			{
				while (i > 1)
				{
					uint num3 = (uint)this.magnitude[--i];
					array[--num2] = (byte)num3;
					array[--num2] = (byte)(num3 >> 8);
					array[--num2] = (byte)(num3 >> 16);
					array[--num2] = (byte)(num3 >> 24);
				}
				uint num4;
				for (num4 = (uint)this.magnitude[0]; num4 > 255U; num4 >>= 8)
				{
					array[--num2] = (byte)num4;
				}
				array[num2 - 1] = (byte)num4;
			}
			else
			{
				bool flag = true;
				while (i > 1)
				{
					uint num5 = (uint)(~(uint)this.magnitude[--i]);
					if (flag)
					{
						flag = ((num5 += 1U) == 0U);
					}
					array[--num2] = (byte)num5;
					array[--num2] = (byte)(num5 >> 8);
					array[--num2] = (byte)(num5 >> 16);
					array[--num2] = (byte)(num5 >> 24);
				}
				uint num6 = (uint)this.magnitude[0];
				if (flag)
				{
					num6 -= 1U;
				}
				while (num6 > 255U)
				{
					array[--num2] = (byte)(~(byte)num6);
					num6 >>= 8;
				}
				array[--num2] = (byte)(~(byte)num6);
				if (num2 > 0)
				{
					array[num2 - 1] = byte.MaxValue;
				}
			}
			return array;
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x0003579C File Offset: 0x0003399C
		public override string ToString()
		{
			return this.ToString(10);
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x000357A8 File Offset: 0x000339A8
		public string ToString(int radix)
		{
			switch (radix)
			{
			case 8:
			case 10:
				break;
			default:
				if (radix != 2 && radix != 16)
				{
					throw new FormatException("Only bases 2, 8, 10, 16 are allowed");
				}
				break;
			}
			if (this.magnitude == null)
			{
				return "null";
			}
			if (this.sign == 0)
			{
				return "0";
			}
			int i;
			for (i = 0; i < this.magnitude.Length; i++)
			{
				if (this.magnitude[i] != 0)
				{
					break;
				}
			}
			if (i == this.magnitude.Length)
			{
				return "0";
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (this.sign == -1)
			{
				stringBuilder.Append('-');
			}
			switch (radix)
			{
			case 8:
			{
				int num = 1073741823;
				BigInteger bigInteger = this.Abs();
				int j = bigInteger.BitLength;
				IList list = Platform.CreateArrayList();
				while (j > 30)
				{
					list.Add(Convert.ToString(bigInteger.IntValue & num, 8));
					bigInteger = bigInteger.ShiftRight(30);
					j -= 30;
				}
				stringBuilder.Append(Convert.ToString(bigInteger.IntValue, 8));
				for (int k = list.Count - 1; k >= 0; k--)
				{
					BigInteger.AppendZeroExtendedString(stringBuilder, (string)list[k], 10);
				}
				break;
			}
			default:
				if (radix != 2)
				{
					if (radix == 16)
					{
						int num2 = i;
						stringBuilder.Append(Convert.ToString(this.magnitude[num2], 16));
						while (++num2 < this.magnitude.Length)
						{
							BigInteger.AppendZeroExtendedString(stringBuilder, Convert.ToString(this.magnitude[num2], 16), 8);
						}
					}
				}
				else
				{
					int num3 = i;
					stringBuilder.Append(Convert.ToString(this.magnitude[num3], 2));
					while (++num3 < this.magnitude.Length)
					{
						BigInteger.AppendZeroExtendedString(stringBuilder, Convert.ToString(this.magnitude[num3], 2), 32);
					}
				}
				break;
			case 10:
			{
				BigInteger bigInteger2 = this.Abs();
				if (bigInteger2.BitLength < 64)
				{
					stringBuilder.Append(Convert.ToString(bigInteger2.LongValue, radix));
				}
				else
				{
					long num4 = long.MaxValue / (long)radix;
					long num5 = (long)radix;
					int num6 = 1;
					while (num5 <= num4)
					{
						num5 *= (long)radix;
						num6++;
					}
					BigInteger bigInteger3 = BigInteger.ValueOf(num5);
					IList list2 = Platform.CreateArrayList();
					while (bigInteger2.CompareTo(bigInteger3) >= 0)
					{
						BigInteger[] array = bigInteger2.DivideAndRemainder(bigInteger3);
						list2.Add(Convert.ToString(array[1].LongValue, radix));
						bigInteger2 = array[0];
					}
					stringBuilder.Append(Convert.ToString(bigInteger2.LongValue, radix));
					for (int l = list2.Count - 1; l >= 0; l--)
					{
						BigInteger.AppendZeroExtendedString(stringBuilder, (string)list2[l], num6);
					}
				}
				break;
			}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x00035AD0 File Offset: 0x00033CD0
		private static void AppendZeroExtendedString(StringBuilder sb, string s, int minLength)
		{
			for (int i = s.Length; i < minLength; i++)
			{
				sb.Append('0');
			}
			sb.Append(s);
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x00035B08 File Offset: 0x00033D08
		private static BigInteger CreateUValueOf(ulong value)
		{
			int num = (int)(value >> 32);
			int num2 = (int)value;
			if (num != 0)
			{
				return new BigInteger(1, new int[]
				{
					num,
					num2
				}, false);
			}
			if (num2 != 0)
			{
				BigInteger bigInteger = new BigInteger(1, new int[]
				{
					num2
				}, false);
				if ((num2 & -num2) == num2)
				{
					bigInteger.nBits = 1;
				}
				return bigInteger;
			}
			return BigInteger.Zero;
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x00035B6C File Offset: 0x00033D6C
		private static BigInteger CreateValueOf(long value)
		{
			if (value >= 0L)
			{
				return BigInteger.CreateUValueOf((ulong)value);
			}
			if (value == -9223372036854775808L)
			{
				return BigInteger.CreateValueOf(~value).Not();
			}
			return BigInteger.CreateValueOf(-value).Negate();
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x00035BA8 File Offset: 0x00033DA8
		public static BigInteger ValueOf(long value)
		{
			if (value >= 0L && value < (long)BigInteger.SMALL_CONSTANTS.Length)
			{
				return BigInteger.SMALL_CONSTANTS[(int)(checked((IntPtr)value))];
			}
			return BigInteger.CreateValueOf(value);
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x00035BD0 File Offset: 0x00033DD0
		public int GetLowestSetBit()
		{
			if (this.sign == 0)
			{
				return -1;
			}
			return this.GetLowestSetBitMaskFirst(-1);
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x00035BE8 File Offset: 0x00033DE8
		private int GetLowestSetBitMaskFirst(int firstWordMask)
		{
			int num = this.magnitude.Length;
			int num2 = 0;
			uint num3 = (uint)(this.magnitude[--num] & firstWordMask);
			while (num3 == 0U)
			{
				num3 = (uint)this.magnitude[--num];
				num2 += 32;
			}
			while ((num3 & 255U) == 0U)
			{
				num3 >>= 8;
				num2 += 8;
			}
			while ((num3 & 1U) == 0U)
			{
				num3 >>= 1;
				num2++;
			}
			return num2;
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x00035C5C File Offset: 0x00033E5C
		public bool TestBit(int n)
		{
			if (n < 0)
			{
				throw new ArithmeticException("Bit position must not be negative");
			}
			if (this.sign < 0)
			{
				return !this.Not().TestBit(n);
			}
			int num = n / 32;
			if (num >= this.magnitude.Length)
			{
				return false;
			}
			int num2 = this.magnitude[this.magnitude.Length - 1 - num];
			return (num2 >> n % 32 & 1) > 0;
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x00035CD0 File Offset: 0x00033ED0
		public BigInteger Or(BigInteger value)
		{
			if (this.sign == 0)
			{
				return value;
			}
			if (value.sign == 0)
			{
				return this;
			}
			int[] array = (this.sign <= 0) ? this.Add(BigInteger.One).magnitude : this.magnitude;
			int[] array2 = (value.sign <= 0) ? value.Add(BigInteger.One).magnitude : value.magnitude;
			bool flag = this.sign < 0 || value.sign < 0;
			int num = Math.Max(array.Length, array2.Length);
			int[] array3 = new int[num];
			int num2 = array3.Length - array.Length;
			int num3 = array3.Length - array2.Length;
			for (int i = 0; i < array3.Length; i++)
			{
				int num4 = (i < num2) ? 0 : array[i - num2];
				int num5 = (i < num3) ? 0 : array2[i - num3];
				if (this.sign < 0)
				{
					num4 = ~num4;
				}
				if (value.sign < 0)
				{
					num5 = ~num5;
				}
				array3[i] = (num4 | num5);
				if (flag)
				{
					array3[i] = ~array3[i];
				}
			}
			BigInteger bigInteger = new BigInteger(1, array3, true);
			if (flag)
			{
				bigInteger = bigInteger.Not();
			}
			return bigInteger;
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x00035E2C File Offset: 0x0003402C
		public BigInteger Xor(BigInteger value)
		{
			if (this.sign == 0)
			{
				return value;
			}
			if (value.sign == 0)
			{
				return this;
			}
			int[] array = (this.sign <= 0) ? this.Add(BigInteger.One).magnitude : this.magnitude;
			int[] array2 = (value.sign <= 0) ? value.Add(BigInteger.One).magnitude : value.magnitude;
			bool flag = (this.sign < 0 && value.sign >= 0) || (this.sign >= 0 && value.sign < 0);
			int num = Math.Max(array.Length, array2.Length);
			int[] array3 = new int[num];
			int num2 = array3.Length - array.Length;
			int num3 = array3.Length - array2.Length;
			for (int i = 0; i < array3.Length; i++)
			{
				int num4 = (i < num2) ? 0 : array[i - num2];
				int num5 = (i < num3) ? 0 : array2[i - num3];
				if (this.sign < 0)
				{
					num4 = ~num4;
				}
				if (value.sign < 0)
				{
					num5 = ~num5;
				}
				array3[i] = (num4 ^ num5);
				if (flag)
				{
					array3[i] = ~array3[i];
				}
			}
			BigInteger bigInteger = new BigInteger(1, array3, true);
			if (flag)
			{
				bigInteger = bigInteger.Not();
			}
			return bigInteger;
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x00035FA4 File Offset: 0x000341A4
		public BigInteger SetBit(int n)
		{
			if (n < 0)
			{
				throw new ArithmeticException("Bit address less than zero");
			}
			if (this.TestBit(n))
			{
				return this;
			}
			if (this.sign > 0 && n < this.BitLength - 1)
			{
				return this.FlipExistingBit(n);
			}
			return this.Or(BigInteger.One.ShiftLeft(n));
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x00036004 File Offset: 0x00034204
		private BigInteger FlipExistingBit(int n)
		{
			int[] array = (int[])this.magnitude.Clone();
			array[array.Length - 1 - (n >> 5)] ^= 1 << n;
			return new BigInteger(this.sign, array, false);
		}

		// Token: 0x04000876 RID: 2166
		private const long IMASK = 4294967295L;

		// Token: 0x04000877 RID: 2167
		private const ulong UIMASK = 4294967295UL;

		// Token: 0x04000878 RID: 2168
		private const int chunk2 = 1;

		// Token: 0x04000879 RID: 2169
		private const int chunk8 = 1;

		// Token: 0x0400087A RID: 2170
		private const int chunk10 = 19;

		// Token: 0x0400087B RID: 2171
		private const int chunk16 = 16;

		// Token: 0x0400087C RID: 2172
		private const int BitsPerByte = 8;

		// Token: 0x0400087D RID: 2173
		private const int BitsPerInt = 32;

		// Token: 0x0400087E RID: 2174
		private const int BytesPerInt = 4;

		// Token: 0x0400087F RID: 2175
		internal static readonly int[][] primeLists = new int[][]
		{
			new int[]
			{
				3,
				5,
				7,
				11,
				13,
				17,
				19,
				23
			},
			new int[]
			{
				29,
				31,
				37,
				41,
				43
			},
			new int[]
			{
				47,
				53,
				59,
				61,
				67
			},
			new int[]
			{
				71,
				73,
				79,
				83
			},
			new int[]
			{
				89,
				97,
				101,
				103
			},
			new int[]
			{
				107,
				109,
				113,
				127
			},
			new int[]
			{
				131,
				137,
				139,
				149
			},
			new int[]
			{
				151,
				157,
				163,
				167
			},
			new int[]
			{
				173,
				179,
				181,
				191
			},
			new int[]
			{
				193,
				197,
				199,
				211
			},
			new int[]
			{
				223,
				227,
				229
			},
			new int[]
			{
				233,
				239,
				241
			},
			new int[]
			{
				251,
				257,
				263
			},
			new int[]
			{
				269,
				271,
				277
			},
			new int[]
			{
				281,
				283,
				293
			},
			new int[]
			{
				307,
				311,
				313
			},
			new int[]
			{
				317,
				331,
				337
			},
			new int[]
			{
				347,
				349,
				353
			},
			new int[]
			{
				359,
				367,
				373
			},
			new int[]
			{
				379,
				383,
				389
			},
			new int[]
			{
				397,
				401,
				409
			},
			new int[]
			{
				419,
				421,
				431
			},
			new int[]
			{
				433,
				439,
				443
			},
			new int[]
			{
				449,
				457,
				461
			},
			new int[]
			{
				463,
				467,
				479
			},
			new int[]
			{
				487,
				491,
				499
			},
			new int[]
			{
				503,
				509,
				521
			},
			new int[]
			{
				523,
				541,
				547
			},
			new int[]
			{
				557,
				563,
				569
			},
			new int[]
			{
				571,
				577,
				587
			},
			new int[]
			{
				593,
				599,
				601
			},
			new int[]
			{
				607,
				613,
				617
			},
			new int[]
			{
				619,
				631,
				641
			},
			new int[]
			{
				643,
				647,
				653
			},
			new int[]
			{
				659,
				661,
				673
			},
			new int[]
			{
				677,
				683,
				691
			},
			new int[]
			{
				701,
				709,
				719
			},
			new int[]
			{
				727,
				733,
				739
			},
			new int[]
			{
				743,
				751,
				757
			},
			new int[]
			{
				761,
				769,
				773
			},
			new int[]
			{
				787,
				797,
				809
			},
			new int[]
			{
				811,
				821,
				823
			},
			new int[]
			{
				827,
				829,
				839
			},
			new int[]
			{
				853,
				857,
				859
			},
			new int[]
			{
				863,
				877,
				881
			},
			new int[]
			{
				883,
				887,
				907
			},
			new int[]
			{
				911,
				919,
				929
			},
			new int[]
			{
				937,
				941,
				947
			},
			new int[]
			{
				953,
				967,
				971
			},
			new int[]
			{
				977,
				983,
				991
			},
			new int[]
			{
				997,
				1009,
				1013
			},
			new int[]
			{
				1019,
				1021,
				1031
			},
			new int[]
			{
				1033,
				1039,
				1049
			},
			new int[]
			{
				1051,
				1061,
				1063
			},
			new int[]
			{
				1069,
				1087,
				1091
			},
			new int[]
			{
				1093,
				1097,
				1103
			},
			new int[]
			{
				1109,
				1117,
				1123
			},
			new int[]
			{
				1129,
				1151,
				1153
			},
			new int[]
			{
				1163,
				1171,
				1181
			},
			new int[]
			{
				1187,
				1193,
				1201
			},
			new int[]
			{
				1213,
				1217,
				1223
			},
			new int[]
			{
				1229,
				1231,
				1237
			},
			new int[]
			{
				1249,
				1259,
				1277
			},
			new int[]
			{
				1279,
				1283,
				1289
			}
		};

		// Token: 0x04000880 RID: 2176
		internal static readonly int[] primeProducts;

		// Token: 0x04000881 RID: 2177
		private static readonly int[] ZeroMagnitude = new int[0];

		// Token: 0x04000882 RID: 2178
		private static readonly byte[] ZeroEncoding = new byte[0];

		// Token: 0x04000883 RID: 2179
		private static readonly BigInteger[] SMALL_CONSTANTS = new BigInteger[17];

		// Token: 0x04000884 RID: 2180
		public static readonly BigInteger Zero;

		// Token: 0x04000885 RID: 2181
		public static readonly BigInteger One;

		// Token: 0x04000886 RID: 2182
		public static readonly BigInteger Two;

		// Token: 0x04000887 RID: 2183
		public static readonly BigInteger Three;

		// Token: 0x04000888 RID: 2184
		public static readonly BigInteger Ten;

		// Token: 0x04000889 RID: 2185
		private static readonly byte[] BitLengthTable = new byte[]
		{
			0,
			1,
			2,
			2,
			3,
			3,
			3,
			3,
			4,
			4,
			4,
			4,
			4,
			4,
			4,
			4,
			5,
			5,
			5,
			5,
			5,
			5,
			5,
			5,
			5,
			5,
			5,
			5,
			5,
			5,
			5,
			5,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			6,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			7,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8,
			8
		};

		// Token: 0x0400088A RID: 2186
		private static readonly BigInteger radix2;

		// Token: 0x0400088B RID: 2187
		private static readonly BigInteger radix2E;

		// Token: 0x0400088C RID: 2188
		private static readonly BigInteger radix8;

		// Token: 0x0400088D RID: 2189
		private static readonly BigInteger radix8E;

		// Token: 0x0400088E RID: 2190
		private static readonly BigInteger radix10;

		// Token: 0x0400088F RID: 2191
		private static readonly BigInteger radix10E;

		// Token: 0x04000890 RID: 2192
		private static readonly BigInteger radix16;

		// Token: 0x04000891 RID: 2193
		private static readonly BigInteger radix16E;

		// Token: 0x04000892 RID: 2194
		private static readonly Random RandomSource = new Random();

		// Token: 0x04000893 RID: 2195
		private static readonly int[] ExpWindowThresholds = new int[]
		{
			7,
			25,
			81,
			241,
			673,
			1793,
			4609,
			int.MaxValue
		};

		// Token: 0x04000894 RID: 2196
		private int[] magnitude;

		// Token: 0x04000895 RID: 2197
		private int sign;

		// Token: 0x04000896 RID: 2198
		private int nBits = -1;

		// Token: 0x04000897 RID: 2199
		private int nBitLength = -1;

		// Token: 0x04000898 RID: 2200
		private int mQuote = 0;
	}
}
