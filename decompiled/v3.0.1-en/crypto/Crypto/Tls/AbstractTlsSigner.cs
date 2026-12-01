using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000161 RID: 353
	public abstract class AbstractTlsSigner : TlsSigner
	{
		// Token: 0x060006F7 RID: 1783 RVA: 0x00028364 File Offset: 0x00026564
		public virtual void Init(TlsContext context)
		{
			this.mContext = context;
		}

		// Token: 0x060006F8 RID: 1784
		public abstract ISigner CreateVerifyer(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter publicKey);

		// Token: 0x060006F9 RID: 1785
		public abstract bool IsValidPublicKey(AsymmetricKeyParameter publicKey);

		// Token: 0x04000641 RID: 1601
		protected TlsContext mContext;
	}
}
