using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x0200014E RID: 334
	public class ParametersWithRandom : ICipherParameters
	{
		// Token: 0x06000672 RID: 1650 RVA: 0x00026D8C File Offset: 0x00024F8C
		public ParametersWithRandom(ICipherParameters parameters, SecureRandom random)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("random");
			}
			if (random == null)
			{
				throw new ArgumentNullException("random");
			}
			this.parameters = parameters;
			this.random = random;
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000673 RID: 1651 RVA: 0x00026DC4 File Offset: 0x00024FC4
		public SecureRandom Random
		{
			get
			{
				return this.random;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000674 RID: 1652 RVA: 0x00026DCC File Offset: 0x00024FCC
		public ICipherParameters Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x04000606 RID: 1542
		private readonly ICipherParameters parameters;

		// Token: 0x04000607 RID: 1543
		private readonly SecureRandom random;
	}
}
