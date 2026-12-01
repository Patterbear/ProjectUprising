using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Signers
{
	// Token: 0x02000157 RID: 343
	public class ECDsaSigner : IDsa
	{
		// Token: 0x060006A5 RID: 1701 RVA: 0x0002771C File Offset: 0x0002591C
		public ECDsaSigner(IDsaKCalculator kCalculator)
		{
			this.kCalculator = kCalculator;
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x0002773C File Offset: 0x0002593C
		public virtual void Init(bool forSigning, ICipherParameters parameters)
		{
			SecureRandom provided = null;
			if (forSigning)
			{
				if (parameters is ParametersWithRandom)
				{
					ParametersWithRandom parametersWithRandom = (ParametersWithRandom)parameters;
					provided = parametersWithRandom.Random;
					parameters = parametersWithRandom.Parameters;
				}
				if (!(parameters is ECPrivateKeyParameters))
				{
					throw new InvalidKeyException("EC private key required for signing");
				}
				this.key = (ECPrivateKeyParameters)parameters;
			}
			else
			{
				if (!(parameters is ECPublicKeyParameters))
				{
					throw new InvalidKeyException("EC public key required for verification");
				}
				this.key = (ECPublicKeyParameters)parameters;
			}
			this.random = this.InitSecureRandom(forSigning && !this.kCalculator.IsDeterministic, provided);
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x000277E0 File Offset: 0x000259E0
		public virtual bool VerifySignature(byte[] message, BigInteger r, BigInteger s)
		{
			BigInteger n = this.key.Parameters.N;
			if (r.SignValue < 1 || s.SignValue < 1 || r.CompareTo(n) >= 0 || s.CompareTo(n) >= 0)
			{
				return false;
			}
			BigInteger bigInteger = this.CalculateE(n, message);
			BigInteger val = s.ModInverse(n);
			BigInteger a = bigInteger.Multiply(val).Mod(n);
			BigInteger b = r.Multiply(val).Mod(n);
			ECPoint g = this.key.Parameters.G;
			ECPoint q = ((ECPublicKeyParameters)this.key).Q;
			ECPoint ecpoint = ECAlgorithms.SumOfTwoMultiplies(g, a, q, b).Normalize();
			if (ecpoint.IsInfinity)
			{
				return false;
			}
			BigInteger bigInteger2 = ecpoint.AffineXCoord.ToBigInteger().Mod(n);
			return bigInteger2.Equals(r);
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x000278C4 File Offset: 0x00025AC4
		protected virtual BigInteger CalculateE(BigInteger n, byte[] message)
		{
			int num = message.Length * 8;
			BigInteger bigInteger = new BigInteger(1, message);
			if (n.BitLength < num)
			{
				bigInteger = bigInteger.ShiftRight(num - n.BitLength);
			}
			return bigInteger;
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x000278FC File Offset: 0x00025AFC
		protected virtual SecureRandom InitSecureRandom(bool needed, SecureRandom provided)
		{
			return needed ? ((provided == null) ? new SecureRandom() : provided) : null;
		}

		// Token: 0x0400061F RID: 1567
		protected readonly IDsaKCalculator kCalculator;

		// Token: 0x04000620 RID: 1568
		protected ECKeyParameters key = null;

		// Token: 0x04000621 RID: 1569
		protected SecureRandom random = null;
	}
}
