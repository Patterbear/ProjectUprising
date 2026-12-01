using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x0200013F RID: 319
	public class DsaValidationParameters
	{
		// Token: 0x0600062D RID: 1581 RVA: 0x00026238 File Offset: 0x00024438
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DsaValidationParameters dsaValidationParameters = obj as DsaValidationParameters;
			return dsaValidationParameters != null && this.Equals(dsaValidationParameters);
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x00026264 File Offset: 0x00024464
		protected virtual bool Equals(DsaValidationParameters other)
		{
			return this.counter == other.counter && Arrays.AreEqual(this.seed, other.seed);
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x0002628C File Offset: 0x0002448C
		public override int GetHashCode()
		{
			return this.counter.GetHashCode() ^ Arrays.GetHashCode(this.seed);
		}

		// Token: 0x040005E3 RID: 1507
		private readonly byte[] seed;

		// Token: 0x040005E4 RID: 1508
		private readonly int counter;

		// Token: 0x040005E5 RID: 1509
		private readonly int usageIndex;
	}
}
