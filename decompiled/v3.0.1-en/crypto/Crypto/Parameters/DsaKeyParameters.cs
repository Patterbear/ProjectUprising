using System;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x0200013B RID: 315
	public abstract class DsaKeyParameters : AsymmetricKeyParameter
	{
		// Token: 0x06000618 RID: 1560 RVA: 0x00025F80 File Offset: 0x00024180
		protected DsaKeyParameters(bool isPrivate, DsaParameters parameters) : base(isPrivate)
		{
			this.parameters = parameters;
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x00025F90 File Offset: 0x00024190
		public DsaParameters Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x00025F98 File Offset: 0x00024198
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DsaKeyParameters dsaKeyParameters = obj as DsaKeyParameters;
			return dsaKeyParameters != null && this.Equals(dsaKeyParameters);
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x00025FC4 File Offset: 0x000241C4
		protected bool Equals(DsaKeyParameters other)
		{
			return object.Equals(this.parameters, other.parameters) && base.Equals(other);
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00025FE8 File Offset: 0x000241E8
		public override int GetHashCode()
		{
			int num = base.GetHashCode();
			if (this.parameters != null)
			{
				num ^= this.parameters.GetHashCode();
			}
			return num;
		}

		// Token: 0x040005DC RID: 1500
		private readonly DsaParameters parameters;
	}
}
