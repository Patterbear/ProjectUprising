using System;

namespace EB.Sparx
{
	// Token: 0x02000809 RID: 2057
	internal class FusionCooldownsChangedData
	{
		// Token: 0x06003B76 RID: 15222 RVA: 0x0014B510 File Offset: 0x00149710
		public FusionCooldownsChangedData(int creditCooldown, int subscriptionCooldown)
		{
			this.CreditExchangeCooldownEndTime = creditCooldown;
			this.SubscriptionCooldownEndTime = subscriptionCooldown;
		}

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x06003B77 RID: 15223 RVA: 0x0014B528 File Offset: 0x00149728
		// (set) Token: 0x06003B78 RID: 15224 RVA: 0x0014B530 File Offset: 0x00149730
		public int CreditExchangeCooldownEndTime { get; private set; }

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x06003B79 RID: 15225 RVA: 0x0014B53C File Offset: 0x0014973C
		// (set) Token: 0x06003B7A RID: 15226 RVA: 0x0014B544 File Offset: 0x00149744
		public int SubscriptionCooldownEndTime { get; private set; }
	}
}
