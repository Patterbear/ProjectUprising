using System;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x020001EB RID: 491
	public class F2mPoint : AbstractF2mPoint
	{
		// Token: 0x06000CB9 RID: 3257 RVA: 0x00046228 File Offset: 0x00044428
		public F2mPoint(ECCurve curve, ECFieldElement x, ECFieldElement y) : this(curve, x, y, false)
		{
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x00046234 File Offset: 0x00044434
		public F2mPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression) : base(curve, x, y, withCompression)
		{
			if (x == null != (y == null))
			{
				throw new ArgumentException("Exactly one of the field elements is null");
			}
			if (x != null)
			{
				F2mFieldElement.CheckFieldElements(x, y);
				if (curve != null)
				{
					F2mFieldElement.CheckFieldElements(x, curve.A);
				}
			}
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x00046284 File Offset: 0x00044484
		internal F2mPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) : base(curve, x, y, zs, withCompression)
		{
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000CBC RID: 3260 RVA: 0x00046294 File Offset: 0x00044494
		public override ECFieldElement YCoord
		{
			get
			{
				int curveCoordinateSystem = this.CurveCoordinateSystem;
				int num = curveCoordinateSystem;
				if (num != 5 && num != 6)
				{
					return base.RawYCoord;
				}
				ECFieldElement rawXCoord = base.RawXCoord;
				ECFieldElement rawYCoord = base.RawYCoord;
				if (base.IsInfinity || rawXCoord.IsZero)
				{
					return rawYCoord;
				}
				ECFieldElement ecfieldElement = rawYCoord.Add(rawXCoord).Multiply(rawXCoord);
				if (curveCoordinateSystem == 6)
				{
					ECFieldElement ecfieldElement2 = base.RawZCoords[0];
					if (!ecfieldElement2.IsOne)
					{
						ecfieldElement = ecfieldElement.Divide(ecfieldElement2);
					}
				}
				return ecfieldElement;
			}
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x00046324 File Offset: 0x00044524
		public override ECPoint ScaleX(ECFieldElement scale)
		{
			if (base.IsInfinity)
			{
				return this;
			}
			int curveCoordinateSystem = this.CurveCoordinateSystem;
			if (curveCoordinateSystem == 5)
			{
				ECFieldElement rawXCoord = base.RawXCoord;
				ECFieldElement rawYCoord = base.RawYCoord;
				ECFieldElement b = rawXCoord.Multiply(scale);
				ECFieldElement y = rawYCoord.Add(rawXCoord).Divide(scale).Add(b);
				return this.Curve.CreateRawPoint(rawXCoord, y, base.RawZCoords, base.IsCompressed);
			}
			if (curveCoordinateSystem != 6)
			{
				return base.ScaleX(scale);
			}
			ECFieldElement rawXCoord2 = base.RawXCoord;
			ECFieldElement rawYCoord2 = base.RawYCoord;
			ECFieldElement ecfieldElement = base.RawZCoords[0];
			ECFieldElement b2 = rawXCoord2.Multiply(scale.Square());
			ECFieldElement y2 = rawYCoord2.Add(rawXCoord2).Add(b2);
			ECFieldElement ecfieldElement2 = ecfieldElement.Multiply(scale);
			return this.Curve.CreateRawPoint(rawXCoord2, y2, new ECFieldElement[]
			{
				ecfieldElement2
			}, base.IsCompressed);
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x0004640C File Offset: 0x0004460C
		public override ECPoint ScaleY(ECFieldElement scale)
		{
			if (base.IsInfinity)
			{
				return this;
			}
			int curveCoordinateSystem = this.CurveCoordinateSystem;
			if (curveCoordinateSystem != 5 && curveCoordinateSystem != 6)
			{
				return base.ScaleY(scale);
			}
			ECFieldElement rawXCoord = base.RawXCoord;
			ECFieldElement rawYCoord = base.RawYCoord;
			ECFieldElement y = rawYCoord.Add(rawXCoord).Multiply(scale).Add(rawXCoord);
			return this.Curve.CreateRawPoint(rawXCoord, y, base.RawZCoords, base.IsCompressed);
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000CBF RID: 3263 RVA: 0x00046484 File Offset: 0x00044684
		protected internal override bool CompressionYTilde
		{
			get
			{
				ECFieldElement rawXCoord = base.RawXCoord;
				if (rawXCoord.IsZero)
				{
					return false;
				}
				ECFieldElement rawYCoord = base.RawYCoord;
				int curveCoordinateSystem = this.CurveCoordinateSystem;
				if (curveCoordinateSystem != 5 && curveCoordinateSystem != 6)
				{
					return rawYCoord.Divide(rawXCoord).TestBitZero();
				}
				return rawYCoord.TestBitZero() != rawXCoord.TestBitZero();
			}
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x000464E4 File Offset: 0x000446E4
		private static void CheckPoints(ECPoint a, ECPoint b)
		{
			if (!a.Curve.Equals(b.Curve))
			{
				throw new ArgumentException("Only points on the same curve can be added or subtracted");
			}
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x00046508 File Offset: 0x00044708
		public override ECPoint Add(ECPoint b)
		{
			F2mPoint.CheckPoints(this, b);
			return this.AddSimple((F2mPoint)b);
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x00046520 File Offset: 0x00044720
		internal F2mPoint AddSimple(F2mPoint b)
		{
			if (base.IsInfinity)
			{
				return b;
			}
			if (b.IsInfinity)
			{
				return this;
			}
			ECCurve curve = this.Curve;
			int coordinateSystem = curve.CoordinateSystem;
			ECFieldElement rawXCoord = base.RawXCoord;
			ECFieldElement rawXCoord2 = b.RawXCoord;
			int num = coordinateSystem;
			if (num != 0)
			{
				if (num != 1)
				{
					if (num != 6)
					{
						throw new InvalidOperationException("unsupported coordinate system");
					}
					if (rawXCoord.IsZero)
					{
						if (rawXCoord2.IsZero)
						{
							return (F2mPoint)curve.Infinity;
						}
						return b.AddSimple(this);
					}
					else
					{
						ECFieldElement rawYCoord = base.RawYCoord;
						ECFieldElement ecfieldElement = base.RawZCoords[0];
						ECFieldElement rawYCoord2 = b.RawYCoord;
						ECFieldElement ecfieldElement2 = b.RawZCoords[0];
						bool isOne = ecfieldElement.IsOne;
						ECFieldElement ecfieldElement3 = rawXCoord2;
						ECFieldElement ecfieldElement4 = rawYCoord2;
						if (!isOne)
						{
							ecfieldElement3 = ecfieldElement3.Multiply(ecfieldElement);
							ecfieldElement4 = ecfieldElement4.Multiply(ecfieldElement);
						}
						bool isOne2 = ecfieldElement2.IsOne;
						ECFieldElement ecfieldElement5 = rawXCoord;
						ECFieldElement ecfieldElement6 = rawYCoord;
						if (!isOne2)
						{
							ecfieldElement5 = ecfieldElement5.Multiply(ecfieldElement2);
							ecfieldElement6 = ecfieldElement6.Multiply(ecfieldElement2);
						}
						ECFieldElement ecfieldElement7 = ecfieldElement6.Add(ecfieldElement4);
						ECFieldElement ecfieldElement8 = ecfieldElement5.Add(ecfieldElement3);
						if (!ecfieldElement8.IsZero)
						{
							ECFieldElement ecfieldElement10;
							ECFieldElement y;
							ECFieldElement ecfieldElement12;
							if (rawXCoord2.IsZero)
							{
								ECPoint ecpoint = this.Normalize();
								rawXCoord = ecpoint.RawXCoord;
								ECFieldElement ycoord = ecpoint.YCoord;
								ECFieldElement b2 = rawYCoord2;
								ECFieldElement ecfieldElement9 = ycoord.Add(b2).Divide(rawXCoord);
								ecfieldElement10 = ecfieldElement9.Square().Add(ecfieldElement9).Add(rawXCoord).Add(curve.A);
								if (ecfieldElement10.IsZero)
								{
									return new F2mPoint(curve, ecfieldElement10, curve.B.Sqrt(), base.IsCompressed);
								}
								ECFieldElement ecfieldElement11 = ecfieldElement9.Multiply(rawXCoord.Add(ecfieldElement10)).Add(ecfieldElement10).Add(ycoord);
								y = ecfieldElement11.Divide(ecfieldElement10).Add(ecfieldElement10);
								ecfieldElement12 = curve.FromBigInteger(BigInteger.One);
							}
							else
							{
								ecfieldElement8 = ecfieldElement8.Square();
								ECFieldElement ecfieldElement13 = ecfieldElement7.Multiply(ecfieldElement5);
								ECFieldElement ecfieldElement14 = ecfieldElement7.Multiply(ecfieldElement3);
								ecfieldElement10 = ecfieldElement13.Multiply(ecfieldElement14);
								if (ecfieldElement10.IsZero)
								{
									return new F2mPoint(curve, ecfieldElement10, curve.B.Sqrt(), base.IsCompressed);
								}
								ECFieldElement ecfieldElement15 = ecfieldElement7.Multiply(ecfieldElement8);
								if (!isOne2)
								{
									ecfieldElement15 = ecfieldElement15.Multiply(ecfieldElement2);
								}
								y = ecfieldElement14.Add(ecfieldElement8).SquarePlusProduct(ecfieldElement15, rawYCoord.Add(ecfieldElement));
								ecfieldElement12 = ecfieldElement15;
								if (!isOne)
								{
									ecfieldElement12 = ecfieldElement12.Multiply(ecfieldElement);
								}
							}
							return new F2mPoint(curve, ecfieldElement10, y, new ECFieldElement[]
							{
								ecfieldElement12
							}, base.IsCompressed);
						}
						if (ecfieldElement7.IsZero)
						{
							return (F2mPoint)this.Twice();
						}
						return (F2mPoint)curve.Infinity;
					}
				}
				else
				{
					ECFieldElement rawYCoord3 = base.RawYCoord;
					ECFieldElement ecfieldElement16 = base.RawZCoords[0];
					ECFieldElement rawYCoord4 = b.RawYCoord;
					ECFieldElement ecfieldElement17 = b.RawZCoords[0];
					bool isOne3 = ecfieldElement16.IsOne;
					ECFieldElement ecfieldElement18 = rawYCoord4;
					ECFieldElement ecfieldElement19 = rawXCoord2;
					if (!isOne3)
					{
						ecfieldElement18 = ecfieldElement18.Multiply(ecfieldElement16);
						ecfieldElement19 = ecfieldElement19.Multiply(ecfieldElement16);
					}
					bool isOne4 = ecfieldElement17.IsOne;
					ECFieldElement ecfieldElement20 = rawYCoord3;
					ECFieldElement ecfieldElement21 = rawXCoord;
					if (!isOne4)
					{
						ecfieldElement20 = ecfieldElement20.Multiply(ecfieldElement17);
						ecfieldElement21 = ecfieldElement21.Multiply(ecfieldElement17);
					}
					ECFieldElement ecfieldElement22 = ecfieldElement18.Add(ecfieldElement20);
					ECFieldElement ecfieldElement23 = ecfieldElement19.Add(ecfieldElement21);
					if (!ecfieldElement23.IsZero)
					{
						ECFieldElement ecfieldElement24 = ecfieldElement23.Square();
						ECFieldElement ecfieldElement25 = ecfieldElement24.Multiply(ecfieldElement23);
						ECFieldElement b3 = (!isOne3) ? ((!isOne4) ? ecfieldElement16.Multiply(ecfieldElement17) : ecfieldElement16) : ecfieldElement17;
						ECFieldElement ecfieldElement26 = ecfieldElement22.Add(ecfieldElement23);
						ECFieldElement ecfieldElement27 = ecfieldElement26.MultiplyPlusProduct(ecfieldElement22, ecfieldElement24, curve.A).Multiply(b3).Add(ecfieldElement25);
						ECFieldElement x = ecfieldElement23.Multiply(ecfieldElement27);
						ECFieldElement b4 = (!isOne4) ? ecfieldElement24.Multiply(ecfieldElement17) : ecfieldElement24;
						ECFieldElement y2 = ecfieldElement22.MultiplyPlusProduct(rawXCoord, ecfieldElement23, rawYCoord3).MultiplyPlusProduct(b4, ecfieldElement26, ecfieldElement27);
						ECFieldElement ecfieldElement28 = ecfieldElement25.Multiply(b3);
						return new F2mPoint(curve, x, y2, new ECFieldElement[]
						{
							ecfieldElement28
						}, base.IsCompressed);
					}
					if (ecfieldElement22.IsZero)
					{
						return (F2mPoint)this.Twice();
					}
					return (F2mPoint)curve.Infinity;
				}
			}
			else
			{
				ECFieldElement rawYCoord5 = base.RawYCoord;
				ECFieldElement rawYCoord6 = b.RawYCoord;
				ECFieldElement ecfieldElement29 = rawXCoord.Add(rawXCoord2);
				ECFieldElement ecfieldElement30 = rawYCoord5.Add(rawYCoord6);
				if (!ecfieldElement29.IsZero)
				{
					ECFieldElement ecfieldElement31 = ecfieldElement30.Divide(ecfieldElement29);
					ECFieldElement ecfieldElement32 = ecfieldElement31.Square().Add(ecfieldElement31).Add(ecfieldElement29).Add(curve.A);
					ECFieldElement y3 = ecfieldElement31.Multiply(rawXCoord.Add(ecfieldElement32)).Add(ecfieldElement32).Add(rawYCoord5);
					return new F2mPoint(curve, ecfieldElement32, y3, base.IsCompressed);
				}
				if (ecfieldElement30.IsZero)
				{
					return (F2mPoint)this.Twice();
				}
				return (F2mPoint)curve.Infinity;
			}
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x00046A38 File Offset: 0x00044C38
		internal F2mPoint SubtractSimple(F2mPoint b)
		{
			if (b.IsInfinity)
			{
				return this;
			}
			return this.AddSimple((F2mPoint)b.Negate());
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x00046A58 File Offset: 0x00044C58
		public virtual F2mPoint Tau()
		{
			if (base.IsInfinity)
			{
				return this;
			}
			ECCurve curve = this.Curve;
			int coordinateSystem = curve.CoordinateSystem;
			ECFieldElement rawXCoord = base.RawXCoord;
			switch (coordinateSystem)
			{
			case 0:
			case 5:
			{
				ECFieldElement rawYCoord = base.RawYCoord;
				return new F2mPoint(curve, rawXCoord.Square(), rawYCoord.Square(), base.IsCompressed);
			}
			case 1:
			case 6:
			{
				ECFieldElement rawYCoord2 = base.RawYCoord;
				ECFieldElement ecfieldElement = base.RawZCoords[0];
				return new F2mPoint(curve, rawXCoord.Square(), rawYCoord2.Square(), new ECFieldElement[]
				{
					ecfieldElement.Square()
				}, base.IsCompressed);
			}
			}
			throw new InvalidOperationException("unsupported coordinate system");
		}

		// Token: 0x06000CC5 RID: 3269 RVA: 0x00046B18 File Offset: 0x00044D18
		public override ECPoint Twice()
		{
			if (base.IsInfinity)
			{
				return this;
			}
			ECCurve curve = this.Curve;
			ECFieldElement rawXCoord = base.RawXCoord;
			if (rawXCoord.IsZero)
			{
				return curve.Infinity;
			}
			int coordinateSystem = curve.CoordinateSystem;
			int num = coordinateSystem;
			if (num == 0)
			{
				ECFieldElement rawYCoord = base.RawYCoord;
				ECFieldElement ecfieldElement = rawYCoord.Divide(rawXCoord).Add(rawXCoord);
				ECFieldElement x = ecfieldElement.Square().Add(ecfieldElement).Add(curve.A);
				ECFieldElement y = rawXCoord.SquarePlusProduct(x, ecfieldElement.AddOne());
				return new F2mPoint(curve, x, y, base.IsCompressed);
			}
			if (num == 1)
			{
				ECFieldElement rawYCoord2 = base.RawYCoord;
				ECFieldElement ecfieldElement2 = base.RawZCoords[0];
				bool isOne = ecfieldElement2.IsOne;
				ECFieldElement ecfieldElement3 = (!isOne) ? rawXCoord.Multiply(ecfieldElement2) : rawXCoord;
				ECFieldElement b = (!isOne) ? rawYCoord2.Multiply(ecfieldElement2) : rawYCoord2;
				ECFieldElement ecfieldElement4 = rawXCoord.Square();
				ECFieldElement ecfieldElement5 = ecfieldElement4.Add(b);
				ECFieldElement ecfieldElement6 = ecfieldElement3;
				ECFieldElement ecfieldElement7 = ecfieldElement6.Square();
				ECFieldElement ecfieldElement8 = ecfieldElement5.Add(ecfieldElement6);
				ECFieldElement ecfieldElement9 = ecfieldElement8.MultiplyPlusProduct(ecfieldElement5, ecfieldElement7, curve.A);
				ECFieldElement x2 = ecfieldElement6.Multiply(ecfieldElement9);
				ECFieldElement y2 = ecfieldElement4.Square().MultiplyPlusProduct(ecfieldElement6, ecfieldElement9, ecfieldElement8);
				ECFieldElement ecfieldElement10 = ecfieldElement6.Multiply(ecfieldElement7);
				return new F2mPoint(curve, x2, y2, new ECFieldElement[]
				{
					ecfieldElement10
				}, base.IsCompressed);
			}
			if (num != 6)
			{
				throw new InvalidOperationException("unsupported coordinate system");
			}
			ECFieldElement rawYCoord3 = base.RawYCoord;
			ECFieldElement ecfieldElement11 = base.RawZCoords[0];
			bool isOne2 = ecfieldElement11.IsOne;
			ECFieldElement ecfieldElement12 = (!isOne2) ? rawYCoord3.Multiply(ecfieldElement11) : rawYCoord3;
			ECFieldElement ecfieldElement13 = (!isOne2) ? ecfieldElement11.Square() : ecfieldElement11;
			ECFieldElement a = curve.A;
			ECFieldElement ecfieldElement14 = (!isOne2) ? a.Multiply(ecfieldElement13) : a;
			ECFieldElement ecfieldElement15 = rawYCoord3.Square().Add(ecfieldElement12).Add(ecfieldElement14);
			if (ecfieldElement15.IsZero)
			{
				return new F2mPoint(curve, ecfieldElement15, curve.B.Sqrt(), base.IsCompressed);
			}
			ECFieldElement ecfieldElement16 = ecfieldElement15.Square();
			ECFieldElement ecfieldElement17 = (!isOne2) ? ecfieldElement15.Multiply(ecfieldElement13) : ecfieldElement15;
			ECFieldElement b2 = curve.B;
			ECFieldElement ecfieldElement19;
			if (b2.BitLength < curve.FieldSize >> 1)
			{
				ECFieldElement ecfieldElement18 = rawYCoord3.Add(rawXCoord).Square();
				ECFieldElement b3;
				if (b2.IsOne)
				{
					b3 = ecfieldElement14.Add(ecfieldElement13).Square();
				}
				else
				{
					b3 = ecfieldElement14.SquarePlusProduct(b2, ecfieldElement13.Square());
				}
				ecfieldElement19 = ecfieldElement18.Add(ecfieldElement15).Add(ecfieldElement13).Multiply(ecfieldElement18).Add(b3).Add(ecfieldElement16);
				if (a.IsZero)
				{
					ecfieldElement19 = ecfieldElement19.Add(ecfieldElement17);
				}
				else if (!a.IsOne)
				{
					ecfieldElement19 = ecfieldElement19.Add(a.AddOne().Multiply(ecfieldElement17));
				}
			}
			else
			{
				ECFieldElement ecfieldElement20 = (!isOne2) ? rawXCoord.Multiply(ecfieldElement11) : rawXCoord;
				ecfieldElement19 = ecfieldElement20.SquarePlusProduct(ecfieldElement15, ecfieldElement12).Add(ecfieldElement16).Add(ecfieldElement17);
			}
			return new F2mPoint(curve, ecfieldElement16, ecfieldElement19, new ECFieldElement[]
			{
				ecfieldElement17
			}, base.IsCompressed);
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x00046E84 File Offset: 0x00045084
		public override ECPoint TwicePlus(ECPoint b)
		{
			if (base.IsInfinity)
			{
				return b;
			}
			if (b.IsInfinity)
			{
				return this.Twice();
			}
			ECCurve curve = this.Curve;
			ECFieldElement rawXCoord = base.RawXCoord;
			if (rawXCoord.IsZero)
			{
				return b;
			}
			int coordinateSystem = curve.CoordinateSystem;
			int num = coordinateSystem;
			if (num != 6)
			{
				return this.Twice().Add(b);
			}
			ECFieldElement rawXCoord2 = b.RawXCoord;
			ECFieldElement ecfieldElement = b.RawZCoords[0];
			if (rawXCoord2.IsZero || !ecfieldElement.IsOne)
			{
				return this.Twice().Add(b);
			}
			ECFieldElement rawYCoord = base.RawYCoord;
			ECFieldElement ecfieldElement2 = base.RawZCoords[0];
			ECFieldElement rawYCoord2 = b.RawYCoord;
			ECFieldElement x = rawXCoord.Square();
			ECFieldElement b2 = rawYCoord.Square();
			ECFieldElement ecfieldElement3 = ecfieldElement2.Square();
			ECFieldElement b3 = rawYCoord.Multiply(ecfieldElement2);
			ECFieldElement b4 = curve.A.Multiply(ecfieldElement3).Add(b2).Add(b3);
			ECFieldElement ecfieldElement4 = rawYCoord2.AddOne();
			ECFieldElement ecfieldElement5 = curve.A.Add(ecfieldElement4).Multiply(ecfieldElement3).Add(b2).MultiplyPlusProduct(b4, x, ecfieldElement3);
			ECFieldElement ecfieldElement6 = rawXCoord2.Multiply(ecfieldElement3);
			ECFieldElement ecfieldElement7 = ecfieldElement6.Add(b4).Square();
			if (ecfieldElement7.IsZero)
			{
				if (ecfieldElement5.IsZero)
				{
					return b.Twice();
				}
				return curve.Infinity;
			}
			else
			{
				if (ecfieldElement5.IsZero)
				{
					return new F2mPoint(curve, ecfieldElement5, curve.B.Sqrt(), base.IsCompressed);
				}
				ECFieldElement x2 = ecfieldElement5.Square().Multiply(ecfieldElement6);
				ECFieldElement ecfieldElement8 = ecfieldElement5.Multiply(ecfieldElement7).Multiply(ecfieldElement3);
				ECFieldElement y = ecfieldElement5.Add(ecfieldElement7).Square().MultiplyPlusProduct(b4, ecfieldElement4, ecfieldElement8);
				return new F2mPoint(curve, x2, y, new ECFieldElement[]
				{
					ecfieldElement8
				}, base.IsCompressed);
			}
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x00047070 File Offset: 0x00045270
		public override ECPoint Negate()
		{
			if (base.IsInfinity)
			{
				return this;
			}
			ECFieldElement rawXCoord = base.RawXCoord;
			if (rawXCoord.IsZero)
			{
				return this;
			}
			ECCurve curve = this.Curve;
			switch (curve.CoordinateSystem)
			{
			case 0:
			{
				ECFieldElement rawYCoord = base.RawYCoord;
				return new F2mPoint(curve, rawXCoord, rawYCoord.Add(rawXCoord), base.IsCompressed);
			}
			case 1:
			{
				ECFieldElement rawYCoord2 = base.RawYCoord;
				ECFieldElement ecfieldElement = base.RawZCoords[0];
				return new F2mPoint(curve, rawXCoord, rawYCoord2.Add(rawXCoord), new ECFieldElement[]
				{
					ecfieldElement
				}, base.IsCompressed);
			}
			case 5:
			{
				ECFieldElement rawYCoord3 = base.RawYCoord;
				return new F2mPoint(curve, rawXCoord, rawYCoord3.AddOne(), base.IsCompressed);
			}
			case 6:
			{
				ECFieldElement rawYCoord4 = base.RawYCoord;
				ECFieldElement ecfieldElement2 = base.RawZCoords[0];
				return new F2mPoint(curve, rawXCoord, rawYCoord4.Add(ecfieldElement2), new ECFieldElement[]
				{
					ecfieldElement2
				}, base.IsCompressed);
			}
			}
			throw new InvalidOperationException("unsupported coordinate system");
		}
	}
}
