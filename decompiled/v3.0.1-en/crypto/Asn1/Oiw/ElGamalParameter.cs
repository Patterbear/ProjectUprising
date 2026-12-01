using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Asn1.Oiw
{
	// Token: 0x02000075 RID: 117
	public class ElGamalParameter : Asn1Encodable
	{
		// Token: 0x06000187 RID: 391 RVA: 0x00007998 File Offset: 0x00005B98
		public ElGamalParameter(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("Wrong number of elements in sequence", "seq");
			}
			this.p = DerInteger.GetInstance(seq[0]);
			this.g = DerInteger.GetInstance(seq[1]);
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000188 RID: 392 RVA: 0x000079EC File Offset: 0x00005BEC
		public BigInteger P
		{
			get
			{
				return this.p.PositiveValue;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000189 RID: 393 RVA: 0x000079FC File Offset: 0x00005BFC
		public BigInteger G
		{
			get
			{
				return this.g.PositiveValue;
			}
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00007A0C File Offset: 0x00005C0C
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[]
			{
				this.p,
				this.g
			});
		}

		// Token: 0x040001C0 RID: 448
		internal DerInteger p;

		// Token: 0x040001C1 RID: 449
		internal DerInteger g;
	}
}
