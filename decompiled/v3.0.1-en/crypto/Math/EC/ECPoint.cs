using System;
using System.Collections;
using System.Text;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x020001E2 RID: 482
	public abstract class ECPoint
	{
		// Token: 0x06000C52 RID: 3154 RVA: 0x00044E68 File Offset: 0x00043068
		protected ECPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression) : this(curve, x, y, ECPoint.GetInitialZCoords(curve), withCompression)
		{
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x00044E7C File Offset: 0x0004307C
		internal ECPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			this.m_curve = curve;
			this.m_x = x;
			this.m_y = y;
			this.m_zs = zs;
			this.m_withCompression = withCompression;
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x00044EC0 File Offset: 0x000430C0
		protected static ECFieldElement[] GetInitialZCoords(ECCurve curve)
		{
			int num = (curve != null) ? curve.CoordinateSystem : 0;
			int num2 = num;
			if (num2 != 0 && num2 != 5)
			{
				ECFieldElement ecfieldElement = curve.FromBigInteger(BigInteger.One);
				switch (num)
				{
				case 1:
				case 2:
				case 6:
					return new ECFieldElement[]
					{
						ecfieldElement
					};
				case 3:
					return new ECFieldElement[]
					{
						ecfieldElement,
						ecfieldElement,
						ecfieldElement
					};
				case 4:
					return new ECFieldElement[]
					{
						ecfieldElement,
						curve.A
					};
				}
				throw new ArgumentException("unknown coordinate system");
			}
			return ECPoint.EMPTY_ZS;
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x00044F70 File Offset: 0x00043170
		protected internal bool SatisfiesCofactor()
		{
			BigInteger cofactor = this.Curve.Cofactor;
			return cofactor == null || cofactor.Equals(BigInteger.One) || !ECAlgorithms.ReferenceMultiply(this, cofactor).IsInfinity;
		}

		// Token: 0x06000C57 RID: 3159
		protected abstract bool SatisfiesCurveEquation();

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000C58 RID: 3160 RVA: 0x00044FB4 File Offset: 0x000431B4
		public virtual ECCurve Curve
		{
			get
			{
				return this.m_curve;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000C59 RID: 3161 RVA: 0x00044FBC File Offset: 0x000431BC
		protected virtual int CurveCoordinateSystem
		{
			get
			{
				return (this.m_curve != null) ? this.m_curve.CoordinateSystem : 0;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000C5A RID: 3162 RVA: 0x00044FDC File Offset: 0x000431DC
		public virtual ECFieldElement AffineXCoord
		{
			get
			{
				this.CheckNormalized();
				return this.XCoord;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000C5B RID: 3163 RVA: 0x00044FEC File Offset: 0x000431EC
		public virtual ECFieldElement AffineYCoord
		{
			get
			{
				this.CheckNormalized();
				return this.YCoord;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000C5C RID: 3164 RVA: 0x00044FFC File Offset: 0x000431FC
		public virtual ECFieldElement XCoord
		{
			get
			{
				return this.m_x;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000C5D RID: 3165 RVA: 0x00045004 File Offset: 0x00043204
		public virtual ECFieldElement YCoord
		{
			get
			{
				return this.m_y;
			}
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x0004500C File Offset: 0x0004320C
		public virtual ECFieldElement GetZCoord(int index)
		{
			return (index >= 0 && index < this.m_zs.Length) ? this.m_zs[index] : null;
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000C5F RID: 3167 RVA: 0x00045034 File Offset: 0x00043234
		protected internal ECFieldElement RawXCoord
		{
			get
			{
				return this.m_x;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000C60 RID: 3168 RVA: 0x0004503C File Offset: 0x0004323C
		protected internal ECFieldElement RawYCoord
		{
			get
			{
				return this.m_y;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000C61 RID: 3169 RVA: 0x00045044 File Offset: 0x00043244
		protected internal ECFieldElement[] RawZCoords
		{
			get
			{
				return this.m_zs;
			}
		}

		// Token: 0x06000C62 RID: 3170 RVA: 0x0004504C File Offset: 0x0004324C
		protected virtual void CheckNormalized()
		{
			if (!this.IsNormalized())
			{
				throw new InvalidOperationException("point not in normal form");
			}
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x00045064 File Offset: 0x00043264
		public virtual bool IsNormalized()
		{
			int curveCoordinateSystem = this.CurveCoordinateSystem;
			return curveCoordinateSystem == 0 || curveCoordinateSystem == 5 || this.IsInfinity || this.RawZCoords[0].IsOne;
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x000450A0 File Offset: 0x000432A0
		public virtual ECPoint Normalize()
		{
			if (this.IsInfinity)
			{
				return this;
			}
			int curveCoordinateSystem = this.CurveCoordinateSystem;
			if (curveCoordinateSystem == 0 || curveCoordinateSystem == 5)
			{
				return this;
			}
			ECFieldElement ecfieldElement = this.RawZCoords[0];
			if (ecfieldElement.IsOne)
			{
				return this;
			}
			return this.Normalize(ecfieldElement.Invert());
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x000450F8 File Offset: 0x000432F8
		internal virtual ECPoint Normalize(ECFieldElement zInv)
		{
			switch (this.CurveCoordinateSystem)
			{
			case 1:
			case 6:
				return this.CreateScaledPoint(zInv, zInv);
			case 2:
			case 3:
			case 4:
			{
				ECFieldElement ecfieldElement = zInv.Square();
				ECFieldElement sy = ecfieldElement.Multiply(zInv);
				return this.CreateScaledPoint(ecfieldElement, sy);
			}
			}
			throw new InvalidOperationException("not a projective coordinate system");
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x0004515C File Offset: 0x0004335C
		protected virtual ECPoint CreateScaledPoint(ECFieldElement sx, ECFieldElement sy)
		{
			return this.Curve.CreateRawPoint(this.RawXCoord.Multiply(sx), this.RawYCoord.Multiply(sy), this.IsCompressed);
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000C67 RID: 3175 RVA: 0x00045188 File Offset: 0x00043388
		public bool IsInfinity
		{
			get
			{
				return this.m_x == null && this.m_y == null;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000C68 RID: 3176 RVA: 0x000451A4 File Offset: 0x000433A4
		public bool IsCompressed
		{
			get
			{
				return this.m_withCompression;
			}
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x000451AC File Offset: 0x000433AC
		public bool IsValid()
		{
			if (this.IsInfinity)
			{
				return true;
			}
			ECCurve curve = this.Curve;
			if (curve != null)
			{
				if (!this.SatisfiesCurveEquation())
				{
					return false;
				}
				if (!this.SatisfiesCofactor())
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x000451F0 File Offset: 0x000433F0
		public virtual ECPoint ScaleX(ECFieldElement scale)
		{
			return (!this.IsInfinity) ? this.Curve.CreateRawPoint(this.RawXCoord.Multiply(scale), this.RawYCoord, this.RawZCoords, this.IsCompressed) : this;
		}

		// Token: 0x06000C6B RID: 3179 RVA: 0x0004522C File Offset: 0x0004342C
		public virtual ECPoint ScaleY(ECFieldElement scale)
		{
			return (!this.IsInfinity) ? this.Curve.CreateRawPoint(this.RawXCoord, this.RawYCoord.Multiply(scale), this.RawZCoords, this.IsCompressed) : this;
		}

		// Token: 0x06000C6C RID: 3180 RVA: 0x00045268 File Offset: 0x00043468
		public override bool Equals(object obj)
		{
			return this.Equals(obj as ECPoint);
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x00045278 File Offset: 0x00043478
		public virtual bool Equals(ECPoint other)
		{
			if (this == other)
			{
				return true;
			}
			if (other == null)
			{
				return false;
			}
			ECCurve curve = this.Curve;
			ECCurve curve2 = other.Curve;
			bool flag = null == curve;
			bool flag2 = null == curve2;
			bool isInfinity = this.IsInfinity;
			bool isInfinity2 = other.IsInfinity;
			if (isInfinity || isInfinity2)
			{
				return isInfinity && isInfinity2 && (flag || flag2 || curve.Equals(curve2));
			}
			ECPoint ecpoint = this;
			ECPoint ecpoint2 = other;
			if (!flag || !flag2)
			{
				if (flag)
				{
					ecpoint2 = ecpoint2.Normalize();
				}
				else if (flag2)
				{
					ecpoint = ecpoint.Normalize();
				}
				else
				{
					if (!curve.Equals(curve2))
					{
						return false;
					}
					ECPoint[] array = new ECPoint[]
					{
						this,
						curve.ImportPoint(ecpoint2)
					};
					curve.NormalizeAll(array);
					ecpoint = array[0];
					ecpoint2 = array[1];
				}
			}
			return ecpoint.XCoord.Equals(ecpoint2.XCoord) && ecpoint.YCoord.Equals(ecpoint2.YCoord);
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x0004539C File Offset: 0x0004359C
		public override int GetHashCode()
		{
			ECCurve curve = this.Curve;
			int num = (curve != null) ? (~curve.GetHashCode()) : 0;
			if (!this.IsInfinity)
			{
				ECPoint ecpoint = this.Normalize();
				num ^= ecpoint.XCoord.GetHashCode() * 17;
				num ^= ecpoint.YCoord.GetHashCode() * 257;
			}
			return num;
		}

		// Token: 0x06000C6F RID: 3183 RVA: 0x000453FC File Offset: 0x000435FC
		public override string ToString()
		{
			if (this.IsInfinity)
			{
				return "INF";
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append('(');
			stringBuilder.Append(this.RawXCoord);
			stringBuilder.Append(',');
			stringBuilder.Append(this.RawYCoord);
			for (int i = 0; i < this.m_zs.Length; i++)
			{
				stringBuilder.Append(',');
				stringBuilder.Append(this.m_zs[i]);
			}
			stringBuilder.Append(')');
			return stringBuilder.ToString();
		}

		// Token: 0x06000C70 RID: 3184 RVA: 0x0004548C File Offset: 0x0004368C
		public virtual byte[] GetEncoded()
		{
			return this.GetEncoded(this.m_withCompression);
		}

		// Token: 0x06000C71 RID: 3185
		public abstract byte[] GetEncoded(bool compressed);

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000C72 RID: 3186
		protected internal abstract bool CompressionYTilde { get; }

		// Token: 0x06000C73 RID: 3187
		public abstract ECPoint Add(ECPoint b);

		// Token: 0x06000C74 RID: 3188
		public abstract ECPoint Negate();

		// Token: 0x06000C75 RID: 3189 RVA: 0x0004549C File Offset: 0x0004369C
		public virtual ECPoint TimesPow2(int e)
		{
			if (e < 0)
			{
				throw new ArgumentException("cannot be negative", "e");
			}
			ECPoint ecpoint = this;
			while (--e >= 0)
			{
				ecpoint = ecpoint.Twice();
			}
			return ecpoint;
		}

		// Token: 0x06000C76 RID: 3190
		public abstract ECPoint Twice();

		// Token: 0x06000C77 RID: 3191
		public abstract ECPoint Multiply(BigInteger b);

		// Token: 0x06000C78 RID: 3192 RVA: 0x000454DC File Offset: 0x000436DC
		public virtual ECPoint TwicePlus(ECPoint b)
		{
			return this.Twice().Add(b);
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x000454EC File Offset: 0x000436EC
		public virtual ECPoint ThreeTimes()
		{
			return this.TwicePlus(this);
		}

		// Token: 0x04000918 RID: 2328
		protected static ECFieldElement[] EMPTY_ZS = new ECFieldElement[0];

		// Token: 0x04000919 RID: 2329
		protected internal readonly ECCurve m_curve;

		// Token: 0x0400091A RID: 2330
		protected internal readonly ECFieldElement m_x;

		// Token: 0x0400091B RID: 2331
		protected internal readonly ECFieldElement m_y;

		// Token: 0x0400091C RID: 2332
		protected internal readonly ECFieldElement[] m_zs;

		// Token: 0x0400091D RID: 2333
		protected internal readonly bool m_withCompression;

		// Token: 0x0400091E RID: 2334
		protected internal IDictionary m_preCompTable = null;
	}
}
