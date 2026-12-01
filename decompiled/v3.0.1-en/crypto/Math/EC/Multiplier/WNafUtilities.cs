using System;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	// Token: 0x020001FA RID: 506
	public abstract class WNafUtilities
	{
		// Token: 0x06000D55 RID: 3413 RVA: 0x0004AEFC File Offset: 0x000490FC
		public static int[] GenerateCompactNaf(BigInteger k)
		{
			if (k.BitLength >> 16 != 0)
			{
				throw new ArgumentException("must have bitlength < 2^16", "k");
			}
			if (k.SignValue == 0)
			{
				return WNafUtilities.EMPTY_INTS;
			}
			BigInteger bigInteger = k.ShiftLeft(1).Add(k);
			int bitLength = bigInteger.BitLength;
			int[] array = new int[bitLength >> 1];
			BigInteger bigInteger2 = bigInteger.Xor(k);
			int num = bitLength - 1;
			int num2 = 0;
			int num3 = 0;
			for (int i = 1; i < num; i++)
			{
				if (!bigInteger2.TestBit(i))
				{
					num3++;
				}
				else
				{
					int num4 = (!k.TestBit(i)) ? 1 : -1;
					array[num2++] = (num4 << 16 | num3);
					num3 = 1;
					i++;
				}
			}
			array[num2++] = (65536 | num3);
			if (array.Length > num2)
			{
				array = WNafUtilities.Trim(array, num2);
			}
			return array;
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x0004AFF0 File Offset: 0x000491F0
		public static int[] GenerateCompactWindowNaf(int width, BigInteger k)
		{
			if (width == 2)
			{
				return WNafUtilities.GenerateCompactNaf(k);
			}
			if (width < 2 || width > 16)
			{
				throw new ArgumentException("must be in the range [2, 16]", "width");
			}
			if (k.BitLength >> 16 != 0)
			{
				throw new ArgumentException("must have bitlength < 2^16", "k");
			}
			if (k.SignValue == 0)
			{
				return WNafUtilities.EMPTY_INTS;
			}
			int[] array = new int[k.BitLength / width + 1];
			int num = 1 << width;
			int num2 = num - 1;
			int num3 = num >> 1;
			bool flag = false;
			int num4 = 0;
			int i = 0;
			while (i <= k.BitLength)
			{
				if (k.TestBit(i) == flag)
				{
					i++;
				}
				else
				{
					k = k.ShiftRight(i);
					int num5 = k.IntValue & num2;
					if (flag)
					{
						num5++;
					}
					flag = ((num5 & num3) != 0);
					if (flag)
					{
						num5 -= num;
					}
					int num6 = (num4 <= 0) ? i : (i - 1);
					array[num4++] = (num5 << 16 | num6);
					i = width;
				}
			}
			if (array.Length > num4)
			{
				array = WNafUtilities.Trim(array, num4);
			}
			return array;
		}

		// Token: 0x06000D57 RID: 3415 RVA: 0x0004B124 File Offset: 0x00049324
		public static byte[] GenerateNaf(BigInteger k)
		{
			if (k.SignValue == 0)
			{
				return WNafUtilities.EMPTY_BYTES;
			}
			BigInteger bigInteger = k.ShiftLeft(1).Add(k);
			int num = bigInteger.BitLength - 1;
			byte[] array = new byte[num];
			BigInteger bigInteger2 = bigInteger.Xor(k);
			for (int i = 1; i < num; i++)
			{
				if (bigInteger2.TestBit(i))
				{
					array[i - 1] = (byte)((!k.TestBit(i)) ? 1 : -1);
					i++;
				}
			}
			array[num - 1] = 1;
			return array;
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x0004B1B4 File Offset: 0x000493B4
		public static byte[] GenerateWindowNaf(int width, BigInteger k)
		{
			if (width == 2)
			{
				return WNafUtilities.GenerateNaf(k);
			}
			if (width < 2 || width > 8)
			{
				throw new ArgumentException("must be in the range [2, 8]", "width");
			}
			if (k.SignValue == 0)
			{
				return WNafUtilities.EMPTY_BYTES;
			}
			byte[] array = new byte[k.BitLength + 1];
			int num = 1 << width;
			int num2 = num - 1;
			int num3 = num >> 1;
			bool flag = false;
			int num4 = 0;
			int i = 0;
			while (i <= k.BitLength)
			{
				if (k.TestBit(i) == flag)
				{
					i++;
				}
				else
				{
					k = k.ShiftRight(i);
					int num5 = k.IntValue & num2;
					if (flag)
					{
						num5++;
					}
					flag = ((num5 & num3) != 0);
					if (flag)
					{
						num5 -= num;
					}
					num4 += ((num4 <= 0) ? i : (i - 1));
					array[num4++] = (byte)num5;
					i = width;
				}
			}
			if (array.Length > num4)
			{
				array = WNafUtilities.Trim(array, num4);
			}
			return array;
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x0004B2C8 File Offset: 0x000494C8
		public static int GetNafWeight(BigInteger k)
		{
			if (k.SignValue == 0)
			{
				return 0;
			}
			BigInteger bigInteger = k.ShiftLeft(1).Add(k);
			BigInteger bigInteger2 = bigInteger.Xor(k);
			return bigInteger2.BitCount;
		}

		// Token: 0x06000D5A RID: 3418 RVA: 0x0004B300 File Offset: 0x00049500
		public static WNafPreCompInfo GetWNafPreCompInfo(ECPoint p)
		{
			return WNafUtilities.GetWNafPreCompInfo(p.Curve.GetPreCompInfo(p, WNafUtilities.PRECOMP_NAME));
		}

		// Token: 0x06000D5B RID: 3419 RVA: 0x0004B318 File Offset: 0x00049518
		public static WNafPreCompInfo GetWNafPreCompInfo(PreCompInfo preCompInfo)
		{
			if (preCompInfo != null && preCompInfo is WNafPreCompInfo)
			{
				return (WNafPreCompInfo)preCompInfo;
			}
			return new WNafPreCompInfo();
		}

		// Token: 0x06000D5C RID: 3420 RVA: 0x0004B338 File Offset: 0x00049538
		public static int GetWindowSize(int bits)
		{
			return WNafUtilities.GetWindowSize(bits, WNafUtilities.DEFAULT_WINDOW_SIZE_CUTOFFS);
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x0004B348 File Offset: 0x00049548
		public static int GetWindowSize(int bits, int[] windowSizeCutoffs)
		{
			int i;
			for (i = 0; i < windowSizeCutoffs.Length; i++)
			{
				if (bits < windowSizeCutoffs[i])
				{
					break;
				}
			}
			return i + 2;
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x0004B37C File Offset: 0x0004957C
		public static ECPoint MapPointWithPrecomp(ECPoint p, int width, bool includeNegated, ECPointMap pointMap)
		{
			ECCurve curve = p.Curve;
			WNafPreCompInfo wnafPreCompInfo = WNafUtilities.Precompute(p, width, includeNegated);
			ECPoint ecpoint = pointMap.Map(p);
			WNafPreCompInfo wnafPreCompInfo2 = WNafUtilities.GetWNafPreCompInfo(curve.GetPreCompInfo(ecpoint, WNafUtilities.PRECOMP_NAME));
			ECPoint twice = wnafPreCompInfo.Twice;
			if (twice != null)
			{
				ECPoint twice2 = pointMap.Map(twice);
				wnafPreCompInfo2.Twice = twice2;
			}
			ECPoint[] preComp = wnafPreCompInfo.PreComp;
			ECPoint[] array = new ECPoint[preComp.Length];
			for (int i = 0; i < preComp.Length; i++)
			{
				array[i] = pointMap.Map(preComp[i]);
			}
			wnafPreCompInfo2.PreComp = array;
			if (includeNegated)
			{
				ECPoint[] array2 = new ECPoint[array.Length];
				for (int j = 0; j < array2.Length; j++)
				{
					array2[j] = array[j].Negate();
				}
				wnafPreCompInfo2.PreCompNeg = array2;
			}
			curve.SetPreCompInfo(ecpoint, WNafUtilities.PRECOMP_NAME, wnafPreCompInfo2);
			return ecpoint;
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x0004B468 File Offset: 0x00049668
		public static WNafPreCompInfo Precompute(ECPoint p, int width, bool includeNegated)
		{
			ECCurve curve = p.Curve;
			WNafPreCompInfo wnafPreCompInfo = WNafUtilities.GetWNafPreCompInfo(curve.GetPreCompInfo(p, WNafUtilities.PRECOMP_NAME));
			int num = 0;
			int num2 = 1 << Math.Max(0, width - 2);
			ECPoint[] array = wnafPreCompInfo.PreComp;
			if (array == null)
			{
				array = WNafUtilities.EMPTY_POINTS;
			}
			else
			{
				num = array.Length;
			}
			if (num < num2)
			{
				array = WNafUtilities.ResizeTable(array, num2);
				if (num2 == 1)
				{
					array[0] = p.Normalize();
				}
				else
				{
					int i = num;
					if (i == 0)
					{
						array[0] = p;
						i = 1;
					}
					ECFieldElement ecfieldElement = null;
					if (num2 == 2)
					{
						array[1] = p.ThreeTimes();
					}
					else
					{
						ECPoint ecpoint = wnafPreCompInfo.Twice;
						ECPoint ecpoint2 = array[i - 1];
						if (ecpoint == null)
						{
							ecpoint = array[0].Twice();
							wnafPreCompInfo.Twice = ecpoint;
							if (ECAlgorithms.IsFpCurve(curve) && curve.FieldSize >= 64)
							{
								switch (curve.CoordinateSystem)
								{
								case 2:
								case 3:
								case 4:
								{
									ecfieldElement = ecpoint.GetZCoord(0);
									ecpoint = curve.CreatePoint(ecpoint.XCoord.ToBigInteger(), ecpoint.YCoord.ToBigInteger());
									ECFieldElement ecfieldElement2 = ecfieldElement.Square();
									ECFieldElement scale = ecfieldElement2.Multiply(ecfieldElement);
									ecpoint2 = ecpoint2.ScaleX(ecfieldElement2).ScaleY(scale);
									if (num == 0)
									{
										array[0] = ecpoint2;
									}
									break;
								}
								}
							}
						}
						while (i < num2)
						{
							ecpoint2 = (array[i++] = ecpoint2.Add(ecpoint));
						}
					}
					curve.NormalizeAll(array, num, num2 - num, ecfieldElement);
				}
			}
			wnafPreCompInfo.PreComp = array;
			if (includeNegated)
			{
				ECPoint[] array2 = wnafPreCompInfo.PreCompNeg;
				int j;
				if (array2 == null)
				{
					j = 0;
					array2 = new ECPoint[num2];
				}
				else
				{
					j = array2.Length;
					if (j < num2)
					{
						array2 = WNafUtilities.ResizeTable(array2, num2);
					}
				}
				while (j < num2)
				{
					array2[j] = array[j].Negate();
					j++;
				}
				wnafPreCompInfo.PreCompNeg = array2;
			}
			curve.SetPreCompInfo(p, WNafUtilities.PRECOMP_NAME, wnafPreCompInfo);
			return wnafPreCompInfo;
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x0004B688 File Offset: 0x00049888
		private static byte[] Trim(byte[] a, int length)
		{
			byte[] array = new byte[length];
			Array.Copy(a, 0, array, 0, array.Length);
			return array;
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x0004B6AC File Offset: 0x000498AC
		private static int[] Trim(int[] a, int length)
		{
			int[] array = new int[length];
			Array.Copy(a, 0, array, 0, array.Length);
			return array;
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x0004B6D0 File Offset: 0x000498D0
		private static ECPoint[] ResizeTable(ECPoint[] a, int length)
		{
			ECPoint[] array = new ECPoint[length];
			Array.Copy(a, 0, array, 0, a.Length);
			return array;
		}

		// Token: 0x0400094F RID: 2383
		public static readonly string PRECOMP_NAME = "bc_wnaf";

		// Token: 0x04000950 RID: 2384
		private static readonly int[] DEFAULT_WINDOW_SIZE_CUTOFFS = new int[]
		{
			13,
			41,
			121,
			337,
			897,
			2305
		};

		// Token: 0x04000951 RID: 2385
		private static readonly byte[] EMPTY_BYTES = new byte[0];

		// Token: 0x04000952 RID: 2386
		private static readonly int[] EMPTY_INTS = new int[0];

		// Token: 0x04000953 RID: 2387
		private static readonly ECPoint[] EMPTY_POINTS = new ECPoint[0];
	}
}
