using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Agreement
{
	// Token: 0x020000E4 RID: 228
	public class DHBasicAgreement : IBasicAgreement
	{
		// Token: 0x06000327 RID: 807 RVA: 0x0000F974 File Offset: 0x0000DB74
		public virtual void Init(ICipherParameters parameters)
		{
			if (parameters is ParametersWithRandom)
			{
				parameters = ((ParametersWithRandom)parameters).Parameters;
			}
			if (!(parameters is DHPrivateKeyParameters))
			{
				throw new ArgumentException("DHEngine expects DHPrivateKeyParameters");
			}
			this.key = (DHPrivateKeyParameters)parameters;
			this.dhParams = this.key.Parameters;
		}

		// Token: 0x06000328 RID: 808 RVA: 0x0000F9CC File Offset: 0x0000DBCC
		public virtual int GetFieldSize()
		{
			return (this.key.Parameters.P.BitLength + 7) / 8;
		}

		// Token: 0x06000329 RID: 809 RVA: 0x0000F9E8 File Offset: 0x0000DBE8
		public virtual BigInteger CalculateAgreement(ICipherParameters pubKey)
		{
			if (this.key == null)
			{
				throw new InvalidOperationException("Agreement algorithm not initialised");
			}
			DHPublicKeyParameters dhpublicKeyParameters = (DHPublicKeyParameters)pubKey;
			if (!dhpublicKeyParameters.Parameters.Equals(this.dhParams))
			{
				throw new ArgumentException("Diffie-Hellman public key has wrong parameters.");
			}
			return dhpublicKeyParameters.Y.ModPow(this.key.X, this.dhParams.P);
		}

		// Token: 0x04000405 RID: 1029
		private DHPrivateKeyParameters key;

		// Token: 0x04000406 RID: 1030
		private DHParameters dhParams;
	}
}
