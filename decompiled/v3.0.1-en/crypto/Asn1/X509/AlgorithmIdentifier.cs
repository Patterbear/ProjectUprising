using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x020000B0 RID: 176
	public class AlgorithmIdentifier : Asn1Encodable
	{
		// Token: 0x0600024A RID: 586 RVA: 0x0000B958 File Offset: 0x00009B58
		public AlgorithmIdentifier(DerObjectIdentifier objectID)
		{
			this.objectID = objectID;
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000B968 File Offset: 0x00009B68
		public AlgorithmIdentifier(string objectID)
		{
			this.objectID = new DerObjectIdentifier(objectID);
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000B97C File Offset: 0x00009B7C
		public AlgorithmIdentifier(DerObjectIdentifier objectID, Asn1Encodable parameters)
		{
			this.objectID = objectID;
			this.parameters = parameters;
			this.parametersDefined = true;
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000B99C File Offset: 0x00009B9C
		internal AlgorithmIdentifier(Asn1Sequence seq)
		{
			if (seq.Count < 1 || seq.Count > 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count);
			}
			this.objectID = DerObjectIdentifier.GetInstance(seq[0]);
			this.parametersDefined = (seq.Count == 2);
			if (this.parametersDefined)
			{
				this.parameters = seq[1];
			}
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000BA1C File Offset: 0x00009C1C
		public static AlgorithmIdentifier GetInstance(object obj)
		{
			if (obj == null || obj is AlgorithmIdentifier)
			{
				return (AlgorithmIdentifier)obj;
			}
			if (obj is DerObjectIdentifier)
			{
				return new AlgorithmIdentifier((DerObjectIdentifier)obj);
			}
			if (obj is string)
			{
				return new AlgorithmIdentifier((string)obj);
			}
			return new AlgorithmIdentifier(Asn1Sequence.GetInstance(obj));
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600024F RID: 591 RVA: 0x0000BA7C File Offset: 0x00009C7C
		public virtual DerObjectIdentifier ObjectID
		{
			get
			{
				return this.objectID;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000250 RID: 592 RVA: 0x0000BA84 File Offset: 0x00009C84
		public Asn1Encodable Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000BA8C File Offset: 0x00009C8C
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[]
			{
				this.objectID
			});
			if (this.parametersDefined)
			{
				if (this.parameters != null)
				{
					asn1EncodableVector.Add(new Asn1Encodable[]
					{
						this.parameters
					});
				}
				else
				{
					asn1EncodableVector.Add(new Asn1Encodable[]
					{
						DerNull.Instance
					});
				}
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000308 RID: 776
		private readonly DerObjectIdentifier objectID;

		// Token: 0x04000309 RID: 777
		private readonly Asn1Encodable parameters;

		// Token: 0x0400030A RID: 778
		private readonly bool parametersDefined;
	}
}
