using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000196 RID: 406
	public class TlsECDsaSigner : TlsDsaSigner
	{
		// Token: 0x06000855 RID: 2133 RVA: 0x0002E424 File Offset: 0x0002C624
		public override bool IsValidPublicKey(AsymmetricKeyParameter publicKey)
		{
			return publicKey is ECPublicKeyParameters;
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x0002E430 File Offset: 0x0002C630
		protected override IDsa CreateDsaImpl(byte hashAlgorithm)
		{
			return new ECDsaSigner(new HMacDsaKCalculator(TlsUtilities.CreateHash(hashAlgorithm)));
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000857 RID: 2135 RVA: 0x0002E444 File Offset: 0x0002C644
		protected override byte SignatureAlgorithm
		{
			get
			{
				return 3;
			}
		}
	}
}
