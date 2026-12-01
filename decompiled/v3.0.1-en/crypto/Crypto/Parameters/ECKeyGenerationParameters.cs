using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x02000141 RID: 321
	public class ECKeyGenerationParameters : KeyGenerationParameters
	{
		// Token: 0x06000639 RID: 1593 RVA: 0x0002645C File Offset: 0x0002465C
		public ECKeyGenerationParameters(ECDomainParameters domainParameters, SecureRandom random) : base(random, domainParameters.N.BitLength)
		{
			this.domainParams = domainParameters;
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600063A RID: 1594 RVA: 0x00026478 File Offset: 0x00024678
		public ECDomainParameters DomainParameters
		{
			get
			{
				return this.domainParams;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x00026480 File Offset: 0x00024680
		public DerObjectIdentifier PublicKeyParamSet
		{
			get
			{
				return this.publicKeyParamSet;
			}
		}

		// Token: 0x040005EB RID: 1515
		private readonly ECDomainParameters domainParams;

		// Token: 0x040005EC RID: 1516
		private readonly DerObjectIdentifier publicKeyParamSet;
	}
}
