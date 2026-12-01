using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x020000E7 RID: 231
	public abstract class AsymmetricKeyParameter : ICipherParameters
	{
		// Token: 0x06000331 RID: 817 RVA: 0x0000FB5C File Offset: 0x0000DD5C
		protected AsymmetricKeyParameter(bool privateKey)
		{
			this.privateKey = privateKey;
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000332 RID: 818 RVA: 0x0000FB6C File Offset: 0x0000DD6C
		public bool IsPrivate
		{
			get
			{
				return this.privateKey;
			}
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0000FB74 File Offset: 0x0000DD74
		public override bool Equals(object obj)
		{
			AsymmetricKeyParameter asymmetricKeyParameter = obj as AsymmetricKeyParameter;
			return asymmetricKeyParameter != null && this.Equals(asymmetricKeyParameter);
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0000FB98 File Offset: 0x0000DD98
		protected bool Equals(AsymmetricKeyParameter other)
		{
			return this.privateKey == other.privateKey;
		}

		// Token: 0x06000335 RID: 821 RVA: 0x0000FBA8 File Offset: 0x0000DDA8
		public override int GetHashCode()
		{
			return this.privateKey.GetHashCode();
		}

		// Token: 0x0400040A RID: 1034
		private readonly bool privateKey;
	}
}
