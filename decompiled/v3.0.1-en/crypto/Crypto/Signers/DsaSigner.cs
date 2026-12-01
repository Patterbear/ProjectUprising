using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Signers
{
	// Token: 0x02000156 RID: 342
	public class DsaSigner : IDsa
	{
		// Token: 0x060006A0 RID: 1696 RVA: 0x00027534 File Offset: 0x00025734
		public DsaSigner(IDsaKCalculator kCalculator)
		{
			this.kCalculator = kCalculator;
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x00027554 File Offset: 0x00025754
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
				if (!(parameters is DsaPrivateKeyParameters))
				{
					throw new InvalidKeyException("DSA private key required for signing");
				}
				this.key = (DsaPrivateKeyParameters)parameters;
			}
			else
			{
				if (!(parameters is DsaPublicKeyParameters))
				{
					throw new InvalidKeyException("DSA public key required for verification");
				}
				this.key = (DsaPublicKeyParameters)parameters;
			}
			this.random = this.InitSecureRandom(forSigning && !this.kCalculator.IsDeterministic, provided);
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x000275F8 File Offset: 0x000257F8
		public virtual bool VerifySignature(byte[] message, BigInteger r, BigInteger s)
		{
			DsaParameters parameters = this.key.Parameters;
			BigInteger q = parameters.Q;
			BigInteger bigInteger = this.CalculateE(q, message);
			if (r.SignValue <= 0 || q.CompareTo(r) <= 0)
			{
				return false;
			}
			if (s.SignValue <= 0 || q.CompareTo(s) <= 0)
			{
				return false;
			}
			BigInteger val = s.ModInverse(q);
			BigInteger bigInteger2 = bigInteger.Multiply(val).Mod(q);
			BigInteger bigInteger3 = r.Multiply(val).Mod(q);
			BigInteger p = parameters.P;
			bigInteger2 = parameters.G.ModPow(bigInteger2, p);
			bigInteger3 = ((DsaPublicKeyParameters)this.key).Y.ModPow(bigInteger3, p);
			BigInteger bigInteger4 = bigInteger2.Multiply(bigInteger3).Mod(p).Mod(q);
			return bigInteger4.Equals(r);
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x000276D4 File Offset: 0x000258D4
		protected virtual BigInteger CalculateE(BigInteger n, byte[] message)
		{
			int length = Math.Min(message.Length, n.BitLength / 8);
			return new BigInteger(1, message, 0, length);
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x000276FC File Offset: 0x000258FC
		protected virtual SecureRandom InitSecureRandom(bool needed, SecureRandom provided)
		{
			return needed ? ((provided == null) ? new SecureRandom() : provided) : null;
		}

		// Token: 0x0400061C RID: 1564
		protected readonly IDsaKCalculator kCalculator;

		// Token: 0x0400061D RID: 1565
		protected DsaKeyParameters key = null;

		// Token: 0x0400061E RID: 1566
		protected SecureRandom random = null;
	}
}
