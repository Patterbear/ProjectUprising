using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x0200014A RID: 330
	public class Gost3410PublicKeyParameters : Gost3410KeyParameters
	{
		// Token: 0x06000668 RID: 1640 RVA: 0x00026B84 File Offset: 0x00024D84
		public Gost3410PublicKeyParameters(BigInteger y, DerObjectIdentifier publicKeyParamSet) : base(false, publicKeyParamSet)
		{
			if (y.SignValue < 1 || y.CompareTo(base.Parameters.P) >= 0)
			{
				throw new ArgumentException("Invalid y for GOST3410 public key", "y");
			}
			this.y = y;
		}

		// Token: 0x040005FE RID: 1534
		private readonly BigInteger y;
	}
}
