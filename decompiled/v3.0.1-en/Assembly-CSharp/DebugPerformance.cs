using System;
using UnityEngine;

// Token: 0x02000397 RID: 919
public class DebugPerformance : MonoBehaviour
{
	// Token: 0x04001899 RID: 6297
	public const int MIN_SIGNIFICANT_BYTES = 524288;

	// Token: 0x0400189A RID: 6298
	public const int kLongRequestTime = 8;

	// Token: 0x0400189B RID: 6299
	public const string SystemName = "Performance";

	// Token: 0x0400189C RID: 6300
	public const float UpdateInterval = 0.5f;

	// Token: 0x0400189D RID: 6301
	public bool displayFps;

	// Token: 0x0400189E RID: 6302
	public bool displayMemoryUsage;

	// Token: 0x0400189F RID: 6303
	public bool displayTrackedAssets;

	// Token: 0x040018A0 RID: 6304
	public bool displayProfileName;

	// Token: 0x040018A1 RID: 6305
	public bool displayDrawCalls = true;

	// Token: 0x040018A2 RID: 6306
	public bool displayLongRequests;
}
