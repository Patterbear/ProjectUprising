using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Asn1.X9
{
	// Token: 0x020000E1 RID: 225
	public class X9FieldID : Asn1Encodable
	{
		// Token: 0x0600031C RID: 796 RVA: 0x0000F2C4 File Offset: 0x0000D4C4
		public X9FieldID(BigInteger primeP)
		{
			this.id = X9ObjectIdentifiers.PrimeField;
			this.parameters = new DerInteger(primeP);
		}

		// Token: 0x0600031D RID: 797 RVA: 0x0000F2E4 File Offset: 0x0000D4E4
		public X9FieldID(int m, int k1) : this(m, k1, 0, 0)
		{
		}

		// Token: 0x0600031E RID: 798 RVA: 0x0000F2F0 File Offset: 0x0000D4F0
		public X9FieldID(int m, int k1, int k2, int k3)
		{
			this.id = X9ObjectIdentifiers.CharacteristicTwoField;
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[]
			{
				new DerInteger(m)
			});
			if (k2 == 0)
			{
				if (k3 != 0)
				{
					throw new ArgumentException("inconsistent k values");
				}
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					X9ObjectIdentifiers.TPBasis,
					new DerInteger(k1)
				});
			}
			else
			{
				if (k2 <= k1 || k3 <= k2)
				{
					throw new ArgumentException("inconsistent k values");
				}
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					X9ObjectIdentifiers.PPBasis,
					new DerSequence(new Asn1Encodable[]
					{
						new DerInteger(k1),
						new DerInteger(k2),
						new DerInteger(k3)
					})
				});
			}
			this.parameters = new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0600031F RID: 799 RVA: 0x0000F3C4 File Offset: 0x0000D5C4
		internal X9FieldID(Asn1Sequence seq)
		{
			this.id = (DerObjectIdentifier)seq[0];
			this.parameters = (Asn1Object)seq[1];
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000320 RID: 800 RVA: 0x0000F3F0 File Offset: 0x0000D5F0
		public DerObjectIdentifier Identifier
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000321 RID: 801 RVA: 0x0000F3F8 File Offset: 0x0000D5F8
		public Asn1Object Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x06000322 RID: 802 RVA: 0x0000F400 File Offset: 0x0000D600
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[]
			{
				this.id,
				this.parameters
			});
		}

		// Token: 0x040003C1 RID: 961
		private readonly DerObjectIdentifier id;

		// Token: 0x040003C2 RID: 962
		private readonly Asn1Object parameters;
	}
}
