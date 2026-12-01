using System;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	// Token: 0x020001F3 RID: 499
	public class FixedPointCombMultiplier : AbstractECMultiplier
	{
		// Token: 0x06000D3D RID: 3389 RVA: 0x0004A970 File Offset: 0x00048B70
		protected override ECPoint MultiplyPositive(ECPoint p, BigInteger k)
		{
			ECCurve curve = p.Curve;
			int combSize = FixedPointUtilities.GetCombSize(curve);
			if (k.BitLength > combSize)
			{
				throw new InvalidOperationException("fixed-point comb doesn't support scalars larger than the curve order");
			}
			int widthForCombSize = this.GetWidthForCombSize(combSize);
			FixedPointPreCompInfo fixedPointPreCompInfo = FixedPointUtilities.Precompute(p, widthForCombSize);
			ECPoint[] preComp = fixedPointPreCompInfo.PreComp;
			int width = fixedPointPreCompInfo.Width;
			int num = (combSize + width - 1) / width;
			ECPoint ecpoint = curve.Infinity;
			int num2 = num * width - 1;
			for (int i = 0; i < num; i++)
			{
				int num3 = 0;
				for (int j = num2 - i; j >= 0; j -= num)
				{
					num3 <<= 1;
					if (k.TestBit(j))
					{
						num3 |= 1;
					}
				}
				ecpoint = ecpoint.TwicePlus(preComp[num3]);
			}
			return ecpoint;
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x0004AA3C File Offset: 0x00048C3C
		protected virtual int GetWidthForCombSize(int combSize)
		{
			return (combSize <= 257) ? 5 : 6;
		}
	}
}
