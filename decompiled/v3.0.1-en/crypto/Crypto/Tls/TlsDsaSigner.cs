using System;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Signers;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000191 RID: 401
	public abstract class TlsDsaSigner : AbstractTlsSigner
	{
		// Token: 0x06000821 RID: 2081 RVA: 0x0002D4E8 File Offset: 0x0002B6E8
		public override ISigner CreateVerifyer(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter publicKey)
		{
			return this.MakeSigner(algorithm, false, false, publicKey);
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x0002D4F4 File Offset: 0x0002B6F4
		protected virtual ICipherParameters MakeInitParameters(bool forSigning, ICipherParameters cp)
		{
			return cp;
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x0002D4F8 File Offset: 0x0002B6F8
		protected virtual ISigner MakeSigner(SignatureAndHashAlgorithm algorithm, bool raw, bool forSigning, ICipherParameters cp)
		{
			if (algorithm != null != TlsUtilities.IsTlsV12(this.mContext))
			{
				throw new InvalidOperationException();
			}
			if (algorithm != null && (algorithm.Hash != 2 || algorithm.Signature != this.SignatureAlgorithm))
			{
				throw new InvalidOperationException();
			}
			byte hashAlgorithm = (algorithm != null) ? algorithm.Hash : 2;
			IDigest digest2;
			if (raw)
			{
				IDigest digest = new NullDigest();
				digest2 = digest;
			}
			else
			{
				digest2 = TlsUtilities.CreateHash(hashAlgorithm);
			}
			IDigest digest3 = digest2;
			ISigner signer = new DsaDigestSigner(this.CreateDsaImpl(hashAlgorithm), digest3);
			signer.Init(forSigning, this.MakeInitParameters(forSigning, cp));
			return signer;
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000824 RID: 2084
		protected abstract byte SignatureAlgorithm { get; }

		// Token: 0x06000825 RID: 2085
		protected abstract IDsa CreateDsaImpl(byte hashAlgorithm);
	}
}
