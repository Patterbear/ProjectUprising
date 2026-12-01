using System;
using UnityEngine;

namespace com.adjust.sdk
{
	// Token: 0x02000009 RID: 9
	public class Adjust : MonoBehaviour
	{
		// Token: 0x06000072 RID: 114 RVA: 0x000036E4 File Offset: 0x000018E4
		private void Awake()
		{
			if (!this.startManually)
			{
				AdjustConfig adjustConfig = new AdjustConfig(this.appToken, this.environment);
				adjustConfig.setLogLevel(this.logLevel);
				adjustConfig.setEventBufferingEnabled(this.eventBuffering);
				if (this.printAttribution)
				{
					adjustConfig.setAttributionChangedDelegate(new Action<AdjustAttribution>(this.responseDelegate), "Adjust");
				}
				Adjust.start(adjustConfig);
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00003750 File Offset: 0x00001950
		private void OnApplicationPause(bool pauseStatus)
		{
			if (Adjust.instance == null)
			{
				return;
			}
			if (pauseStatus)
			{
				Adjust.instance.onPause();
			}
			else
			{
				Adjust.instance.onResume();
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00003788 File Offset: 0x00001988
		public static void start(AdjustConfig adjustConfig)
		{
			if (Adjust.instance != null)
			{
				Debug.Log("adjust: Error, SDK already started.");
				return;
			}
			if (adjustConfig == null)
			{
				Debug.Log("adjust: Missing config to start.");
				return;
			}
			Adjust.instance = new AdjustAndroid();
			if (Adjust.instance == null)
			{
				Debug.Log("adjust: SDK can only be used in Android, iOS, Windows Phone 8 or Windows Store apps.");
				return;
			}
			adjustConfig.setSdkPrefix("unity4.0.0");
			Adjust.attributionChangedDelegate = adjustConfig.getAttributionChangedDelegate();
			Adjust.instance.start(adjustConfig);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000037FC File Offset: 0x000019FC
		public static void trackEvent(AdjustEvent adjustEvent)
		{
			if (Adjust.instance == null)
			{
				Debug.Log("adjust: SDK not started. Start it manually using the 'appDidLaunch' method.");
				return;
			}
			if (adjustEvent == null)
			{
				Debug.Log("adjust: Missing event to track.");
				return;
			}
			Adjust.instance.trackEvent(adjustEvent);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00003830 File Offset: 0x00001A30
		public static void setEnabled(bool enabled)
		{
			if (Adjust.instance == null)
			{
				Debug.Log("adjust: SDK not started. Start it manually using the 'appDidLaunch' method.");
				return;
			}
			Adjust.instance.setEnabled(enabled);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00003860 File Offset: 0x00001A60
		public static bool isEnabled()
		{
			if (Adjust.instance == null)
			{
				Debug.Log("adjust: SDK not started. Start it manually using the 'appDidLaunch' method.");
				return false;
			}
			return Adjust.instance.isEnabled();
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00003890 File Offset: 0x00001A90
		public static void setOfflineMode(bool enabled)
		{
			if (Adjust.instance == null)
			{
				Debug.Log("adjust: SDK not started. Start it manually using the 'appDidLaunch' method.");
				return;
			}
			Adjust.instance.setOfflineMode(enabled);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x000038C0 File Offset: 0x00001AC0
		public void getNativeMessage(string sAttributionData)
		{
			Adjust.runAttributionChangedDelegate(sAttributionData);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x000038C8 File Offset: 0x00001AC8
		public static void runAttributionChangedDelegate(string stringAttributionData)
		{
			if (Adjust.instance == null)
			{
				Debug.Log("adjust: SDK not started. Start it manually using the 'appDidLaunch' method.");
				return;
			}
			if (Adjust.attributionChangedDelegate == null)
			{
				Debug.Log("adjust: Attribution changed delegate was not set.");
				return;
			}
			AdjustAttribution obj = new AdjustAttribution(stringAttributionData);
			Adjust.attributionChangedDelegate(obj);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00003914 File Offset: 0x00001B14
		private void responseDelegate(AdjustAttribution responseData)
		{
			Debug.Log("Attribution changed!");
			if (responseData.trackerName != null)
			{
				Debug.Log("trackerName " + responseData.trackerName);
			}
			if (responseData.trackerToken != null)
			{
				Debug.Log("trackerToken " + responseData.trackerToken);
			}
			if (responseData.network != null)
			{
				Debug.Log("network " + responseData.network);
			}
			if (responseData.campaign != null)
			{
				Debug.Log("campaign " + responseData.campaign);
			}
			if (responseData.adgroup != null)
			{
				Debug.Log("adgroup " + responseData.adgroup);
			}
			if (responseData.creative != null)
			{
				Debug.Log("creative " + responseData.creative);
			}
		}

		// Token: 0x0400000E RID: 14
		private const string sdkPrefix = "unity4.0.0";

		// Token: 0x0400000F RID: 15
		private const string errorMessage = "adjust: SDK not started. Start it manually using the 'appDidLaunch' method.";

		// Token: 0x04000010 RID: 16
		private static IAdjust instance;

		// Token: 0x04000011 RID: 17
		private static Action<AdjustAttribution> attributionChangedDelegate;

		// Token: 0x04000012 RID: 18
		public bool startManually;

		// Token: 0x04000013 RID: 19
		public bool eventBuffering;

		// Token: 0x04000014 RID: 20
		public bool printAttribution;

		// Token: 0x04000015 RID: 21
		public string appToken = "{Your App Token}";

		// Token: 0x04000016 RID: 22
		public AdjustLogLevel logLevel = AdjustLogLevel.Info;

		// Token: 0x04000017 RID: 23
		public AdjustEnvironment environment;
	}
}
