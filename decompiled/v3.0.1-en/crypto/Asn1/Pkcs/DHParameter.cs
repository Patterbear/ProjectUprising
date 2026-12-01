using System;
using System.Collections;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x02000078 RID: 120
	public class DHParameter : Asn1Encodable
	{
		// Token: 0x0600018F RID: 399 RVA: 0x00007BB0 File Offset: 0x00005DB0
		public DHParameter(Asn1Sequence seq)
		{
			IEnumerator enumerator = seq.GetEnumerator();
			enumerator.MoveNext();
			this.p = (DerInteger)enumerator.Current;
			enumerator.MoveNext();
			this.g = (DerInteger)enumerator.Current;
			if (enumerator.MoveNext())
			{
				this.l = (DerInteger)enumerator.Current;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000190 RID: 400 RVA: 0x00007C18 File Offset: 0x00005E18
		public BigInteger P
		{
			get
			{
				return this.p.PositiveValue;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00007C28 File Offset: 0x00005E28
		public BigInteger G
		{
			get
			{
				return this.g.PositiveValue;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000192 RID: 402 RVA: 0x00007C38 File Offset: 0x00005E38
		public BigInteger L
		{
			get
			{
				return (this.l != null) ? this.l.PositiveValue : null;
			}
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00007C58 File Offset: 0x00005E58
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[]
			{
				this.p,
				this.g
			});
			if (this.l != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					this.l
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x040001D0 RID: 464
		internal DerInteger p;

		// Token: 0x040001D1 RID: 465
		internal DerInteger g;

		// Token: 0x040001D2 RID: 466
		internal DerInteger l;
	}
}
