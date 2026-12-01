using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;

namespace Org.BouncyCastle.Crypto.Agreement
{
	// Token: 0x020000E5 RID: 229
	public class ECDHBasicAgreement : IBasicAgreement
	{
		// Token: 0x0600032B RID: 811 RVA: 0x0000FA5C File Offset: 0x0000DC5C
		public virtual void Init(ICipherParameters parameters)
		{
			if (parameters is ParametersWithRandom)
			{
				parameters = ((ParametersWithRandom)parameters).Parameters;
			}
			this.privKey = (ECPrivateKeyParameters)parameters;
		}

		// Token: 0x0600032C RID: 812 RVA: 0x0000FA84 File Offset: 0x0000DC84
		public virtual int GetFieldSize()
		{
			return (this.privKey.Parameters.Curve.FieldSize + 7) / 8;
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0000FAA0 File Offset: 0x0000DCA0
		public virtual BigInteger CalculateAgreement(ICipherParameters pubKey)
		{
			ECPublicKeyParameters ecpublicKeyParameters = (ECPublicKeyParameters)pubKey;
			ECPoint ecpoint = ecpublicKeyParameters.Q.Multiply(this.privKey.D).Normalize();
			if (ecpoint.IsInfinity)
			{
				throw new InvalidOperationException("Infinity is not a valid agreement value for ECDH");
			}
			return ecpoint.AffineXCoord.ToBigInteger();
		}

		// Token: 0x04000407 RID: 1031
		protected internal ECPrivateKeyParameters privKey;
	}
}
