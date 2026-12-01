using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x0200013D RID: 317
	public class DsaPrivateKeyParameters : DsaKeyParameters
	{
		// Token: 0x06000625 RID: 1573 RVA: 0x00026144 File Offset: 0x00024344
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DsaPrivateKeyParameters dsaPrivateKeyParameters = obj as DsaPrivateKeyParameters;
			return dsaPrivateKeyParameters != null && this.Equals(dsaPrivateKeyParameters);
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x00026170 File Offset: 0x00024370
		protected bool Equals(DsaPrivateKeyParameters other)
		{
			return this.x.Equals(other.x) && base.Equals(other);
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x00026194 File Offset: 0x00024394
		public override int GetHashCode()
		{
			return this.x.GetHashCode() ^ base.GetHashCode();
		}

		// Token: 0x040005E1 RID: 1505
		private readonly BigInteger x;
	}
}
