using System;
using System.Collections;
using System.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200015F RID: 351
	public abstract class AbstractTlsKeyExchange : TlsKeyExchange
	{
		// Token: 0x060006E2 RID: 1762 RVA: 0x000281C8 File Offset: 0x000263C8
		protected AbstractTlsKeyExchange(int keyExchange, IList supportedSignatureAlgorithms)
		{
			this.mKeyExchange = keyExchange;
			this.mSupportedSignatureAlgorithms = supportedSignatureAlgorithms;
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x000281E0 File Offset: 0x000263E0
		public virtual void Init(TlsContext context)
		{
			this.context = context;
			ProtocolVersion clientVersion = context.ClientVersion;
			if (TlsUtilities.IsSignatureAlgorithmsExtensionAllowed(clientVersion))
			{
				if (this.mSupportedSignatureAlgorithms == null)
				{
					switch (this.mKeyExchange)
					{
					case 1:
					case 5:
					case 9:
					case 15:
					case 18:
					case 19:
					case 23:
						this.mSupportedSignatureAlgorithms = TlsUtilities.GetDefaultRsaSignatureAlgorithms();
						goto IL_D8;
					case 3:
					case 7:
					case 22:
						this.mSupportedSignatureAlgorithms = TlsUtilities.GetDefaultDssSignatureAlgorithms();
						goto IL_D8;
					case 13:
					case 14:
					case 21:
					case 24:
						goto IL_D8;
					case 16:
					case 17:
						this.mSupportedSignatureAlgorithms = TlsUtilities.GetDefaultECDsaSignatureAlgorithms();
						goto IL_D8;
					}
					throw new InvalidOperationException("unsupported key exchange algorithm");
				}
				IL_D8:;
			}
			else if (this.mSupportedSignatureAlgorithms != null)
			{
				throw new InvalidOperationException("supported_signature_algorithms not allowed for " + clientVersion);
			}
		}

		// Token: 0x060006E4 RID: 1764
		public abstract void SkipServerCredentials();

		// Token: 0x060006E5 RID: 1765 RVA: 0x000282E8 File Offset: 0x000264E8
		public virtual void ProcessServerCertificate(Certificate serverCertificate)
		{
			if (this.mSupportedSignatureAlgorithms == null)
			{
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060006E6 RID: 1766 RVA: 0x000282FC File Offset: 0x000264FC
		public virtual bool RequiresServerKeyExchange
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x00028300 File Offset: 0x00026500
		public virtual void SkipServerKeyExchange()
		{
			if (this.RequiresServerKeyExchange)
			{
				throw new TlsFatalAlert(10);
			}
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x00028318 File Offset: 0x00026518
		public virtual void ProcessServerKeyExchange(Stream input)
		{
			if (!this.RequiresServerKeyExchange)
			{
				throw new TlsFatalAlert(10);
			}
		}

		// Token: 0x060006E9 RID: 1769
		public abstract void ValidateCertificateRequest(CertificateRequest certificateRequest);

		// Token: 0x060006EA RID: 1770 RVA: 0x00028330 File Offset: 0x00026530
		public virtual void SkipClientCredentials()
		{
		}

		// Token: 0x060006EB RID: 1771
		public abstract void ProcessClientCredentials(TlsCredentials clientCredentials);

		// Token: 0x060006EC RID: 1772
		public abstract void GenerateClientKeyExchange(Stream output);

		// Token: 0x060006ED RID: 1773
		public abstract byte[] GeneratePremasterSecret();

		// Token: 0x0400063E RID: 1598
		protected readonly int mKeyExchange;

		// Token: 0x0400063F RID: 1599
		protected IList mSupportedSignatureAlgorithms;

		// Token: 0x04000640 RID: 1600
		protected TlsContext context;
	}
}
