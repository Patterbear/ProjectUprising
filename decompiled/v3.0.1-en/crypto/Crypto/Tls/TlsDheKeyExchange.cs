using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200018E RID: 398
	public class TlsDheKeyExchange : TlsDHKeyExchange
	{
		// Token: 0x0600080B RID: 2059 RVA: 0x0002CEF4 File Offset: 0x0002B0F4
		public TlsDheKeyExchange(int keyExchange, IList supportedSignatureAlgorithms, DHParameters dhParameters) : base(keyExchange, supportedSignatureAlgorithms, dhParameters)
		{
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x0002CF08 File Offset: 0x0002B108
		public override void ProcessServerKeyExchange(Stream input)
		{
			SecurityParameters securityParameters = this.context.SecurityParameters;
			SignerInputBuffer signerInputBuffer = new SignerInputBuffer();
			Stream input2 = new TeeInputStream(input, signerInputBuffer);
			ServerDHParams serverDHParams = ServerDHParams.Parse(input2);
			DigitallySigned digitallySigned = DigitallySigned.Parse(this.context, input);
			ISigner signer = this.InitVerifyer(this.mTlsSigner, digitallySigned.Algorithm, securityParameters);
			signerInputBuffer.UpdateSigner(signer);
			if (!signer.VerifySignature(digitallySigned.Signature))
			{
				throw new TlsFatalAlert(51);
			}
			this.mDHAgreeServerPublicKey = TlsDHUtilities.ValidateDHPublicKey(serverDHParams.PublicKey);
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x0002CF90 File Offset: 0x0002B190
		protected virtual ISigner InitVerifyer(TlsSigner tlsSigner, SignatureAndHashAlgorithm algorithm, SecurityParameters securityParameters)
		{
			ISigner signer = tlsSigner.CreateVerifyer(algorithm, this.mServerPublicKey);
			signer.BlockUpdate(securityParameters.clientRandom, 0, securityParameters.clientRandom.Length);
			signer.BlockUpdate(securityParameters.serverRandom, 0, securityParameters.serverRandom.Length);
			return signer;
		}

		// Token: 0x04000812 RID: 2066
		protected TlsSignerCredentials mServerCredentials = null;
	}
}
