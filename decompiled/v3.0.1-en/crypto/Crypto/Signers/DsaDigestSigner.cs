using System;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Signers
{
	// Token: 0x02000155 RID: 341
	public class DsaDigestSigner : ISigner
	{
		// Token: 0x06000699 RID: 1689 RVA: 0x00027394 File Offset: 0x00025594
		public DsaDigestSigner(IDsa signer, IDigest digest)
		{
			this.digest = digest;
			this.dsaSigner = signer;
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x000273AC File Offset: 0x000255AC
		public void Init(bool forSigning, ICipherParameters parameters)
		{
			this.forSigning = forSigning;
			AsymmetricKeyParameter asymmetricKeyParameter;
			if (parameters is ParametersWithRandom)
			{
				asymmetricKeyParameter = (AsymmetricKeyParameter)((ParametersWithRandom)parameters).Parameters;
			}
			else
			{
				asymmetricKeyParameter = (AsymmetricKeyParameter)parameters;
			}
			if (forSigning && !asymmetricKeyParameter.IsPrivate)
			{
				throw new InvalidKeyException("Signing Requires Private Key.");
			}
			if (!forSigning && asymmetricKeyParameter.IsPrivate)
			{
				throw new InvalidKeyException("Verification Requires Public Key.");
			}
			this.Reset();
			this.dsaSigner.Init(forSigning, parameters);
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x00027434 File Offset: 0x00025634
		public void Update(byte input)
		{
			this.digest.Update(input);
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x00027444 File Offset: 0x00025644
		public void BlockUpdate(byte[] input, int inOff, int length)
		{
			this.digest.BlockUpdate(input, inOff, length);
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x00027454 File Offset: 0x00025654
		public bool VerifySignature(byte[] signature)
		{
			if (this.forSigning)
			{
				throw new InvalidOperationException("DSADigestSigner not initialised for verification");
			}
			byte[] array = new byte[this.digest.GetDigestSize()];
			this.digest.DoFinal(array, 0);
			bool result;
			try
			{
				BigInteger[] array2 = this.DerDecode(signature);
				result = this.dsaSigner.VerifySignature(array, array2[0], array2[1]);
			}
			catch (IOException)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x000274DC File Offset: 0x000256DC
		public void Reset()
		{
			this.digest.Reset();
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x000274EC File Offset: 0x000256EC
		private BigInteger[] DerDecode(byte[] encoding)
		{
			Asn1Sequence asn1Sequence = (Asn1Sequence)Asn1Object.FromByteArray(encoding);
			return new BigInteger[]
			{
				((DerInteger)asn1Sequence[0]).Value,
				((DerInteger)asn1Sequence[1]).Value
			};
		}

		// Token: 0x04000619 RID: 1561
		private readonly IDigest digest;

		// Token: 0x0400061A RID: 1562
		private readonly IDsa dsaSigner;

		// Token: 0x0400061B RID: 1563
		private bool forSigning;
	}
}
