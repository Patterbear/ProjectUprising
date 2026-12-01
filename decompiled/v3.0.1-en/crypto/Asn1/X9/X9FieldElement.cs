using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;

namespace Org.BouncyCastle.Asn1.X9
{
	// Token: 0x020000E0 RID: 224
	public class X9FieldElement : Asn1Encodable
	{
		// Token: 0x06000317 RID: 791 RVA: 0x0000F23C File Offset: 0x0000D43C
		public X9FieldElement(ECFieldElement f)
		{
			this.f = f;
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0000F24C File Offset: 0x0000D44C
		public X9FieldElement(BigInteger p, Asn1OctetString s) : this(new FpFieldElement(p, new BigInteger(1, s.GetOctets())))
		{
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0000F268 File Offset: 0x0000D468
		public X9FieldElement(int m, int k1, int k2, int k3, Asn1OctetString s) : this(new F2mFieldElement(m, k1, k2, k3, new BigInteger(1, s.GetOctets())))
		{
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600031A RID: 794 RVA: 0x0000F288 File Offset: 0x0000D488
		public ECFieldElement Value
		{
			get
			{
				return this.f;
			}
		}

		// Token: 0x0600031B RID: 795 RVA: 0x0000F290 File Offset: 0x0000D490
		public override Asn1Object ToAsn1Object()
		{
			int byteLength = X9IntegerConverter.GetByteLength(this.f);
			byte[] str = X9IntegerConverter.IntegerToBytes(this.f.ToBigInteger(), byteLength);
			return new DerOctetString(str);
		}

		// Token: 0x040003C0 RID: 960
		private ECFieldElement f;
	}
}
