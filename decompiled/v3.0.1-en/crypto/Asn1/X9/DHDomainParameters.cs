using System;
using System.Collections;

namespace Org.BouncyCastle.Asn1.X9
{
	// Token: 0x020000BF RID: 191
	public class DHDomainParameters : Asn1Encodable
	{
		// Token: 0x060002A1 RID: 673 RVA: 0x0000D9CC File Offset: 0x0000BBCC
		private DHDomainParameters(Asn1Sequence seq)
		{
			if (seq.Count < 3 || seq.Count > 5)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			IEnumerator enumerator = seq.GetEnumerator();
			this.p = DerInteger.GetInstance(DHDomainParameters.GetNext(enumerator));
			this.g = DerInteger.GetInstance(DHDomainParameters.GetNext(enumerator));
			this.q = DerInteger.GetInstance(DHDomainParameters.GetNext(enumerator));
			Asn1Encodable next = DHDomainParameters.GetNext(enumerator);
			if (next != null && next is DerInteger)
			{
				this.j = DerInteger.GetInstance(next);
				next = DHDomainParameters.GetNext(enumerator);
			}
			if (next != null)
			{
				this.validationParms = DHValidationParms.GetInstance(next.ToAsn1Object());
			}
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0000DA94 File Offset: 0x0000BC94
		public static DHDomainParameters GetInstance(object obj)
		{
			if (obj == null || obj is DHDomainParameters)
			{
				return (DHDomainParameters)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new DHDomainParameters((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid DHDomainParameters: " + obj.GetType().FullName, "obj");
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000DAF0 File Offset: 0x0000BCF0
		private static Asn1Encodable GetNext(IEnumerator e)
		{
			return (!e.MoveNext()) ? null : ((Asn1Encodable)e.Current);
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x0000DB10 File Offset: 0x0000BD10
		public DerInteger P
		{
			get
			{
				return this.p;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x0000DB18 File Offset: 0x0000BD18
		public DerInteger G
		{
			get
			{
				return this.g;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x0000DB20 File Offset: 0x0000BD20
		public DerInteger Q
		{
			get
			{
				return this.q;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x0000DB28 File Offset: 0x0000BD28
		public DerInteger J
		{
			get
			{
				return this.j;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x0000DB30 File Offset: 0x0000BD30
		public DHValidationParms ValidationParms
		{
			get
			{
				return this.validationParms;
			}
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0000DB38 File Offset: 0x0000BD38
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[]
			{
				this.p,
				this.g,
				this.q
			});
			if (this.j != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					this.j
				});
			}
			if (this.validationParms != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					this.validationParms
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000392 RID: 914
		private readonly DerInteger p;

		// Token: 0x04000393 RID: 915
		private readonly DerInteger g;

		// Token: 0x04000394 RID: 916
		private readonly DerInteger q;

		// Token: 0x04000395 RID: 917
		private readonly DerInteger j;

		// Token: 0x04000396 RID: 918
		private readonly DHValidationParms validationParms;
	}
}
