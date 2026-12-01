using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x0200013A RID: 314
	public class DHValidationParameters
	{
		// Token: 0x06000614 RID: 1556 RVA: 0x00025ED0 File Offset: 0x000240D0
		public DHValidationParameters(byte[] seed, int counter)
		{
			if (seed == null)
			{
				throw new ArgumentNullException("seed");
			}
			this.seed = (byte[])seed.Clone();
			this.counter = counter;
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00025F04 File Offset: 0x00024104
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DHValidationParameters dhvalidationParameters = obj as DHValidationParameters;
			return dhvalidationParameters != null && this.Equals(dhvalidationParameters);
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00025F30 File Offset: 0x00024130
		protected bool Equals(DHValidationParameters other)
		{
			return this.counter == other.counter && Arrays.AreEqual(this.seed, other.seed);
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00025F58 File Offset: 0x00024158
		public override int GetHashCode()
		{
			return this.counter.GetHashCode() ^ Arrays.GetHashCode(this.seed);
		}

		// Token: 0x040005DA RID: 1498
		private readonly byte[] seed;

		// Token: 0x040005DB RID: 1499
		private readonly int counter;
	}
}
