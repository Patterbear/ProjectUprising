using System;

namespace Shared
{
	// Token: 0x0200049F RID: 1183
	public class FusionMissionResult
	{
		// Token: 0x060026A9 RID: 9897 RVA: 0x000E74E0 File Offset: 0x000E56E0
		public FusionMissionResult()
		{
			this.stats = new FusionMissionStats();
		}

		// Token: 0x0400311C RID: 12572
		public double chance;

		// Token: 0x0400311D RID: 12573
		public FusionMissionStats stats;
	}
}
