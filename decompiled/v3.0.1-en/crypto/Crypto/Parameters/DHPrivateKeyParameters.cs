using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x02000138 RID: 312
	public class DHPrivateKeyParameters : DHKeyParameters
	{
		// Token: 0x06000609 RID: 1545 RVA: 0x00025D9C File Offset: 0x00023F9C
		public DHPrivateKeyParameters(BigInteger x, DHParameters parameters) : base(true, parameters)
		{
			this.x = x;
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600060A RID: 1546 RVA: 0x00025DB0 File Offset: 0x00023FB0
		public BigInteger X
		{
			get
			{
				return this.x;
			}
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x00025DB8 File Offset: 0x00023FB8
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DHPrivateKeyParameters dhprivateKeyParameters = obj as DHPrivateKeyParameters;
			return dhprivateKeyParameters != null && this.Equals(dhprivateKeyParameters);
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x00025DE4 File Offset: 0x00023FE4
		protected bool Equals(DHPrivateKeyParameters other)
		{
			return this.x.Equals(other.x) && base.Equals(other);
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x00025E08 File Offset: 0x00024008
		public override int GetHashCode()
		{
			return this.x.GetHashCode() ^ base.GetHashCode();
		}

		// Token: 0x040005D8 RID: 1496
		private readonly BigInteger x;
	}
}
