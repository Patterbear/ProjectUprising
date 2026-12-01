using System;
using System.Collections;
using Org.BouncyCastle.Math.EC.Endo;
using Org.BouncyCastle.Math.EC.Multiplier;
using Org.BouncyCastle.Math.Field;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x020001DF RID: 479
	public abstract class ECCurve
	{
		// Token: 0x06000C15 RID: 3093 RVA: 0x0004462C File Offset: 0x0004282C
		protected ECCurve(IFiniteField field)
		{
			this.m_field = field;
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000C16 RID: 3094
		public abstract int FieldSize { get; }

		// Token: 0x06000C17 RID: 3095
		public abstract ECFieldElement FromBigInteger(BigInteger x);

		// Token: 0x06000C18 RID: 3096 RVA: 0x00044650 File Offset: 0x00042850
		public virtual ECCurve.Config Configure()
		{
			return new ECCurve.Config(this, this.m_coord, this.m_endomorphism, this.m_multiplier);
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x0004466C File Offset: 0x0004286C
		public virtual ECPoint ValidatePoint(BigInteger x, BigInteger y)
		{
			ECPoint ecpoint = this.CreatePoint(x, y);
			if (!ecpoint.IsValid())
			{
				throw new ArgumentException("Invalid point coordinates");
			}
			return ecpoint;
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x0004469C File Offset: 0x0004289C
		[Obsolete("Per-point compression property will be removed")]
		public virtual ECPoint ValidatePoint(BigInteger x, BigInteger y, bool withCompression)
		{
			ECPoint ecpoint = this.CreatePoint(x, y, withCompression);
			if (!ecpoint.IsValid())
			{
				throw new ArgumentException("Invalid point coordinates");
			}
			return ecpoint;
		}

		// Token: 0x06000C1B RID: 3099 RVA: 0x000446CC File Offset: 0x000428CC
		public virtual ECPoint CreatePoint(BigInteger x, BigInteger y)
		{
			return this.CreatePoint(x, y, false);
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x000446D8 File Offset: 0x000428D8
		[Obsolete("Per-point compression property will be removed")]
		public virtual ECPoint CreatePoint(BigInteger x, BigInteger y, bool withCompression)
		{
			return this.CreateRawPoint(this.FromBigInteger(x), this.FromBigInteger(y), withCompression);
		}

		// Token: 0x06000C1D RID: 3101
		protected abstract ECCurve CloneCurve();

		// Token: 0x06000C1E RID: 3102
		protected internal abstract ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression);

		// Token: 0x06000C1F RID: 3103
		protected internal abstract ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression);

		// Token: 0x06000C20 RID: 3104 RVA: 0x000446F0 File Offset: 0x000428F0
		protected virtual ECMultiplier CreateDefaultMultiplier()
		{
			GlvEndomorphism glvEndomorphism = this.m_endomorphism as GlvEndomorphism;
			if (glvEndomorphism != null)
			{
				return new GlvMultiplier(this, glvEndomorphism);
			}
			return new WNafL2RMultiplier();
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x0004471C File Offset: 0x0004291C
		public virtual bool SupportsCoordinateSystem(int coord)
		{
			return coord == 0;
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x00044724 File Offset: 0x00042924
		public virtual PreCompInfo GetPreCompInfo(ECPoint point, string name)
		{
			this.CheckPoint(point);
			PreCompInfo result;
			lock (point)
			{
				IDictionary preCompTable = point.m_preCompTable;
				PreCompInfo preCompInfo2;
				if (preCompTable == null)
				{
					PreCompInfo preCompInfo = null;
					preCompInfo2 = preCompInfo;
				}
				else
				{
					preCompInfo2 = (PreCompInfo)preCompTable[name];
				}
				result = preCompInfo2;
			}
			return result;
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x00044784 File Offset: 0x00042984
		public virtual void SetPreCompInfo(ECPoint point, string name, PreCompInfo preCompInfo)
		{
			this.CheckPoint(point);
			lock (point)
			{
				IDictionary dictionary = point.m_preCompTable;
				if (dictionary == null)
				{
					dictionary = (point.m_preCompTable = Platform.CreateHashtable(4));
				}
				dictionary[name] = preCompInfo;
			}
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x000447E0 File Offset: 0x000429E0
		public virtual ECPoint ImportPoint(ECPoint p)
		{
			if (this == p.Curve)
			{
				return p;
			}
			if (p.IsInfinity)
			{
				return this.Infinity;
			}
			p = p.Normalize();
			return this.ValidatePoint(p.XCoord.ToBigInteger(), p.YCoord.ToBigInteger(), p.IsCompressed);
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x00044838 File Offset: 0x00042A38
		public virtual void NormalizeAll(ECPoint[] points)
		{
			this.NormalizeAll(points, 0, points.Length, null);
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x00044848 File Offset: 0x00042A48
		public virtual void NormalizeAll(ECPoint[] points, int off, int len, ECFieldElement iso)
		{
			this.CheckPoints(points, off, len);
			int coordinateSystem = this.CoordinateSystem;
			if (coordinateSystem != 0 && coordinateSystem != 5)
			{
				ECFieldElement[] array = new ECFieldElement[len];
				int[] array2 = new int[len];
				int num = 0;
				for (int i = 0; i < len; i++)
				{
					ECPoint ecpoint = points[off + i];
					if (ecpoint != null && (iso != null || !ecpoint.IsNormalized()))
					{
						array[num] = ecpoint.GetZCoord(0);
						array2[num++] = off + i;
					}
				}
				if (num == 0)
				{
					return;
				}
				ECAlgorithms.MontgomeryTrick(array, 0, num, iso);
				for (int j = 0; j < num; j++)
				{
					int num2 = array2[j];
					points[num2] = points[num2].Normalize(array[j]);
				}
				return;
			}
			else
			{
				if (iso != null)
				{
					throw new ArgumentException("not valid for affine coordinates", "iso");
				}
				return;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000C27 RID: 3111
		public abstract ECPoint Infinity { get; }

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000C28 RID: 3112 RVA: 0x0004492C File Offset: 0x00042B2C
		public virtual IFiniteField Field
		{
			get
			{
				return this.m_field;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000C29 RID: 3113 RVA: 0x00044934 File Offset: 0x00042B34
		public virtual ECFieldElement A
		{
			get
			{
				return this.m_a;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000C2A RID: 3114 RVA: 0x0004493C File Offset: 0x00042B3C
		public virtual ECFieldElement B
		{
			get
			{
				return this.m_b;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000C2B RID: 3115 RVA: 0x00044944 File Offset: 0x00042B44
		public virtual BigInteger Order
		{
			get
			{
				return this.m_order;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000C2C RID: 3116 RVA: 0x0004494C File Offset: 0x00042B4C
		public virtual BigInteger Cofactor
		{
			get
			{
				return this.m_cofactor;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000C2D RID: 3117 RVA: 0x00044954 File Offset: 0x00042B54
		public virtual int CoordinateSystem
		{
			get
			{
				return this.m_coord;
			}
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x0004495C File Offset: 0x00042B5C
		protected virtual void CheckPoint(ECPoint point)
		{
			if (point == null || this != point.Curve)
			{
				throw new ArgumentException("must be non-null and on this curve", "point");
			}
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x00044980 File Offset: 0x00042B80
		protected virtual void CheckPoints(ECPoint[] points, int off, int len)
		{
			if (points == null)
			{
				throw new ArgumentNullException("points");
			}
			if (off < 0 || len < 0 || off > points.Length - len)
			{
				throw new ArgumentException("invalid range specified", "points");
			}
			for (int i = 0; i < len; i++)
			{
				ECPoint ecpoint = points[off + i];
				if (ecpoint != null && this != ecpoint.Curve)
				{
					throw new ArgumentException("entries must be null or on this curve", "points");
				}
			}
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x00044A04 File Offset: 0x00042C04
		public virtual bool Equals(ECCurve other)
		{
			return this == other || (other != null && (this.Field.Equals(other.Field) && this.A.ToBigInteger().Equals(other.A.ToBigInteger())) && this.B.ToBigInteger().Equals(other.B.ToBigInteger()));
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x00044A78 File Offset: 0x00042C78
		public override bool Equals(object obj)
		{
			return this.Equals(obj as ECCurve);
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x00044A88 File Offset: 0x00042C88
		public override int GetHashCode()
		{
			return this.Field.GetHashCode() ^ Integers.RotateLeft(this.A.ToBigInteger().GetHashCode(), 8) ^ Integers.RotateLeft(this.B.ToBigInteger().GetHashCode(), 16);
		}

		// Token: 0x06000C33 RID: 3123
		protected abstract ECPoint DecompressPoint(int yTilde, BigInteger X1);

		// Token: 0x06000C34 RID: 3124 RVA: 0x00044AC4 File Offset: 0x00042CC4
		public virtual ECEndomorphism GetEndomorphism()
		{
			return this.m_endomorphism;
		}

		// Token: 0x06000C35 RID: 3125 RVA: 0x00044ACC File Offset: 0x00042CCC
		public virtual ECMultiplier GetMultiplier()
		{
			ECMultiplier multiplier;
			lock (this)
			{
				if (this.m_multiplier == null)
				{
					this.m_multiplier = this.CreateDefaultMultiplier();
				}
				multiplier = this.m_multiplier;
			}
			return multiplier;
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x00044B24 File Offset: 0x00042D24
		public virtual ECPoint DecodePoint(byte[] encoded)
		{
			int num = (this.FieldSize + 7) / 8;
			byte b = encoded[0];
			ECPoint ecpoint;
			switch (b)
			{
			case 0:
				if (encoded.Length != 1)
				{
					throw new ArgumentException("Incorrect length for infinity encoding", "encoded");
				}
				ecpoint = this.Infinity;
				goto IL_175;
			case 2:
			case 3:
			{
				if (encoded.Length != num + 1)
				{
					throw new ArgumentException("Incorrect length for compressed encoding", "encoded");
				}
				int yTilde = (int)(b & 1);
				BigInteger x = new BigInteger(1, encoded, 1, num);
				ecpoint = this.DecompressPoint(yTilde, x);
				if (!ecpoint.SatisfiesCofactor())
				{
					throw new ArgumentException("Invalid point");
				}
				goto IL_175;
			}
			case 4:
			{
				if (encoded.Length != 2 * num + 1)
				{
					throw new ArgumentException("Incorrect length for uncompressed encoding", "encoded");
				}
				BigInteger x2 = new BigInteger(1, encoded, 1, num);
				BigInteger y = new BigInteger(1, encoded, 1 + num, num);
				ecpoint = this.ValidatePoint(x2, y);
				goto IL_175;
			}
			case 6:
			case 7:
			{
				if (encoded.Length != 2 * num + 1)
				{
					throw new ArgumentException("Incorrect length for hybrid encoding", "encoded");
				}
				BigInteger x3 = new BigInteger(1, encoded, 1, num);
				BigInteger bigInteger = new BigInteger(1, encoded, 1 + num, num);
				if (bigInteger.TestBit(0) != (b == 7))
				{
					throw new ArgumentException("Inconsistent Y coordinate in hybrid encoding", "encoded");
				}
				ecpoint = this.ValidatePoint(x3, bigInteger);
				goto IL_175;
			}
			}
			throw new FormatException("Invalid point encoding " + b);
			IL_175:
			if (b != 0 && ecpoint.IsInfinity)
			{
				throw new ArgumentException("Invalid infinity encoding", "encoded");
			}
			return ecpoint;
		}

		// Token: 0x04000904 RID: 2308
		public const int COORD_AFFINE = 0;

		// Token: 0x04000905 RID: 2309
		public const int COORD_HOMOGENEOUS = 1;

		// Token: 0x04000906 RID: 2310
		public const int COORD_JACOBIAN = 2;

		// Token: 0x04000907 RID: 2311
		public const int COORD_JACOBIAN_CHUDNOVSKY = 3;

		// Token: 0x04000908 RID: 2312
		public const int COORD_JACOBIAN_MODIFIED = 4;

		// Token: 0x04000909 RID: 2313
		public const int COORD_LAMBDA_AFFINE = 5;

		// Token: 0x0400090A RID: 2314
		public const int COORD_LAMBDA_PROJECTIVE = 6;

		// Token: 0x0400090B RID: 2315
		public const int COORD_SKEWED = 7;

		// Token: 0x0400090C RID: 2316
		protected readonly IFiniteField m_field;

		// Token: 0x0400090D RID: 2317
		protected ECFieldElement m_a;

		// Token: 0x0400090E RID: 2318
		protected ECFieldElement m_b;

		// Token: 0x0400090F RID: 2319
		protected BigInteger m_order;

		// Token: 0x04000910 RID: 2320
		protected BigInteger m_cofactor;

		// Token: 0x04000911 RID: 2321
		protected int m_coord = 0;

		// Token: 0x04000912 RID: 2322
		protected ECEndomorphism m_endomorphism = null;

		// Token: 0x04000913 RID: 2323
		protected ECMultiplier m_multiplier = null;

		// Token: 0x020001E0 RID: 480
		public class Config
		{
			// Token: 0x06000C37 RID: 3127 RVA: 0x00044CC8 File Offset: 0x00042EC8
			internal Config(ECCurve outer, int coord, ECEndomorphism endomorphism, ECMultiplier multiplier)
			{
				this.outer = outer;
				this.coord = coord;
				this.endomorphism = endomorphism;
				this.multiplier = multiplier;
			}

			// Token: 0x06000C38 RID: 3128 RVA: 0x00044CF0 File Offset: 0x00042EF0
			public ECCurve.Config SetEndomorphism(ECEndomorphism endomorphism)
			{
				this.endomorphism = endomorphism;
				return this;
			}

			// Token: 0x06000C39 RID: 3129 RVA: 0x00044CFC File Offset: 0x00042EFC
			public ECCurve Create()
			{
				if (!this.outer.SupportsCoordinateSystem(this.coord))
				{
					throw new InvalidOperationException("unsupported coordinate system");
				}
				ECCurve eccurve = this.outer.CloneCurve();
				if (eccurve == this.outer)
				{
					throw new InvalidOperationException("implementation returned current curve");
				}
				eccurve.m_coord = this.coord;
				eccurve.m_endomorphism = this.endomorphism;
				eccurve.m_multiplier = this.multiplier;
				return eccurve;
			}

			// Token: 0x04000914 RID: 2324
			protected ECCurve outer;

			// Token: 0x04000915 RID: 2325
			protected int coord;

			// Token: 0x04000916 RID: 2326
			protected ECEndomorphism endomorphism;

			// Token: 0x04000917 RID: 2327
			protected ECMultiplier multiplier;
		}
	}
}
