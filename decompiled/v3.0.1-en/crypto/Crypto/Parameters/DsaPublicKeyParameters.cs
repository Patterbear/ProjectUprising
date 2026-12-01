using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x0200013E RID: 318
	public class DsaPublicKeyParameters : DsaKeyParameters
	{
		// Token: 0x06000628 RID: 1576 RVA: 0x000261A8 File Offset: 0x000243A8
		public DsaPublicKeyParameters(BigInteger y, DsaParameters parameters) : base(false, parameters)
		{
			if (y == null)
			{
				throw new ArgumentNullException("y");
			}
			this.y = y;
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x000261CC File Offset: 0x000243CC
		public BigInteger Y
		{
			get
			{
				return this.y;
			}
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x000261D4 File Offset: 0x000243D4
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DsaPublicKeyParameters dsaPublicKeyParameters = obj as DsaPublicKeyParameters;
			return dsaPublicKeyParameters != null && this.Equals(dsaPublicKeyParameters);
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x00026200 File Offset: 0x00024400
		protected bool Equals(DsaPublicKeyParameters other)
		{
			return this.y.Equals(other.y) && base.Equals(other);
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x00026224 File Offset: 0x00024424
		public override int GetHashCode()
		{
			return this.y.GetHashCode() ^ base.GetHashCode();
		}

		// Token: 0x040005E2 RID: 1506
		private readonly BigInteger y;
	}
}
