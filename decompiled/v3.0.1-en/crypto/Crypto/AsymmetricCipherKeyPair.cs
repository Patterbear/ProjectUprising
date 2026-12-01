using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x020000E6 RID: 230
	public class AsymmetricCipherKeyPair
	{
		// Token: 0x0600032E RID: 814 RVA: 0x0000FAF4 File Offset: 0x0000DCF4
		public AsymmetricCipherKeyPair(AsymmetricKeyParameter publicParameter, AsymmetricKeyParameter privateParameter)
		{
			if (publicParameter.IsPrivate)
			{
				throw new ArgumentException("Expected a public key", "publicParameter");
			}
			if (!privateParameter.IsPrivate)
			{
				throw new ArgumentException("Expected a private key", "privateParameter");
			}
			this.publicParameter = publicParameter;
			this.privateParameter = privateParameter;
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600032F RID: 815 RVA: 0x0000FB4C File Offset: 0x0000DD4C
		public AsymmetricKeyParameter Public
		{
			get
			{
				return this.publicParameter;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000330 RID: 816 RVA: 0x0000FB54 File Offset: 0x0000DD54
		public AsymmetricKeyParameter Private
		{
			get
			{
				return this.privateParameter;
			}
		}

		// Token: 0x04000408 RID: 1032
		private readonly AsymmetricKeyParameter publicParameter;

		// Token: 0x04000409 RID: 1033
		private readonly AsymmetricKeyParameter privateParameter;
	}
}
