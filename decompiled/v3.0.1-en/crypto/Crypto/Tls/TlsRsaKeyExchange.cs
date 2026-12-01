using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x020001A2 RID: 418
	public class TlsRsaKeyExchange : AbstractTlsKeyExchange
	{
		// Token: 0x060008BF RID: 2239 RVA: 0x0002FC20 File Offset: 0x0002DE20
		public TlsRsaKeyExchange(IList supportedSignatureAlgorithms) : base(1, supportedSignatureAlgorithms)
		{
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x0002FC40 File Offset: 0x0002DE40
		public override void SkipServerCredentials()
		{
			throw new TlsFatalAlert(10);
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x0002FC4C File Offset: 0x0002DE4C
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
				this.serverPublicKey = PublicKeyFactory.CreateKey(subjectPublicKeyInfo);
			}
			catch (Exception alertCause)
			{
				throw new TlsFatalAlert(43, alertCause);
			}
			if (this.serverPublicKey.IsPrivate)
			{
				throw new TlsFatalAlert(80);
			}
			this.rsaServerPublicKey = this.ValidateRsaPublicKey((RsaKeyParameters)this.serverPublicKey);
			TlsUtilities.ValidateKeyUsage(certificateAt, 32);
			base.ProcessServerCertificate(serverCertificate);
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x0002FCEC File Offset: 0x0002DEEC
		public override void ValidateCertificateRequest(CertificateRequest certificateRequest)
		{
			foreach (byte b in certificateRequest.CertificateTypes)
			{
				if (b != 1 && b != 2 && b != 64)
				{
					throw new TlsFatalAlert(47);
				}
			}
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x0002FD40 File Offset: 0x0002DF40
		public override void ProcessClientCredentials(TlsCredentials clientCredentials)
		{
			if (!(clientCredentials is TlsSignerCredentials))
			{
				throw new TlsFatalAlert(80);
			}
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x0002FD58 File Offset: 0x0002DF58
		public override void GenerateClientKeyExchange(Stream output)
		{
			this.premasterSecret = TlsRsaUtilities.GenerateEncryptedPreMasterSecret(this.context, this.rsaServerPublicKey, output);
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x0002FD74 File Offset: 0x0002DF74
		public override byte[] GeneratePremasterSecret()
		{
			if (this.premasterSecret == null)
			{
				throw new TlsFatalAlert(80);
			}
			byte[] result = this.premasterSecret;
			this.premasterSecret = null;
			return result;
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x0002FDA4 File Offset: 0x0002DFA4
		protected virtual RsaKeyParameters ValidateRsaPublicKey(RsaKeyParameters key)
		{
			if (!key.Exponent.IsProbablePrime(2))
			{
				throw new TlsFatalAlert(47);
			}
			return key;
		}

		// Token: 0x04000865 RID: 2149
		protected AsymmetricKeyParameter serverPublicKey = null;

		// Token: 0x04000866 RID: 2150
		protected RsaKeyParameters rsaServerPublicKey = null;

		// Token: 0x04000867 RID: 2151
		protected TlsEncryptionCredentials serverCredentials = null;

		// Token: 0x04000868 RID: 2152
		protected byte[] premasterSecret;
	}
}
