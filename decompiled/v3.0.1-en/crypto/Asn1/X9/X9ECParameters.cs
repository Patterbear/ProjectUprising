using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Math.Field;

namespace Org.BouncyCastle.Asn1.X9
{
	// Token: 0x020000DD RID: 221
	public class X9ECParameters : Asn1Encodable
	{
		// Token: 0x06000307 RID: 775 RVA: 0x0000EED4 File Offset: 0x0000D0D4
		public X9ECParameters(Asn1Sequence seq)
		{
			if (!(seq[0] is DerInteger) || !((DerInteger)seq[0]).Value.Equals(BigInteger.One))
			{
				throw new ArgumentException("bad version in X9ECParameters");
			}
			X9Curve x9Curve;
			if (seq[2] is X9Curve)
			{
				x9Curve = (X9Curve)seq[2];
			}
			else
			{
				x9Curve = new X9Curve(new X9FieldID((Asn1Sequence)seq[1]), (Asn1Sequence)seq[2]);
			}
			this.curve = x9Curve.Curve;
			if (seq[3] is X9ECPoint)
			{
				this.g = ((X9ECPoint)seq[3]).Point;
			}
			else
			{
				this.g = new X9ECPoint(this.curve, (Asn1OctetString)seq[3]).Point;
			}
			this.n = ((DerInteger)seq[4]).Value;
			this.seed = x9Curve.GetSeed();
			if (seq.Count == 6)
			{
				this.h = ((DerInteger)seq[5]).Value;
			}
		}

		// Token: 0x06000308 RID: 776 RVA: 0x0000F00C File Offset: 0x0000D20C
		public X9ECParameters(ECCurve curve, ECPoint g, BigInteger n, BigInteger h) : this(curve, g, n, h, null)
		{
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0000F01C File Offset: 0x0000D21C
		public X9ECParameters(ECCurve curve, ECPoint g, BigInteger n, BigInteger h, byte[] seed)
		{
			this.curve = curve;
			this.g = g.Normalize();
			this.n = n;
			this.h = h;
			this.seed = seed;
			if (ECAlgorithms.IsFpCurve(curve))
			{
				this.fieldID = new X9FieldID(curve.Field.Characteristic);
			}
			else
			{
				if (!ECAlgorithms.IsF2mCurve(curve))
				{
					throw new ArgumentException("'curve' is of an unsupported type");
				}
				IPolynomialExtensionField polynomialExtensionField = (IPolynomialExtensionField)curve.Field;
				int[] exponentsPresent = polynomialExtensionField.MinimalPolynomial.GetExponentsPresent();
				if (exponentsPresent.Length == 3)
				{
					this.fieldID = new X9FieldID(exponentsPresent[2], exponentsPresent[1]);
				}
				else
				{
					if (exponentsPresent.Length != 5)
					{
						throw new ArgumentException("Only trinomial and pentomial curves are supported");
					}
					this.fieldID = new X9FieldID(exponentsPresent[4], exponentsPresent[1], exponentsPresent[2], exponentsPresent[3]);
				}
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600030A RID: 778 RVA: 0x0000F104 File Offset: 0x0000D304
		public ECCurve Curve
		{
			get
			{
				return this.curve;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600030B RID: 779 RVA: 0x0000F10C File Offset: 0x0000D30C
		public ECPoint G
		{
			get
			{
				return this.g;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600030C RID: 780 RVA: 0x0000F114 File Offset: 0x0000D314
		public BigInteger N
		{
			get
			{
				return this.n;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600030D RID: 781 RVA: 0x0000F11C File Offset: 0x0000D31C
		public BigInteger H
		{
			get
			{
				if (this.h == null)
				{
					return BigInteger.One;
				}
				return this.h;
			}
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0000F138 File Offset: 0x0000D338
		public byte[] GetSeed()
		{
			return this.seed;
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0000F140 File Offset: 0x0000D340
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[]
			{
				new DerInteger(1),
				this.fieldID,
				new X9Curve(this.curve, this.seed),
				new X9ECPoint(this.g),
				new DerInteger(this.n)
			});
			if (this.h != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerInteger(this.h)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x040003B8 RID: 952
		private X9FieldID fieldID;

		// Token: 0x040003B9 RID: 953
		private ECCurve curve;

		// Token: 0x040003BA RID: 954
		private ECPoint g;

		// Token: 0x040003BB RID: 955
		private BigInteger n;

		// Token: 0x040003BC RID: 956
		private BigInteger h;

		// Token: 0x040003BD RID: 957
		private byte[] seed;
	}
}
