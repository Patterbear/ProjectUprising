using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Pkcs;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x02000136 RID: 310
	public class DHKeyParameters : AsymmetricKeyParameter
	{
		// Token: 0x060005F5 RID: 1525 RVA: 0x00025A28 File Offset: 0x00023C28
		protected DHKeyParameters(bool isPrivate, DHParameters parameters) : this(isPrivate, parameters, PkcsObjectIdentifiers.DhKeyAgreement)
		{
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x00025A38 File Offset: 0x00023C38
		protected DHKeyParameters(bool isPrivate, DHParameters parameters, DerObjectIdentifier algorithmOid) : base(isPrivate)
		{
			this.parameters = parameters;
			this.algorithmOid = algorithmOid;
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060005F7 RID: 1527 RVA: 0x00025A50 File Offset: 0x00023C50
		public DHParameters Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x00025A58 File Offset: 0x00023C58
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DHKeyParameters dhkeyParameters = obj as DHKeyParameters;
			return dhkeyParameters != null && this.Equals(dhkeyParameters);
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x00025A84 File Offset: 0x00023C84
		protected bool Equals(DHKeyParameters other)
		{
			return object.Equals(this.parameters, other.parameters) && base.Equals(other);
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x00025AA8 File Offset: 0x00023CA8
		public override int GetHashCode()
		{
			int num = base.GetHashCode();
			if (this.parameters != null)
			{
				num ^= this.parameters.GetHashCode();
			}
			return num;
		}

		// Token: 0x040005CE RID: 1486
		private readonly DHParameters parameters;

		// Token: 0x040005CF RID: 1487
		private readonly DerObjectIdentifier algorithmOid;
	}
}
