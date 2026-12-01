using System;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	// Token: 0x020001F5 RID: 501
	public class FixedPointUtilities
	{
		// Token: 0x06000D45 RID: 3397 RVA: 0x0004AA9C File Offset: 0x00048C9C
		public static int GetCombSize(ECCurve c)
		{
			BigInteger order = c.Order;
			return (order != null) ? order.BitLength : (c.FieldSize + 1);
		}

		// Token: 0x06000D46 RID: 3398 RVA: 0x0004AACC File Offset: 0x00048CCC
		public static FixedPointPreCompInfo GetFixedPointPreCompInfo(PreCompInfo preCompInfo)
		{
			if (preCompInfo != null && preCompInfo is FixedPointPreCompInfo)
			{
				return (FixedPointPreCompInfo)preCompInfo;
			}
			return new FixedPointPreCompInfo();
		}

		// Token: 0x06000D47 RID: 3399 RVA: 0x0004AAEC File Offset: 0x00048CEC
		public static FixedPointPreCompInfo Precompute(ECPoint p, int minWidth)
		{
			ECCurve curve = p.Curve;
			int num = 1 << minWidth;
			FixedPointPreCompInfo fixedPointPreCompInfo = FixedPointUtilities.GetFixedPointPreCompInfo(curve.GetPreCompInfo(p, FixedPointUtilities.PRECOMP_NAME));
			ECPoint[] array = fixedPointPreCompInfo.PreComp;
			if (array == null || array.Length < num)
			{
				int combSize = FixedPointUtilities.GetCombSize(curve);
				int e = (combSize + minWidth - 1) / minWidth;
				ECPoint[] array2 = new ECPoint[minWidth];
				array2[0] = p;
				for (int i = 1; i < minWidth; i++)
				{
					array2[i] = array2[i - 1].TimesPow2(e);
				}
				curve.NormalizeAll(array2);
				array = new ECPoint[num];
				array[0] = curve.Infinity;
				for (int j = minWidth - 1; j >= 0; j--)
				{
					ECPoint b = array2[j];
					int num2 = 1 << j;
					for (int k = num2; k < num; k += num2 << 1)
					{
						array[k] = array[k - num2].Add(b);
					}
				}
				curve.NormalizeAll(array);
				fixedPointPreCompInfo.PreComp = array;
				fixedPointPreCompInfo.Width = minWidth;
				curve.SetPreCompInfo(p, FixedPointUtilities.PRECOMP_NAME, fixedPointPreCompInfo);
			}
			return fixedPointPreCompInfo;
		}

		// Token: 0x04000949 RID: 2377
		public static readonly string PRECOMP_NAME = "bc_fixed_point";
	}
}
