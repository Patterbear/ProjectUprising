using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x02000143 RID: 323
	public class ECPrivateKeyParameters : ECKeyParameters
	{
		// Token: 0x06000645 RID: 1605 RVA: 0x00026680 File Offset: 0x00024880
		public ECPrivateKeyParameters(string algorithm, BigInteger d, ECDomainParameters parameters) : base(algorithm, true, parameters)
		{
			if (d == null)
			{
				throw new ArgumentNullException("d");
			}
			this.d = d;
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x000266A4 File Offset: 0x000248A4
		public ECPrivateKeyParameters(string algorithm, BigInteger d, DerObjectIdentifier publicKeyParamSet) : base(algorithm, true, publicKeyParamSet)
		{
			if (d == null)
			{
				throw new ArgumentNullException("d");
			}
			this.d = d;
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x000266C8 File Offset: 0x000248C8
		public BigInteger D
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x000266D0 File Offset: 0x000248D0
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ECPrivateKeyParameters ecprivateKeyParameters = obj as ECPrivateKeyParameters;
			return ecprivateKeyParameters != null && this.Equals(ecprivateKeyParameters);
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x000266FC File Offset: 0x000248FC
		protected bool Equals(ECPrivateKeyParameters other)
		{
			return this.d.Equals(other.d) && base.Equals(other);
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x00026720 File Offset: 0x00024920
		public override int GetHashCode()
		{
			return this.d.GetHashCode() ^ base.GetHashCode();
		}

		// Token: 0x040005F1 RID: 1521
		private readonly BigInteger d;
	}
}
