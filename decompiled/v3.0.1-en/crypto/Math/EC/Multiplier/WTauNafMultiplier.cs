using System;
using Org.BouncyCastle.Math.EC.Abc;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	// Token: 0x020001FB RID: 507
	public class WTauNafMultiplier : AbstractECMultiplier
	{
		// Token: 0x06000D65 RID: 3429 RVA: 0x0004B708 File Offset: 0x00049908
		protected override ECPoint MultiplyPositive(ECPoint point, BigInteger k)
		{
			if (!(point is F2mPoint))
			{
				throw new ArgumentException("Only F2mPoint can be used in WTauNafMultiplier");
			}
			F2mPoint f2mPoint = (F2mPoint)point;
			F2mCurve f2mCurve = (F2mCurve)f2mPoint.Curve;
			int m = f2mCurve.M;
			sbyte a = (sbyte)f2mCurve.A.ToBigInteger().IntValue;
			sbyte mu = f2mCurve.GetMu();
			BigInteger[] si = f2mCurve.GetSi();
			ZTauElement lambda = Tnaf.PartModReduction(k, m, a, si, mu, 10);
			return this.MultiplyWTnaf(f2mPoint, lambda, f2mCurve.GetPreCompInfo(f2mPoint, WTauNafMultiplier.PRECOMP_NAME), a, mu);
		}

		// Token: 0x06000D66 RID: 3430 RVA: 0x0004B790 File Offset: 0x00049990
		private F2mPoint MultiplyWTnaf(F2mPoint p, ZTauElement lambda, PreCompInfo preCompInfo, sbyte a, sbyte mu)
		{
			ZTauElement[] alpha = ((int)a != 0) ? Tnaf.Alpha1 : Tnaf.Alpha0;
			BigInteger tw = Tnaf.GetTw(mu, 4);
			sbyte[] u = Tnaf.TauAdicWNaf(mu, lambda, 4, BigInteger.ValueOf(16L), tw, alpha);
			return WTauNafMultiplier.MultiplyFromWTnaf(p, u, preCompInfo);
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x0004B7DC File Offset: 0x000499DC
		private static F2mPoint MultiplyFromWTnaf(F2mPoint p, sbyte[] u, PreCompInfo preCompInfo)
		{
			F2mCurve f2mCurve = (F2mCurve)p.Curve;
			sbyte a = (sbyte)f2mCurve.A.ToBigInteger().IntValue;
			F2mPoint[] preComp;
			if (preCompInfo == null || !(preCompInfo is WTauNafPreCompInfo))
			{
				preComp = Tnaf.GetPreComp(p, a);
				WTauNafPreCompInfo wtauNafPreCompInfo = new WTauNafPreCompInfo();
				wtauNafPreCompInfo.PreComp = preComp;
				f2mCurve.SetPreCompInfo(p, WTauNafMultiplier.PRECOMP_NAME, wtauNafPreCompInfo);
			}
			else
			{
				preComp = ((WTauNafPreCompInfo)preCompInfo).PreComp;
			}
			F2mPoint f2mPoint = (F2mPoint)f2mCurve.Infinity;
			for (int i = u.Length - 1; i >= 0; i--)
			{
				f2mPoint = Tnaf.Tau(f2mPoint);
				sbyte b = u[i];
				if ((int)b != 0)
				{
					if ((int)b > 0)
					{
						f2mPoint = f2mPoint.AddSimple(preComp[(int)b]);
					}
					else
					{
						f2mPoint = f2mPoint.SubtractSimple(preComp[-(int)b]);
					}
				}
			}
			return f2mPoint;
		}

		// Token: 0x04000954 RID: 2388
		internal static readonly string PRECOMP_NAME = "bc_wtnaf";
	}
}
