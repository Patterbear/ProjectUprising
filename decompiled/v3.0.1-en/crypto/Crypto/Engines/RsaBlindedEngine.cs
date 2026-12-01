using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x02000111 RID: 273
	public class RsaBlindedEngine : IAsymmetricBlockCipher
	{
		// Token: 0x06000522 RID: 1314 RVA: 0x00021924 File Offset: 0x0001FB24
		public void Init(bool forEncryption, ICipherParameters param)
		{
			this.core.Init(forEncryption, param);
			if (param is ParametersWithRandom)
			{
				ParametersWithRandom parametersWithRandom = (ParametersWithRandom)param;
				this.key = (RsaKeyParameters)parametersWithRandom.Parameters;
				this.random = parametersWithRandom.Random;
			}
			else
			{
				this.key = (RsaKeyParameters)param;
				this.random = new SecureRandom();
			}
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x0002198C File Offset: 0x0001FB8C
		public int GetInputBlockSize()
		{
			return this.core.GetInputBlockSize();
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0002199C File Offset: 0x0001FB9C
		public int GetOutputBlockSize()
		{
			return this.core.GetOutputBlockSize();
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x000219AC File Offset: 0x0001FBAC
		public byte[] ProcessBlock(byte[] inBuf, int inOff, int inLen)
		{
			if (this.key == null)
			{
				throw new InvalidOperationException("RSA engine not initialised");
			}
			BigInteger bigInteger = this.core.ConvertInput(inBuf, inOff, inLen);
			BigInteger result;
			if (this.key is RsaPrivateCrtKeyParameters)
			{
				RsaPrivateCrtKeyParameters rsaPrivateCrtKeyParameters = (RsaPrivateCrtKeyParameters)this.key;
				BigInteger publicExponent = rsaPrivateCrtKeyParameters.PublicExponent;
				if (publicExponent != null)
				{
					BigInteger modulus = rsaPrivateCrtKeyParameters.Modulus;
					BigInteger bigInteger2 = BigIntegers.CreateRandomInRange(BigInteger.One, modulus.Subtract(BigInteger.One), this.random);
					BigInteger input = bigInteger2.ModPow(publicExponent, modulus).Multiply(bigInteger).Mod(modulus);
					BigInteger bigInteger3 = this.core.ProcessBlock(input);
					BigInteger val = bigInteger2.ModInverse(modulus);
					result = bigInteger3.Multiply(val).Mod(modulus);
				}
				else
				{
					result = this.core.ProcessBlock(bigInteger);
				}
			}
			else
			{
				result = this.core.ProcessBlock(bigInteger);
			}
			return this.core.ConvertOutput(result);
		}

		// Token: 0x0400054E RID: 1358
		private readonly RsaCoreEngine core = new RsaCoreEngine();

		// Token: 0x0400054F RID: 1359
		private RsaKeyParameters key;

		// Token: 0x04000550 RID: 1360
		private SecureRandom random;
	}
}
