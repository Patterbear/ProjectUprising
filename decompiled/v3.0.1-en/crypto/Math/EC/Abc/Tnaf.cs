using System;

namespace Org.BouncyCastle.Math.EC.Abc
{
	// Token: 0x020001AF RID: 431
	internal class Tnaf
	{
		// Token: 0x060009BC RID: 2492 RVA: 0x00036344 File Offset: 0x00034544
		// Note: this type is marked as 'beforefieldinit'.
		static Tnaf()
		{
			ZTauElement[] array = new ZTauElement[9];
			array[1] = new ZTauElement(BigInteger.One, BigInteger.Zero);
			array[3] = new ZTauElement(Tnaf.MinusThree, Tnaf.MinusOne);
			array[5] = new ZTauElement(Tnaf.MinusOne, Tnaf.MinusOne);
			array[7] = new ZTauElement(BigInteger.One, Tnaf.MinusOne);
			Tnaf.Alpha0 = array;
			Tnaf.Alpha0Tnaf = new sbyte[][]
			{
				default(sbyte[]),
				new sbyte[]
				{
					1
				},
				default(sbyte[]),
				new sbyte[]
				{
					-1,
					0,
					1
				},
				default(sbyte[]),
				new sbyte[]
				{
					1,
					0,
					1
				},
				default(sbyte[]),
				new sbyte[]
				{
					-1,
					0,
					0,
					1
				}
			};
			ZTauElement[] array2 = new ZTauElement[9];
			array2[1] = new ZTauElement(BigInteger.One, BigInteger.Zero);
			array2[3] = new ZTauElement(Tnaf.MinusThree, BigInteger.One);
			array2[5] = new ZTauElement(Tnaf.MinusOne, BigInteger.One);
			array2[7] = new ZTauElement(BigInteger.One, BigInteger.One);
			Tnaf.Alpha1 = array2;
			Tnaf.Alpha1Tnaf = new sbyte[][]
			{
				default(sbyte[]),
				new sbyte[]
				{
					1
				},
				default(sbyte[]),
				new sbyte[]
				{
					-1,
					0,
					1
				},
				default(sbyte[]),
				new sbyte[]
				{
					1,
					0,
					1
				},
				default(sbyte[]),
				new sbyte[]
				{
					-1,
					0,
					0,
					-1
				}
			};
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x000364C8 File Offset: 0x000346C8
		public static BigInteger Norm(sbyte mu, ZTauElement lambda)
		{
			BigInteger bigInteger = lambda.u.Multiply(lambda.u);
			BigInteger bigInteger2 = lambda.u.Multiply(lambda.v);
			BigInteger value = lambda.v.Multiply(lambda.v).ShiftLeft(1);
			BigInteger result;
			if ((int)mu == 1)
			{
				result = bigInteger.Add(bigInteger2).Add(value);
			}
			else
			{
				if ((int)mu != -1)
				{
					throw new ArgumentException("mu must be 1 or -1");
				}
				result = bigInteger.Subtract(bigInteger2).Add(value);
			}
			return result;
		}

		// Token: 0x060009BE RID: 2494 RVA: 0x00036554 File Offset: 0x00034754
		public static ZTauElement Round(SimpleBigDecimal lambda0, SimpleBigDecimal lambda1, sbyte mu)
		{
			int scale = lambda0.Scale;
			if (lambda1.Scale != scale)
			{
				throw new ArgumentException("lambda0 and lambda1 do not have same scale");
			}
			if ((int)mu != 1 && (int)mu != -1)
			{
				throw new ArgumentException("mu must be 1 or -1");
			}
			BigInteger bigInteger = lambda0.Round();
			BigInteger bigInteger2 = lambda1.Round();
			SimpleBigDecimal simpleBigDecimal = lambda0.Subtract(bigInteger);
			SimpleBigDecimal simpleBigDecimal2 = lambda1.Subtract(bigInteger2);
			SimpleBigDecimal simpleBigDecimal3 = simpleBigDecimal.Add(simpleBigDecimal);
			if ((int)mu == 1)
			{
				simpleBigDecimal3 = simpleBigDecimal3.Add(simpleBigDecimal2);
			}
			else
			{
				simpleBigDecimal3 = simpleBigDecimal3.Subtract(simpleBigDecimal2);
			}
			SimpleBigDecimal simpleBigDecimal4 = simpleBigDecimal2.Add(simpleBigDecimal2).Add(simpleBigDecimal2);
			SimpleBigDecimal b = simpleBigDecimal4.Add(simpleBigDecimal2);
			SimpleBigDecimal simpleBigDecimal5;
			SimpleBigDecimal simpleBigDecimal6;
			if ((int)mu == 1)
			{
				simpleBigDecimal5 = simpleBigDecimal.Subtract(simpleBigDecimal4);
				simpleBigDecimal6 = simpleBigDecimal.Add(b);
			}
			else
			{
				simpleBigDecimal5 = simpleBigDecimal.Add(simpleBigDecimal4);
				simpleBigDecimal6 = simpleBigDecimal.Subtract(b);
			}
			sbyte b2 = 0;
			sbyte b3 = 0;
			if (simpleBigDecimal3.CompareTo(BigInteger.One) >= 0)
			{
				if (simpleBigDecimal5.CompareTo(Tnaf.MinusOne) < 0)
				{
					b3 = mu;
				}
				else
				{
					b2 = 1;
				}
			}
			else if (simpleBigDecimal6.CompareTo(BigInteger.Two) >= 0)
			{
				b3 = mu;
			}
			if (simpleBigDecimal3.CompareTo(Tnaf.MinusOne) < 0)
			{
				if (simpleBigDecimal5.CompareTo(BigInteger.One) >= 0)
				{
					b3 = (sbyte)(-(sbyte)((int)mu));
				}
				else
				{
					b2 = -1;
				}
			}
			else if (simpleBigDecimal6.CompareTo(Tnaf.MinusTwo) < 0)
			{
				b3 = (sbyte)(-(sbyte)((int)mu));
			}
			BigInteger u = bigInteger.Add(BigInteger.ValueOf((long)b2));
			BigInteger v = bigInteger2.Add(BigInteger.ValueOf((long)b3));
			return new ZTauElement(u, v);
		}

		// Token: 0x060009BF RID: 2495 RVA: 0x00036700 File Offset: 0x00034900
		public static SimpleBigDecimal ApproximateDivisionByN(BigInteger k, BigInteger s, BigInteger vm, sbyte a, int m, int c)
		{
			int num = (m + 5) / 2 + c;
			BigInteger val = k.ShiftRight(m - num - 2 + (int)a);
			BigInteger bigInteger = s.Multiply(val);
			BigInteger val2 = bigInteger.ShiftRight(m);
			BigInteger value = vm.Multiply(val2);
			BigInteger bigInteger2 = bigInteger.Add(value);
			BigInteger bigInteger3 = bigInteger2.ShiftRight(num - c);
			if (bigInteger2.TestBit(num - c - 1))
			{
				bigInteger3 = bigInteger3.Add(BigInteger.One);
			}
			return new SimpleBigDecimal(bigInteger3, c);
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x00036784 File Offset: 0x00034984
		public static F2mPoint Tau(F2mPoint p)
		{
			return p.Tau();
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x0003678C File Offset: 0x0003498C
		public static sbyte GetMu(F2mCurve curve)
		{
			BigInteger bigInteger = curve.A.ToBigInteger();
			sbyte result;
			if (bigInteger.SignValue == 0)
			{
				result = -1;
			}
			else
			{
				if (!bigInteger.Equals(BigInteger.One))
				{
					throw new ArgumentException("No Koblitz curve (ABC), TNAF multiplication not possible");
				}
				result = 1;
			}
			return result;
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x000367DC File Offset: 0x000349DC
		public static BigInteger[] GetLucas(sbyte mu, int k, bool doV)
		{
			if ((int)mu != 1 && (int)mu != -1)
			{
				throw new ArgumentException("mu must be 1 or -1");
			}
			BigInteger bigInteger;
			BigInteger bigInteger2;
			if (doV)
			{
				bigInteger = BigInteger.Two;
				bigInteger2 = BigInteger.ValueOf((long)mu);
			}
			else
			{
				bigInteger = BigInteger.Zero;
				bigInteger2 = BigInteger.One;
			}
			for (int i = 1; i < k; i++)
			{
				BigInteger bigInteger3;
				if ((int)mu == 1)
				{
					bigInteger3 = bigInteger2;
				}
				else
				{
					bigInteger3 = bigInteger2.Negate();
				}
				BigInteger bigInteger4 = bigInteger3.Subtract(bigInteger.ShiftLeft(1));
				bigInteger = bigInteger2;
				bigInteger2 = bigInteger4;
			}
			return new BigInteger[]
			{
				bigInteger,
				bigInteger2
			};
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x0003687C File Offset: 0x00034A7C
		public static BigInteger GetTw(sbyte mu, int w)
		{
			if (w != 4)
			{
				BigInteger[] lucas = Tnaf.GetLucas(mu, w, false);
				BigInteger m = BigInteger.Zero.SetBit(w);
				BigInteger val = lucas[1].ModInverse(m);
				return BigInteger.Two.Multiply(lucas[0]).Multiply(val).Mod(m);
			}
			if ((int)mu == 1)
			{
				return BigInteger.ValueOf(6L);
			}
			return BigInteger.ValueOf(10L);
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x000368E4 File Offset: 0x00034AE4
		public static BigInteger[] GetSi(F2mCurve curve)
		{
			if (!curve.IsKoblitz)
			{
				throw new ArgumentException("si is defined for Koblitz curves only");
			}
			int m = curve.M;
			int intValue = curve.A.ToBigInteger().IntValue;
			sbyte mu = curve.GetMu();
			int intValue2 = curve.Cofactor.IntValue;
			int k = m + 3 - intValue;
			BigInteger[] lucas = Tnaf.GetLucas(mu, k, false);
			BigInteger bigInteger;
			BigInteger bigInteger2;
			if ((int)mu == 1)
			{
				bigInteger = BigInteger.One.Subtract(lucas[1]);
				bigInteger2 = BigInteger.One.Subtract(lucas[0]);
			}
			else
			{
				if ((int)mu != -1)
				{
					throw new ArgumentException("mu must be 1 or -1");
				}
				bigInteger = BigInteger.One.Add(lucas[1]);
				bigInteger2 = BigInteger.One.Add(lucas[0]);
			}
			BigInteger[] array = new BigInteger[2];
			if (intValue2 == 2)
			{
				array[0] = bigInteger.ShiftRight(1);
				array[1] = bigInteger2.ShiftRight(1).Negate();
			}
			else
			{
				if (intValue2 != 4)
				{
					throw new ArgumentException("h (Cofactor) must be 2 or 4");
				}
				array[0] = bigInteger.ShiftRight(2);
				array[1] = bigInteger2.ShiftRight(2).Negate();
			}
			return array;
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x00036A10 File Offset: 0x00034C10
		public static ZTauElement PartModReduction(BigInteger k, int m, sbyte a, BigInteger[] s, sbyte mu, sbyte c)
		{
			BigInteger bigInteger;
			if ((int)mu == 1)
			{
				bigInteger = s[0].Add(s[1]);
			}
			else
			{
				bigInteger = s[0].Subtract(s[1]);
			}
			BigInteger[] lucas = Tnaf.GetLucas(mu, m, true);
			BigInteger vm = lucas[1];
			SimpleBigDecimal lambda = Tnaf.ApproximateDivisionByN(k, s[0], vm, a, m, (int)c);
			SimpleBigDecimal lambda2 = Tnaf.ApproximateDivisionByN(k, s[1], vm, a, m, (int)c);
			ZTauElement ztauElement = Tnaf.Round(lambda, lambda2, mu);
			BigInteger u = k.Subtract(bigInteger.Multiply(ztauElement.u)).Subtract(BigInteger.ValueOf(2L).Multiply(s[1]).Multiply(ztauElement.v));
			BigInteger v = s[1].Multiply(ztauElement.u).Subtract(s[0].Multiply(ztauElement.v));
			return new ZTauElement(u, v);
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x00036AE4 File Offset: 0x00034CE4
		public static F2mPoint MultiplyFromTnaf(F2mPoint p, sbyte[] u)
		{
			F2mCurve f2mCurve = (F2mCurve)p.Curve;
			F2mPoint f2mPoint = (F2mPoint)f2mCurve.Infinity;
			for (int i = u.Length - 1; i >= 0; i--)
			{
				f2mPoint = Tnaf.Tau(f2mPoint);
				if ((int)u[i] == 1)
				{
					f2mPoint = f2mPoint.AddSimple(p);
				}
				else if ((int)u[i] == -1)
				{
					f2mPoint = f2mPoint.SubtractSimple(p);
				}
			}
			return f2mPoint;
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x00036B50 File Offset: 0x00034D50
		public static sbyte[] TauAdicWNaf(sbyte mu, ZTauElement lambda, sbyte width, BigInteger pow2w, BigInteger tw, ZTauElement[] alpha)
		{
			if ((int)mu != 1 && (int)mu != -1)
			{
				throw new ArgumentException("mu must be 1 or -1");
			}
			BigInteger bigInteger = Tnaf.Norm(mu, lambda);
			int bitLength = bigInteger.BitLength;
			int num = (bitLength <= 30) ? (34 + (int)width) : (bitLength + 4 + (int)width);
			sbyte[] array = new sbyte[num];
			BigInteger value = pow2w.ShiftRight(1);
			BigInteger bigInteger2 = lambda.u;
			BigInteger bigInteger3 = lambda.v;
			int num2 = 0;
			while (!bigInteger2.Equals(BigInteger.Zero) || !bigInteger3.Equals(BigInteger.Zero))
			{
				if (bigInteger2.TestBit(0))
				{
					BigInteger bigInteger4 = bigInteger2.Add(bigInteger3.Multiply(tw)).Mod(pow2w);
					sbyte b;
					if (bigInteger4.CompareTo(value) >= 0)
					{
						b = (sbyte)bigInteger4.Subtract(pow2w).IntValue;
					}
					else
					{
						b = (sbyte)bigInteger4.IntValue;
					}
					array[num2] = b;
					bool flag = true;
					if ((int)b < 0)
					{
						flag = false;
						b = (sbyte)(-(sbyte)((int)b));
					}
					if (flag)
					{
						bigInteger2 = bigInteger2.Subtract(alpha[(int)b].u);
						bigInteger3 = bigInteger3.Subtract(alpha[(int)b].v);
					}
					else
					{
						bigInteger2 = bigInteger2.Add(alpha[(int)b].u);
						bigInteger3 = bigInteger3.Add(alpha[(int)b].v);
					}
				}
				else
				{
					array[num2] = 0;
				}
				BigInteger bigInteger5 = bigInteger2;
				if ((int)mu == 1)
				{
					bigInteger2 = bigInteger3.Add(bigInteger2.ShiftRight(1));
				}
				else
				{
					bigInteger2 = bigInteger3.Subtract(bigInteger2.ShiftRight(1));
				}
				bigInteger3 = bigInteger5.ShiftRight(1).Negate();
				num2++;
			}
			return array;
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x00036D08 File Offset: 0x00034F08
		public static F2mPoint[] GetPreComp(F2mPoint p, sbyte a)
		{
			F2mPoint[] array = new F2mPoint[16];
			array[1] = p;
			sbyte[][] array2;
			if ((int)a == 0)
			{
				array2 = Tnaf.Alpha0Tnaf;
			}
			else
			{
				array2 = Tnaf.Alpha1Tnaf;
			}
			int num = array2.Length;
			for (int i = 3; i < num; i += 2)
			{
				array[i] = Tnaf.MultiplyFromTnaf(p, array2[i]);
			}
			return array;
		}

		// Token: 0x0400089B RID: 2203
		public const sbyte Width = 4;

		// Token: 0x0400089C RID: 2204
		public const sbyte Pow2Width = 16;

		// Token: 0x0400089D RID: 2205
		private static readonly BigInteger MinusOne = BigInteger.One.Negate();

		// Token: 0x0400089E RID: 2206
		private static readonly BigInteger MinusTwo = BigInteger.Two.Negate();

		// Token: 0x0400089F RID: 2207
		private static readonly BigInteger MinusThree = BigInteger.Three.Negate();

		// Token: 0x040008A0 RID: 2208
		private static readonly BigInteger Four = BigInteger.ValueOf(4L);

		// Token: 0x040008A1 RID: 2209
		public static readonly ZTauElement[] Alpha0;

		// Token: 0x040008A2 RID: 2210
		public static readonly sbyte[][] Alpha0Tnaf;

		// Token: 0x040008A3 RID: 2211
		public static readonly ZTauElement[] Alpha1;

		// Token: 0x040008A4 RID: 2212
		public static readonly sbyte[][] Alpha1Tnaf;
	}
}
