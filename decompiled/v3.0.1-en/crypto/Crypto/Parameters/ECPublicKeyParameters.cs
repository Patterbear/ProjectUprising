using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Math.EC;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x02000144 RID: 324
	public class ECPublicKeyParameters : ECKeyParameters
	{
		// Token: 0x0600064B RID: 1611 RVA: 0x00026734 File Offset: 0x00024934
		public ECPublicKeyParameters(ECPoint q, ECDomainParameters parameters) : this("EC", q, parameters)
		{
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x00026744 File Offset: 0x00024944
		public ECPublicKeyParameters(string algorithm, ECPoint q, ECDomainParameters parameters) : base(algorithm, false, parameters)
		{
			if (q == null)
			{
				throw new ArgumentNullException("q");
			}
			this.q = q.Normalize();
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x0002676C File Offset: 0x0002496C
		public ECPublicKeyParameters(string algorithm, ECPoint q, DerObjectIdentifier publicKeyParamSet) : base(algorithm, false, publicKeyParamSet)
		{
			if (q == null)
			{
				throw new ArgumentNullException("q");
			}
			this.q = q.Normalize();
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600064E RID: 1614 RVA: 0x00026794 File Offset: 0x00024994
		public ECPoint Q
		{
			get
			{
				return this.q;
			}
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x0002679C File Offset: 0x0002499C
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ECPublicKeyParameters ecpublicKeyParameters = obj as ECPublicKeyParameters;
			return ecpublicKeyParameters != null && this.Equals(ecpublicKeyParameters);
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x000267C8 File Offset: 0x000249C8
		protected bool Equals(ECPublicKeyParameters other)
		{
			return this.q.Equals(other.q) && base.Equals(other);
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x000267EC File Offset: 0x000249EC
		public override int GetHashCode()
		{
			return this.q.GetHashCode() ^ base.GetHashCode();
		}

		// Token: 0x040005F2 RID: 1522
		private readonly ECPoint q;
	}
}
