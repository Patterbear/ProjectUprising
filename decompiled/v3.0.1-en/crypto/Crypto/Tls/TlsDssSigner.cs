using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000192 RID: 402
	public class TlsDssSigner : TlsDsaSigner
	{
		// Token: 0x06000827 RID: 2087 RVA: 0x0002D5A0 File Offset: 0x0002B7A0
		public override bool IsValidPublicKey(AsymmetricKeyParameter publicKey)
		{
			return publicKey is DsaPublicKeyParameters;
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x0002D5AC File Offset: 0x0002B7AC
		protected override IDsa CreateDsaImpl(byte hashAlgorithm)
		{
			return new DsaSigner(new HMacDsaKCalculator(TlsUtilities.CreateHash(hashAlgorithm)));
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000829 RID: 2089 RVA: 0x0002D5C0 File Offset: 0x0002B7C0
		protected override byte SignatureAlgorithm
		{
			get
			{
				return 2;
			}
		}
	}
}
