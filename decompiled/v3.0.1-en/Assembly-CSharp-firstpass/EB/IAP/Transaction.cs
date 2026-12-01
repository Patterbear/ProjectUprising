using System;
using EB.Sparx;

namespace EB.IAP
{
	// Token: 0x020003F6 RID: 1014
	public class Transaction
	{
		// Token: 0x06001896 RID: 6294 RVA: 0x0006808C File Offset: 0x0006628C
		public override string ToString()
		{
			return string.Format("{0}:{1}:{2}", this.productId, this.transactionId, this.platform);
		}

		// Token: 0x04001063 RID: 4195
		public string transactionId = string.Empty;

		// Token: 0x04001064 RID: 4196
		public string productId = string.Empty;

		// Token: 0x04001065 RID: 4197
		public string payload = string.Empty;

		// Token: 0x04001066 RID: 4198
		public string signature = string.Empty;

		// Token: 0x04001067 RID: 4199
		public string platform = Device.MobilePlatform;

		// Token: 0x04001068 RID: 4200
		public int delayUntil;

		// Token: 0x04001069 RID: 4201
		public int attempt;
	}
}
