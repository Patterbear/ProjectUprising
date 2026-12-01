using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x02000124 RID: 292
	public class KeyGenerationParameters
	{
		// Token: 0x06000584 RID: 1412 RVA: 0x00022DC4 File Offset: 0x00020FC4
		public KeyGenerationParameters(SecureRandom random, int strength)
		{
			if (random == null)
			{
				throw new ArgumentNullException("random");
			}
			if (strength < 1)
			{
				throw new ArgumentException("strength must be a positive value", "strength");
			}
			this.random = random;
			this.strength = strength;
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x00022E04 File Offset: 0x00021004
		public SecureRandom Random
		{
			get
			{
				return this.random;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x00022E0C File Offset: 0x0002100C
		public int Strength
		{
			get
			{
				return this.strength;
			}
		}

		// Token: 0x04000571 RID: 1393
		private SecureRandom random;

		// Token: 0x04000572 RID: 1394
		private int strength;
	}
}
