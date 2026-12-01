using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x02000147 RID: 327
	public class ElGamalPublicKeyParameters : ElGamalKeyParameters
	{
		// Token: 0x0600065B RID: 1627 RVA: 0x00026968 File Offset: 0x00024B68
		public ElGamalPublicKeyParameters(BigInteger y, ElGamalParameters parameters) : base(false, parameters)
		{
			if (y == null)
			{
				throw new ArgumentNullException("y");
			}
			this.y = y;
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x0002698C File Offset: 0x00024B8C
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ElGamalPublicKeyParameters elGamalPublicKeyParameters = obj as ElGamalPublicKeyParameters;
			return elGamalPublicKeyParameters != null && this.Equals(elGamalPublicKeyParameters);
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x000269B8 File Offset: 0x00024BB8
		protected bool Equals(ElGamalPublicKeyParameters other)
		{
			return this.y.Equals(other.y) && base.Equals(other);
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x000269DC File Offset: 0x00024BDC
		public override int GetHashCode()
		{
			return this.y.GetHashCode() ^ base.GetHashCode();
		}

		// Token: 0x040005F7 RID: 1527
		private readonly BigInteger y;
	}
}
