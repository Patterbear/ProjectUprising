using System;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x020001B4 RID: 436
	public abstract class AbstractFpPoint : ECPointBase
	{
		// Token: 0x060009D1 RID: 2513 RVA: 0x00037068 File Offset: 0x00035268
		protected AbstractFpPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression) : base(curve, x, y, withCompression)
		{
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x00037078 File Offset: 0x00035278
		protected AbstractFpPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) : base(curve, x, y, zs, withCompression)
		{
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060009D3 RID: 2515 RVA: 0x00037088 File Offset: 0x00035288
		protected internal override bool CompressionYTilde
		{
			get
			{
				return this.AffineYCoord.TestBitZero();
			}
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x00037098 File Offset: 0x00035298
		protected override bool SatisfiesCurveEquation()
		{
			ECFieldElement rawXCoord = base.RawXCoord;
			ECFieldElement rawYCoord = base.RawYCoord;
			ECFieldElement ecfieldElement = this.Curve.A;
			ECFieldElement ecfieldElement2 = this.Curve.B;
			ECFieldElement ecfieldElement3 = rawYCoord.Square();
			switch (this.CurveCoordinateSystem)
			{
			case 0:
				break;
			case 1:
			{
				ECFieldElement ecfieldElement4 = base.RawZCoords[0];
				if (!ecfieldElement4.IsOne)
				{
					ECFieldElement b = ecfieldElement4.Square();
					ECFieldElement b2 = ecfieldElement4.Multiply(b);
					ecfieldElement3 = ecfieldElement3.Multiply(ecfieldElement4);
					ecfieldElement = ecfieldElement.Multiply(b);
					ecfieldElement2 = ecfieldElement2.Multiply(b2);
				}
				break;
			}
			case 2:
			case 3:
			case 4:
			{
				ECFieldElement ecfieldElement5 = base.RawZCoords[0];
				if (!ecfieldElement5.IsOne)
				{
					ECFieldElement ecfieldElement6 = ecfieldElement5.Square();
					ECFieldElement b3 = ecfieldElement6.Square();
					ECFieldElement b4 = ecfieldElement6.Multiply(b3);
					ecfieldElement = ecfieldElement.Multiply(b3);
					ecfieldElement2 = ecfieldElement2.Multiply(b4);
				}
				break;
			}
			default:
				throw new InvalidOperationException("unsupported coordinate system");
			}
			ECFieldElement other = rawXCoord.Square().Add(ecfieldElement).Multiply(rawXCoord).Add(ecfieldElement2);
			return ecfieldElement3.Equals(other);
		}
	}
}
