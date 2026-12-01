using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200018F RID: 399
	public class TlsDHKeyExchange : AbstractTlsKeyExchange
	{
		// Token: 0x0600080E RID: 2062 RVA: 0x0002CFD8 File Offset: 0x0002B1D8
		public TlsDHKeyExchange(int keyExchange, IList supportedSignatureAlgorithms, DHParameters dhParameters) : base(keyExchange, supportedSignatureAlgorithms)
		{
			switch (keyExchange)
			{
			case 3:
				this.mTlsSigner = new TlsDssSigner();
				goto IL_6A;
			case 5:
				this.mTlsSigner = new TlsRsaSigner();
				goto IL_6A;
			case 7:
			case 9:
				this.mTlsSigner = null;
				goto IL_6A;
			}
			throw new InvalidOperationException("unsupported key exchange algorithm");
			IL_6A:
			this.mDHParameters = dhParameters;
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x0002D058 File Offset: 0x0002B258
		public override void Init(TlsContext context)
		{
			base.Init(context);
			if (this.mTlsSigner != null)
			{
				this.mTlsSigner.Init(context);
			}
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x0002D078 File Offset: 0x0002B278
		public override void SkipServerCredentials()
		{
			throw new TlsFatalAlert(10);
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x0002D084 File Offset: 0x0002B284
		public override void ProcessServerCertificate(Certificate serverCertificate)
		{
			if (serverCertificate.IsEmpty)
			{
				throw new TlsFatalAlert(42);
			}
			X509CertificateStructure certificateAt = serverCertificate.GetCertificateAt(0);
			SubjectPublicKeyInfo subjectPublicKeyInfo = certificateAt.SubjectPublicKeyInfo;
			try
			{
				this.mServerPublicKey = PublicKeyFactory.CreateKey(subjectPublicKeyInfo);
			}
			catch (Exception alertCause)
			{
				throw new TlsFatalAlert(43, alertCause);
			}
			if (this.mTlsSigner == null)
			{
				try
				{
					this.mDHAgreeServerPublicKey = TlsDHUtilities.ValidateDHPublicKey((DHPublicKeyParameters)this.mServerPublicKey);
				}
				catch (InvalidCastException alertCause2)
				{
					throw new TlsFatalAlert(46, alertCause2);
				}
				TlsUtilities.ValidateKeyUsage(certificateAt, 8);
			}
			else
			{
				if (!this.mTlsSigner.IsValidPublicKey(this.mServerPublicKey))
				{
					throw new TlsFatalAlert(46);
				}
				TlsUtilities.ValidateKeyUsage(certificateAt, 128);
			}
			base.ProcessServerCertificate(serverCertificate);
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000812 RID: 2066 RVA: 0x0002D160 File Offset: 0x0002B360
		public override bool RequiresServerKeyExchange
		{
			get
			{
				int mKeyExchange = this.mKeyExchange;
				switch (mKeyExchange)
				{
				case 3:
				case 5:
					break;
				default:
					if (mKeyExchange != 11)
					{
						return false;
					}
					break;
				}
				return true;
			}
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x0002D198 File Offset: 0x0002B398
		public override void ValidateCertificateRequest(CertificateRequest certificateRequest)
		{
			foreach (byte b in certificateRequest.CertificateTypes)
			{
				switch (b)
				{
				case 1:
				case 2:
				case 3:
				case 4:
					break;
				default:
					if (b != 64)
					{
						throw new TlsFatalAlert(47);
					}
					break;
				}
			}
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x0002D1F8 File Offset: 0x0002B3F8
		public override void ProcessClientCredentials(TlsCredentials clientCredentials)
		{
			if (clientCredentials is TlsAgreementCredentials)
			{
				this.mAgreementCredentials = (TlsAgreementCredentials)clientCredentials;
			}
			else if (!(clientCredentials is TlsSignerCredentials))
			{
				throw new TlsFatalAlert(80);
			}
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x0002D230 File Offset: 0x0002B430
		public override void GenerateClientKeyExchange(Stream output)
		{
			if (this.mAgreementCredentials == null)
			{
				this.mDHAgreeClientPrivateKey = TlsDHUtilities.GenerateEphemeralClientKeyExchange(this.context.SecureRandom, this.mDHAgreeServerPublicKey.Parameters, output);
			}
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x0002D260 File Offset: 0x0002B460
		public override byte[] GeneratePremasterSecret()
		{
			if (this.mAgreementCredentials != null)
			{
				return this.mAgreementCredentials.GenerateAgreement(this.mDHAgreeServerPublicKey);
			}
			if (this.mDHAgreeServerPrivateKey != null)
			{
				return TlsDHUtilities.CalculateDHBasicAgreement(this.mDHAgreeClientPublicKey, this.mDHAgreeServerPrivateKey);
			}
			if (this.mDHAgreeClientPrivateKey != null)
			{
				return TlsDHUtilities.CalculateDHBasicAgreement(this.mDHAgreeServerPublicKey, this.mDHAgreeClientPrivateKey);
			}
			throw new TlsFatalAlert(80);
		}

		// Token: 0x04000813 RID: 2067
		protected TlsSigner mTlsSigner;

		// Token: 0x04000814 RID: 2068
		protected DHParameters mDHParameters;

		// Token: 0x04000815 RID: 2069
		protected AsymmetricKeyParameter mServerPublicKey;

		// Token: 0x04000816 RID: 2070
		protected DHPublicKeyParameters mDHAgreeServerPublicKey;

		// Token: 0x04000817 RID: 2071
		protected TlsAgreementCredentials mAgreementCredentials;

		// Token: 0x04000818 RID: 2072
		protected DHPrivateKeyParameters mDHAgreeClientPrivateKey;

		// Token: 0x04000819 RID: 2073
		protected DHPrivateKeyParameters mDHAgreeServerPrivateKey;

		// Token: 0x0400081A RID: 2074
		protected DHPublicKeyParameters mDHAgreeClientPublicKey;
	}
}
