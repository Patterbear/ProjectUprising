using System;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x020001B2 RID: 434
	public abstract class AbstractF2mPoint : ECPointBase
	{
		// Token: 0x060009CC RID: 2508 RVA: 0x00036E10 File Offset: 0x00035010
		protected AbstractF2mPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression) : base(curve, x, y, withCompression)
		{
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x00036E20 File Offset: 0x00035020
		protected AbstractF2mPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) : base(curve, x, y, zs, withCompression)
		{
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x00036E30 File Offset: 0x00035030
		protected override bool SatisfiesCurveEquation()
		{
			ECCurve curve = this.Curve;
			ECFieldElement rawXCoord = base.RawXCoord;
			ECFieldElement rawYCoord = base.RawYCoord;
			ECFieldElement ecfieldElement = curve.A;
			ECFieldElement ecfieldElement2 = curve.B;
			int coordinateSystem = curve.CoordinateSystem;
			ECFieldElement ecfieldElement4;
			ECFieldElement ecfieldElement5;
			if (coordinateSystem == 6)
			{
				ECFieldElement ecfieldElement3 = base.RawZCoords[0];
				bool isOne = ecfieldElement3.IsOne;
				if (rawXCoord.IsZero)
				{
					ecfieldElement4 = rawYCoord.Square();
					ecfieldElement5 = ecfieldElement2;
					if (!isOne)
					{
						ECFieldElement b = ecfieldElement3.Square();
						ecfieldElement5 = ecfieldElement5.Multiply(b);
					}
				}
				else
				{
					ECFieldElement ecfieldElement6 = rawYCoord;
					ECFieldElement ecfieldElement7 = rawXCoord.Square();
					if (isOne)
					{
						ecfieldElement4 = ecfieldElement6.Square().Add(ecfieldElement6).Add(ecfieldElement);
						ecfieldElement5 = ecfieldElement7.Square().Add(ecfieldElement2);
					}
					else
					{
						ECFieldElement ecfieldElement8 = ecfieldElement3.Square();
						ECFieldElement y = ecfieldElement8.Square();
						ecfieldElement4 = ecfieldElement6.Add(ecfieldElement3).MultiplyPlusProduct(ecfieldElement6, ecfieldElement, ecfieldElement8);
						ecfieldElement5 = ecfieldElement7.SquarePlusProduct(ecfieldElement2, y);
					}
					ecfieldElement4 = ecfieldElement4.Multiply(ecfieldElement7);
				}
			}
			else
			{
				ecfieldElement4 = rawYCoord.Add(rawXCoord).Multiply(rawYCoord);
				int num = coordinateSystem;
				if (num != 0)
				{
					if (num != 1)
					{
						throw new InvalidOperationException("unsupported coordinate system");
					}
					ECFieldElement ecfieldElement9 = base.RawZCoords[0];
					if (!ecfieldElement9.IsOne)
					{
						ECFieldElement b2 = ecfieldElement9.Square();
						ECFieldElement b3 = ecfieldElement9.Multiply(b2);
						ecfieldElement4 = ecfieldElement4.Multiply(ecfieldElement9);
						ecfieldElement = ecfieldElement.Multiply(ecfieldElement9);
						ecfieldElement2 = ecfieldElement2.Multiply(b3);
					}
				}
				ecfieldElement5 = rawXCoord.Add(ecfieldElement).Multiply(rawXCoord.Square()).Add(ecfieldElement2);
			}
			return ecfieldElement4.Equals(ecfieldElement5);
		}
	}
}
