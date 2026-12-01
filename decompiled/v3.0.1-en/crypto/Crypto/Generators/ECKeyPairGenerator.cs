using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Sec;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Crypto.EC;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Math.EC.Multiplier;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Generators
{
	// Token: 0x02000117 RID: 279
	public class ECKeyPairGenerator : IAsymmetricCipherKeyPairGenerator
	{
		// Token: 0x06000554 RID: 1364 RVA: 0x00022A0C File Offset: 0x00020C0C
		public ECKeyPairGenerator() : this("EC")
		{
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x00022A1C File Offset: 0x00020C1C
		public ECKeyPairGenerator(string algorithm)
		{
			if (algorithm == null)
			{
				throw new ArgumentNullException("algorithm");
			}
			this.algorithm = ECKeyParameters.VerifyAlgorithmName(algorithm);
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x00022A44 File Offset: 0x00020C44
		public void Init(KeyGenerationParameters parameters)
		{
			if (parameters is ECKeyGenerationParameters)
			{
				ECKeyGenerationParameters eckeyGenerationParameters = (ECKeyGenerationParameters)parameters;
				this.publicKeyParamSet = eckeyGenerationParameters.PublicKeyParamSet;
				this.parameters = eckeyGenerationParameters.DomainParameters;
			}
			else
			{
				int strength = parameters.Strength;
				DerObjectIdentifier oid;
				if (strength != 192)
				{
					if (strength != 224)
					{
						if (strength != 239)
						{
							if (strength != 256)
							{
								if (strength != 384)
								{
									if (strength != 521)
									{
										throw new InvalidParameterException("unknown key size.");
									}
									oid = SecObjectIdentifiers.SecP521r1;
								}
								else
								{
									oid = SecObjectIdentifiers.SecP384r1;
								}
							}
							else
							{
								oid = X9ObjectIdentifiers.Prime256v1;
							}
						}
						else
						{
							oid = X9ObjectIdentifiers.Prime239v1;
						}
					}
					else
					{
						oid = SecObjectIdentifiers.SecP224r1;
					}
				}
				else
				{
					oid = X9ObjectIdentifiers.Prime192v1;
				}
				X9ECParameters x9ECParameters = ECKeyPairGenerator.FindECCurveByOid(oid);
				this.parameters = new ECDomainParameters(x9ECParameters.Curve, x9ECParameters.G, x9ECParameters.N, x9ECParameters.H, x9ECParameters.GetSeed());
			}
			this.random = parameters.Random;
			if (this.random == null)
			{
				this.random = new SecureRandom();
			}
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x00022B70 File Offset: 0x00020D70
		public AsymmetricCipherKeyPair GenerateKeyPair()
		{
			BigInteger n = this.parameters.N;
			int num = n.BitLength >> 2;
			BigInteger bigInteger;
			for (;;)
			{
				bigInteger = new BigInteger(n.BitLength, this.random);
				if (bigInteger.CompareTo(BigInteger.Two) >= 0 && bigInteger.CompareTo(n) < 0)
				{
					if (WNafUtilities.GetNafWeight(bigInteger) >= num)
					{
						break;
					}
				}
			}
			ECPoint q = this.CreateBasePointMultiplier().Multiply(this.parameters.G, bigInteger);
			if (this.publicKeyParamSet != null)
			{
				return new AsymmetricCipherKeyPair(new ECPublicKeyParameters(this.algorithm, q, this.publicKeyParamSet), new ECPrivateKeyParameters(this.algorithm, bigInteger, this.publicKeyParamSet));
			}
			return new AsymmetricCipherKeyPair(new ECPublicKeyParameters(this.algorithm, q, this.parameters), new ECPrivateKeyParameters(this.algorithm, bigInteger, this.parameters));
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x00022C60 File Offset: 0x00020E60
		protected virtual ECMultiplier CreateBasePointMultiplier()
		{
			return new FixedPointCombMultiplier();
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x00022C68 File Offset: 0x00020E68
		internal static X9ECParameters FindECCurveByOid(DerObjectIdentifier oid)
		{
			X9ECParameters byOid = CustomNamedCurves.GetByOid(oid);
			if (byOid == null)
			{
				byOid = ECNamedCurveTable.GetByOid(oid);
			}
			return byOid;
		}

		// Token: 0x0400056B RID: 1387
		private readonly string algorithm;

		// Token: 0x0400056C RID: 1388
		private ECDomainParameters parameters;

		// Token: 0x0400056D RID: 1389
		private DerObjectIdentifier publicKeyParamSet;

		// Token: 0x0400056E RID: 1390
		private SecureRandom random;
	}
}
