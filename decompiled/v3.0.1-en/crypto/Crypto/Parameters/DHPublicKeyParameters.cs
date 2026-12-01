using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x02000139 RID: 313
	public class DHPublicKeyParameters : DHKeyParameters
	{
		// Token: 0x0600060E RID: 1550 RVA: 0x00025E1C File Offset: 0x0002401C
		public DHPublicKeyParameters(BigInteger y, DHParameters parameters) : base(false, parameters)
		{
			if (y == null)
			{
				throw new ArgumentNullException("y");
			}
			this.y = y;
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x00025E40 File Offset: 0x00024040
		public DHPublicKeyParameters(BigInteger y, DHParameters parameters, DerObjectIdentifier algorithmOid) : base(false, parameters, algorithmOid)
		{
			if (y == null)
			{
				throw new ArgumentNullException("y");
			}
			this.y = y;
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x00025E64 File Offset: 0x00024064
		public BigInteger Y
		{
			get
			{
				return this.y;
			}
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x00025E6C File Offset: 0x0002406C
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DHPublicKeyParameters dhpublicKeyParameters = obj as DHPublicKeyParameters;
			return dhpublicKeyParameters != null && this.Equals(dhpublicKeyParameters);
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x00025E98 File Offset: 0x00024098
		protected bool Equals(DHPublicKeyParameters other)
		{
			return this.y.Equals(other.y) && base.Equals(other);
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x00025EBC File Offset: 0x000240BC
		public override int GetHashCode()
		{
			return this.y.GetHashCode() ^ base.GetHashCode();
		}

		// Token: 0x040005D9 RID: 1497
		private readonly BigInteger y;
	}
}
