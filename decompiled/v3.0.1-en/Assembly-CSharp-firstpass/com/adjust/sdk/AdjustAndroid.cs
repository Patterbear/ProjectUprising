using System;
using UnityEngine;

namespace com.adjust.sdk
{
	// Token: 0x0200000D RID: 13
	public class AdjustAndroid : IAdjust
	{
		// Token: 0x0600007D RID: 125 RVA: 0x000039F4 File Offset: 0x00001BF4
		public AdjustAndroid()
		{
			this.ajcAdjust = new AndroidJavaClass("com.adjust.sdk.Adjust");
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			this.ajoCurrentActivity = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00003A34 File Offset: 0x00001C34
		public void onPause()
		{
			this.ajcAdjust.CallStatic("onPause", new object[0]);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00003A4C File Offset: 0x00001C4C
		public void onResume()
		{
			this.ajcAdjust.CallStatic("onResume", new object[0]);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00003A64 File Offset: 0x00001C64
		public void start(AdjustConfig adjustConfig)
		{
			AndroidJavaObject androidJavaObject = (adjustConfig.environment != AdjustEnvironment.Sandbox) ? new AndroidJavaClass("com.adjust.sdk.AdjustConfig").GetStatic<AndroidJavaObject>("ENVIRONMENT_PRODUCTION") : new AndroidJavaClass("com.adjust.sdk.AdjustConfig").GetStatic<AndroidJavaObject>("ENVIRONMENT_SANDBOX");
			AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("com.adjust.sdk.AdjustConfig", new object[]
			{
				this.ajoCurrentActivity,
				adjustConfig.appToken,
				androidJavaObject
			});
			AdjustLogLevel? logLevel = adjustConfig.logLevel;
			if (logLevel != null)
			{
				AndroidJavaObject @static = new AndroidJavaClass("com.adjust.sdk.LogLevel").GetStatic<AndroidJavaObject>(adjustConfig.logLevel.ToString().ToUpper());
				if (@static != null)
				{
					androidJavaObject2.Call("setLogLevel", new object[]
					{
						@static
					});
				}
			}
			if (adjustConfig.attributionChangedDelegate != null)
			{
				this.onAttributionChangedListener = new AdjustAndroid.AttributionChangeListener(adjustConfig.attributionChangedDelegate);
				androidJavaObject2.Call("setOnAttributionChangedListener", new object[]
				{
					this.onAttributionChangedListener
				});
			}
			androidJavaObject2.Call("setSdkPrefix", new object[]
			{
				adjustConfig.sdkPrefix
			});
			this.ajcAdjust.CallStatic("onCreate", new object[]
			{
				androidJavaObject2
			});
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00003B8C File Offset: 0x00001D8C
		public void trackEvent(AdjustEvent adjustEvent)
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.adjust.sdk.AdjustEvent", new object[]
			{
				adjustEvent.eventToken
			});
			double? revenue = adjustEvent.revenue;
			if (revenue != null && adjustEvent.currency != null)
			{
				AndroidJavaObject androidJavaObject2 = androidJavaObject;
				string methodName = "setRevenue";
				object[] array = new object[2];
				int num = 0;
				double? revenue2 = adjustEvent.revenue;
				array[num] = revenue2.Value;
				array[1] = adjustEvent.currency;
				androidJavaObject2.Call(methodName, array);
			}
			if (adjustEvent.callbackList != null)
			{
				for (int i = 0; i < adjustEvent.callbackList.Count; i += 2)
				{
					string text = adjustEvent.callbackList[i];
					string text2 = adjustEvent.callbackList[i + 1];
					androidJavaObject.Call("addCallbackParameter", new object[]
					{
						text,
						text2
					});
				}
			}
			if (adjustEvent.partnerList != null)
			{
				for (int j = 0; j < adjustEvent.partnerList.Count; j += 2)
				{
					string text3 = adjustEvent.partnerList[j];
					string text4 = adjustEvent.partnerList[j + 1];
					androidJavaObject.Call("addPartnerParameter", new object[]
					{
						text3,
						text4
					});
				}
			}
			this.ajcAdjust.CallStatic("trackEvent", new object[]
			{
				androidJavaObject
			});
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00003CE0 File Offset: 0x00001EE0
		public bool isEnabled()
		{
			AndroidJavaObject ajo = this.ajcAdjust.CallStatic<AndroidJavaObject>("isEnabled", new object[0]);
			bool? flag = this.ConvertBoolFromJava(ajo);
			return flag != null && flag.Value;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00003D28 File Offset: 0x00001F28
		public void setEnabled(bool enabled)
		{
			this.ajcAdjust.CallStatic("setEnabled", new object[]
			{
				this.ConvertBoolToJava(enabled)
			});
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00003D58 File Offset: 0x00001F58
		public void setOfflineMode(bool enabled)
		{
			this.ajcAdjust.CallStatic("setOfflineMode", new object[]
			{
				this.ConvertBoolToJava(enabled)
			});
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00003D88 File Offset: 0x00001F88
		private AndroidJavaObject ConvertBoolToJava(bool value)
		{
			return new AndroidJavaObject("java.lang.Boolean", new object[]
			{
				value.ToString().ToLower()
			});
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00003DB8 File Offset: 0x00001FB8
		private bool? ConvertBoolFromJava(AndroidJavaObject ajo)
		{
			if (ajo == null)
			{
				return null;
			}
			string value = ajo.Call<string>("toString", new object[0]);
			bool? result;
			try
			{
				result = new bool?(Convert.ToBoolean(value));
			}
			catch (FormatException)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x04000022 RID: 34
		private AndroidJavaClass ajcAdjust;

		// Token: 0x04000023 RID: 35
		private AndroidJavaObject ajoCurrentActivity;

		// Token: 0x04000024 RID: 36
		private AdjustAndroid.AttributionChangeListener onAttributionChangedListener;

		// Token: 0x0200000E RID: 14
		private class AttributionChangeListener : AndroidJavaProxy
		{
			// Token: 0x06000087 RID: 135 RVA: 0x00003E30 File Offset: 0x00002030
			public AttributionChangeListener(Action<AdjustAttribution> pCallback) : base("com.adjust.sdk.OnAttributionChangedListener")
			{
				this.callback = pCallback;
			}

			// Token: 0x06000088 RID: 136 RVA: 0x00003E44 File Offset: 0x00002044
			public void onAttributionChanged(AndroidJavaObject attribution)
			{
				AdjustAttribution adjustAttribution = new AdjustAttribution();
				adjustAttribution.trackerName = attribution.Get<string>("trackerName");
				adjustAttribution.trackerToken = attribution.Get<string>("trackerToken");
				adjustAttribution.network = attribution.Get<string>("network");
				adjustAttribution.campaign = attribution.Get<string>("campaign");
				adjustAttribution.adgroup = attribution.Get<string>("adgroup");
				adjustAttribution.creative = attribution.Get<string>("creative");
				if (this.callback != null)
				{
					this.callback(adjustAttribution);
				}
			}

			// Token: 0x04000025 RID: 37
			private Action<AdjustAttribution> callback;
		}
	}
}
