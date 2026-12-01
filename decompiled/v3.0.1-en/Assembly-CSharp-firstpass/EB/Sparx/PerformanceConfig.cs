using System;

namespace EB.Sparx
{
	// Token: 0x0200057E RID: 1406
	public class PerformanceConfig
	{
		// Token: 0x040017AA RID: 6058
		public PerformanceConfig.DataLoaded DataLoadedHandler;

		// Token: 0x040017AB RID: 6059
		public PerformanceConfig.GetPlatform GetPlatformHandler;

		// Token: 0x0200092D RID: 2349
		// (Invoke) Token: 0x06003C85 RID: 15493
		public delegate void DataLoaded(object data);

		// Token: 0x0200092E RID: 2350
		// (Invoke) Token: 0x06003C89 RID: 15497
		public delegate int GetPlatform();
	}
}
