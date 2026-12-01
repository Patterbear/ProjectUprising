using System;

namespace EB.Sparx
{
	// Token: 0x020004FF RID: 1279
	public class AutoRefreshingConfig
	{
		// Token: 0x04001527 RID: 5415
		public int GroupingWindow = 40;

		// Token: 0x04001528 RID: 5416
		public int CheckInterval = 20;

		// Token: 0x04001529 RID: 5417
		public Function<bool> RefreshingAllowed;
	}
}
