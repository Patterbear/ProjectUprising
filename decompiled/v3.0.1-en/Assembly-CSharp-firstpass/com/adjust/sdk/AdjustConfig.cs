using System;

namespace com.adjust.sdk
{
	// Token: 0x02000012 RID: 18
	public class AdjustConfig
	{
		// Token: 0x060000B4 RID: 180 RVA: 0x00004324 File Offset: 0x00002524
		public AdjustConfig(string appToken, AdjustEnvironment environment)
		{
			this.sceneName = string.Empty;
			this.appToken = appToken;
			this.environment = environment;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00004348 File Offset: 0x00002548
		public void setSdkPrefix(string sdkPrefix)
		{
			this.sdkPrefix = sdkPrefix;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00004354 File Offset: 0x00002554
		public void setLogLevel(AdjustLogLevel logLevel)
		{
			this.logLevel = new AdjustLogLevel?(logLevel);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00004364 File Offset: 0x00002564
		public void setDefaultTracker(string defaultTracker)
		{
			this.defaultTracker = defaultTracker;
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00004370 File Offset: 0x00002570
		public void setEventBufferingEnabled(bool eventBufferingEnabled)
		{
			this.eventBufferingEnabled = new bool?(eventBufferingEnabled);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00004380 File Offset: 0x00002580
		public void setAttributionChangedDelegate(Action<AdjustAttribution> attributionChangedDelegate, string sceneName = "Adjust")
		{
			this.attributionChangedDelegate = attributionChangedDelegate;
			this.sceneName = sceneName;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00004390 File Offset: 0x00002590
		public Action<AdjustAttribution> getAttributionChangedDelegate()
		{
			return this.attributionChangedDelegate;
		}

		// Token: 0x0400003D RID: 61
		internal string appToken;

		// Token: 0x0400003E RID: 62
		internal string sceneName;

		// Token: 0x0400003F RID: 63
		internal string sdkPrefix;

		// Token: 0x04000040 RID: 64
		internal string defaultTracker;

		// Token: 0x04000041 RID: 65
		internal bool? eventBufferingEnabled;

		// Token: 0x04000042 RID: 66
		internal AdjustLogLevel? logLevel;

		// Token: 0x04000043 RID: 67
		internal AdjustEnvironment environment;

		// Token: 0x04000044 RID: 68
		internal Action<AdjustAttribution> attributionChangedDelegate;
	}
}
