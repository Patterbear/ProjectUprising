using System;

namespace EB.Sparx
{
	// Token: 0x02000582 RID: 1410
	public class PeriodicSubscriptionsConfig
	{
		// Token: 0x040017C9 RID: 6089
		public bool Enabled = true;

		// Token: 0x040017CA RID: 6090
		public Action<PeriodicSubscription> JumpToSubscription;
	}
}
