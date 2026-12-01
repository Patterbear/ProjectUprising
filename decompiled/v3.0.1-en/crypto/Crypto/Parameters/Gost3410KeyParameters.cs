using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.CryptoPro;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x02000148 RID: 328
	public abstract class Gost3410KeyParameters : AsymmetricKeyParameter
	{
		// Token: 0x0600065F RID: 1631 RVA: 0x000269F0 File Offset: 0x00024BF0
		protected Gost3410KeyParameters(bool isPrivate, DerObjectIdentifier publicKeyParamSet) : base(isPrivate)
		{
			this.parameters = Gost3410KeyParameters.LookupParameters(publicKeyParamSet);
			this.publicKeyParamSet = publicKeyParamSet;
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x00026A0C File Offset: 0x00024C0C
		public Gost3410Parameters Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x00026A14 File Offset: 0x00024C14
		private static Gost3410Parameters LookupParameters(DerObjectIdentifier publicKeyParamSet)
		{
			if (publicKeyParamSet == null)
			{
				throw new ArgumentNullException("publicKeyParamSet");
			}
			Gost3410ParamSetParameters byOid = Gost3410NamedParameters.GetByOid(publicKeyParamSet);
			if (byOid == null)
			{
				throw new ArgumentException("OID is not a valid CryptoPro public key parameter set", "publicKeyParamSet");
			}
			return new Gost3410Parameters(byOid.P, byOid.Q, byOid.A);
		}

		// Token: 0x040005F8 RID: 1528
		private readonly Gost3410Parameters parameters;

		// Token: 0x040005F9 RID: 1529
		private readonly DerObjectIdentifier publicKeyParamSet;
	}
}
