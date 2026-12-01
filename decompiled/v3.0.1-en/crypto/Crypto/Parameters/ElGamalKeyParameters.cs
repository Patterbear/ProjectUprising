using System;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x02000145 RID: 325
	public class ElGamalKeyParameters : AsymmetricKeyParameter
	{
		// Token: 0x06000652 RID: 1618 RVA: 0x00026800 File Offset: 0x00024A00
		protected ElGamalKeyParameters(bool isPrivate, ElGamalParameters parameters) : base(isPrivate)
		{
			this.parameters = parameters;
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x00026810 File Offset: 0x00024A10
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ElGamalKeyParameters elGamalKeyParameters = obj as ElGamalKeyParameters;
			return elGamalKeyParameters != null && this.Equals(elGamalKeyParameters);
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x0002683C File Offset: 0x00024A3C
		protected bool Equals(ElGamalKeyParameters other)
		{
			return object.Equals(this.parameters, other.parameters) && base.Equals(other);
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x00026860 File Offset: 0x00024A60
		public override int GetHashCode()
		{
			int num = base.GetHashCode();
			if (this.parameters != null)
			{
				num ^= this.parameters.GetHashCode();
			}
			return num;
		}

		// Token: 0x040005F3 RID: 1523
		private readonly ElGamalParameters parameters;
	}
}
