using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Signers
{
	// Token: 0x02000158 RID: 344
	public class GenericSigner : ISigner
	{
		// Token: 0x060006AA RID: 1706 RVA: 0x0002791C File Offset: 0x00025B1C
		public GenericSigner(IAsymmetricBlockCipher engine, IDigest digest)
		{
			this.engine = engine;
			this.digest = digest;
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x00027934 File Offset: 0x00025B34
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
				throw new InvalidKeyException("Signing requires private key.");
			}
			if (!forSigning && asymmetricKeyParameter.IsPrivate)
			{
				throw new InvalidKeyException("Verification requires public key.");
			}
			this.Reset();
			this.engine.Init(forSigning, parameters);
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x000279BC File Offset: 0x00025BBC
		public void Update(byte input)
		{
			this.digest.Update(input);
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x000279CC File Offset: 0x00025BCC
		public void BlockUpdate(byte[] input, int inOff, int length)
		{
			this.digest.BlockUpdate(input, inOff, length);
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x000279DC File Offset: 0x00025BDC
		public bool VerifySignature(byte[] signature)
		{
			if (this.forSigning)
			{
				throw new InvalidOperationException("GenericSigner not initialised for verification");
			}
			byte[] array = new byte[this.digest.GetDigestSize()];
			this.digest.DoFinal(array, 0);
			bool result;
			try
			{
				byte[] array2 = this.engine.ProcessBlock(signature, 0, signature.Length);
				if (array2.Length < array.Length)
				{
					byte[] array3 = new byte[array.Length];
					Array.Copy(array2, 0, array3, array3.Length - array2.Length, array2.Length);
					array2 = array3;
				}
				result = Arrays.ConstantTimeAreEqual(array2, array);
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x00027A88 File Offset: 0x00025C88
		public void Reset()
		{
			this.digest.Reset();
		}

		// Token: 0x04000622 RID: 1570
		private readonly IAsymmetricBlockCipher engine;

		// Token: 0x04000623 RID: 1571
		private readonly IDigest digest;

		// Token: 0x04000624 RID: 1572
		private bool forSigning;
	}
}
