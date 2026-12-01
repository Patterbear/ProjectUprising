using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000195 RID: 405
	public class TlsECDHKeyExchange : AbstractTlsKeyExchange
	{
		// Token: 0x0600084B RID: 2123 RVA: 0x0002E134 File Offset: 0x0002C334
		public TlsECDHKeyExchange(int keyExchange, IList supportedSignatureAlgorithms, int[] namedCurves, byte[] clientECPointFormats, byte[] serverECPointFormats) : base(keyExchange, supportedSignatureAlgorithms)
		{
			switch (keyExchange)
			{
			case 16:
			case 18:
				this.mTlsSigner = null;
				break;
			case 17:
				this.mTlsSigner = new TlsECDsaSigner();
				break;
			case 19:
				this.mTlsSigner = new TlsRsaSigner();
				break;
			default:
				throw new InvalidOperationException("unsupported key exchange algorithm");
			}
			this.mNamedCurves = namedCurves;
			this.mClientECPointFormats = clientECPointFormats;
			this.mServerECPointFormats = serverECPointFormats;
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x0002E1B8 File Offset: 0x0002C3B8
		public override void Init(TlsContext context)
		{
			base.Init(context);
			if (this.mTlsSigner != null)
			{
				this.mTlsSigner.Init(context);
			}
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x0002E1D8 File Offset: 0x0002C3D8
		public override void SkipServerCredentials()
		{
			throw new TlsFatalAlert(10);
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x0002E1E4 File Offset: 0x0002C3E4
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
					this.mECAgreePublicKey = TlsEccUtilities.ValidateECPublicKey((ECPublicKeyParameters)this.mServerPublicKey);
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

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x0600084F RID: 2127 RVA: 0x0002E2C0 File Offset: 0x0002C4C0
		public override bool RequiresServerKeyExchange
		{
			get
			{
				switch (this.mKeyExchange)
				{
				case 17:
				case 19:
				case 20:
					return true;
				}
				return false;
			}
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x0002E2F8 File Offset: 0x0002C4F8
		public override void ValidateCertificateRequest(CertificateRequest certificateRequest)
		{
			foreach (byte b in certificateRequest.CertificateTypes)
			{
				switch (b)
				{
				case 64:
				case 65:
				case 66:
					break;
				default:
					if (b != 1 && b != 2)
					{
						throw new TlsFatalAlert(47);
					}
					break;
				}
			}
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x0002E35C File Offset: 0x0002C55C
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

		// Token: 0x06000852 RID: 2130 RVA: 0x0002E394 File Offset: 0x0002C594
		public override void GenerateClientKeyExchange(Stream output)
		{
			if (this.mAgreementCredentials == null)
			{
				this.mECAgreePrivateKey = TlsEccUtilities.GenerateEphemeralClientKeyExchange(this.context.SecureRandom, this.mServerECPointFormats, this.mECAgreePublicKey.Parameters, output);
			}
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x0002E3CC File Offset: 0x0002C5CC
		public override byte[] GeneratePremasterSecret()
		{
			if (this.mAgreementCredentials != null)
			{
				return this.mAgreementCredentials.GenerateAgreement(this.mECAgreePublicKey);
			}
			if (this.mECAgreePrivateKey != null)
			{
				return TlsEccUtilities.CalculateECDHBasicAgreement(this.mECAgreePublicKey, this.mECAgreePrivateKey);
			}
			throw new TlsFatalAlert(80);
		}

		// Token: 0x04000828 RID: 2088
		protected TlsSigner mTlsSigner;

		// Token: 0x04000829 RID: 2089
		protected int[] mNamedCurves;

		// Token: 0x0400082A RID: 2090
		protected byte[] mClientECPointFormats;

		// Token: 0x0400082B RID: 2091
		protected byte[] mServerECPointFormats;

		// Token: 0x0400082C RID: 2092
		protected AsymmetricKeyParameter mServerPublicKey;

		// Token: 0x0400082D RID: 2093
		protected TlsAgreementCredentials mAgreementCredentials;

		// Token: 0x0400082E RID: 2094
		protected ECPrivateKeyParameters mECAgreePrivateKey;

		// Token: 0x0400082F RID: 2095
		protected ECPublicKeyParameters mECAgreePublicKey;
	}
}
