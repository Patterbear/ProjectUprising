using System;
using UnityEngine;

namespace ChartboostSDK
{
	// Token: 0x0200026F RID: 623
	public class CBExternal
	{
		// Token: 0x06000B9A RID: 2970 RVA: 0x000265B4 File Offset: 0x000247B4
		public static void Log(string message)
		{
			if (CBSettings.isLogging() && Debug.isDebugBuild)
			{
				Debug.Log(CBExternal._logTag + "/" + message);
			}
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x000265E0 File Offset: 0x000247E0
		private static bool checkInitialized()
		{
			if (CBExternal.initialized)
			{
				return true;
			}
			Debug.LogError("The Chartboost SDK needs to be initialized before we can show any ads");
			return false;
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x000265FC File Offset: 0x000247FC
		public static void init()
		{
			string selectAndroidAppId = CBSettings.getSelectAndroidAppId();
			string selectAndroidAppSecret = CBSettings.getSelectAndroidAppSecret();
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.chartboost.sdk.unity.CBPlugin"))
			{
				CBExternal._plugin = androidJavaClass.CallStatic<AndroidJavaObject>("instance", new object[0]);
			}
			CBExternal._plugin.Call("init", new object[]
			{
				selectAndroidAppId,
				selectAndroidAppSecret
			});
			CBExternal.initialized = true;
			CBExternal.Log("Android : init");
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x00026694 File Offset: 0x00024894
		public static void cacheInterstitial(CBLocation location)
		{
			if (!CBExternal.checkInitialized())
			{
				return;
			}
			if (location == null)
			{
				Debug.LogError("Chartboost SDK: location passed is null cannot perform the operation requested");
				return;
			}
			CBExternal._plugin.Call("cacheInterstitial", new object[]
			{
				location.ToString()
			});
			CBExternal.Log("Android : cacheInterstitial at location = " + location.ToString());
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x000266F0 File Offset: 0x000248F0
		public static bool hasInterstitial(CBLocation location)
		{
			if (!CBExternal.checkInitialized())
			{
				return false;
			}
			if (location == null)
			{
				Debug.LogError("Chartboost SDK: location passed is null cannot perform the operation requested");
				return false;
			}
			CBExternal.Log("Android : hasInterstitial at location = " + location.ToString());
			return CBExternal._plugin.Call<bool>("hasInterstitial", new object[]
			{
				location.ToString()
			});
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x00026750 File Offset: 0x00024950
		public static void showInterstitial(CBLocation location)
		{
			if (!CBExternal.checkInitialized())
			{
				return;
			}
			if (location == null)
			{
				Debug.LogError("Chartboost SDK: location passed is null cannot perform the operation requested");
				return;
			}
			CBExternal._plugin.Call("showInterstitial", new object[]
			{
				location.ToString()
			});
			CBExternal.Log("Android : showInterstitial at location = " + location.ToString());
		}

		// Token: 0x06000BA0 RID: 2976 RVA: 0x000267AC File Offset: 0x000249AC
		public static void cacheMoreApps(CBLocation location)
		{
			if (!CBExternal.checkInitialized())
			{
				return;
			}
			if (location == null)
			{
				Debug.LogError("Chartboost SDK: location passed is null cannot perform the operation requested");
				return;
			}
			CBExternal._plugin.Call("cacheMoreApps", new object[]
			{
				location.ToString()
			});
			CBExternal.Log("Android : cacheMoreApps at location = " + location.ToString());
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x00026808 File Offset: 0x00024A08
		public static bool hasMoreApps(CBLocation location)
		{
			if (!CBExternal.checkInitialized())
			{
				return false;
			}
			if (location == null)
			{
				Debug.LogError("Chartboost SDK: location passed is null cannot perform the operation requested");
				return false;
			}
			CBExternal.Log("Android : hasMoreApps at location = " + location.ToString());
			return CBExternal._plugin.Call<bool>("hasMoreApps", new object[]
			{
				location.ToString()
			});
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x00026868 File Offset: 0x00024A68
		public static void showMoreApps(CBLocation location)
		{
			if (!CBExternal.checkInitialized())
			{
				return;
			}
			if (location == null)
			{
				Debug.LogError("Chartboost SDK: location passed is null cannot perform the operation requested");
				return;
			}
			CBExternal._plugin.Call("showMoreApps", new object[]
			{
				location.ToString()
			});
			CBExternal.Log("Android : showMoreApps at location = " + location.ToString());
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x000268C4 File Offset: 0x00024AC4
		public static void cacheInPlay(CBLocation location)
		{
			if (!CBExternal.checkInitialized())
			{
				return;
			}
			if (location == null)
			{
				Debug.LogError("Chartboost SDK: location passed is null cannot perform the operation requested");
				return;
			}
			CBExternal._plugin.Call("cacheInPlay", new object[]
			{
				location.ToString()
			});
			CBExternal.Log("Android : cacheInPlay at location = " + location.ToString());
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x00026920 File Offset: 0x00024B20
		public static bool hasInPlay(CBLocation location)
		{
			if (!CBExternal.checkInitialized())
			{
				return false;
			}
			if (location == null)
			{
				Debug.LogError("Chartboost SDK: location passed is null cannot perform the operation requested");
				return false;
			}
			CBExternal.Log("Android : hasInPlay at location = " + location.ToString());
			return CBExternal._plugin.Call<bool>("hasCachedInPlay", new object[]
			{
				location.ToString()
			});
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x00026980 File Offset: 0x00024B80
		public static CBInPlay getInPlay(CBLocation location)
		{
			CBExternal.Log("Android : getInPlay at location = " + location.ToString());
			if (!CBExternal.checkInitialized())
			{
				return null;
			}
			if (location == null)
			{
				Debug.LogError("Chartboost SDK: location passed is null cannot perform the operation requested");
				return null;
			}
			CBInPlay result;
			try
			{
				AndroidJavaObject inPlayAd = CBExternal._plugin.Call<AndroidJavaObject>("getInPlay", new object[]
				{
					location.ToString()
				});
				CBInPlay cbinPlay = new CBInPlay(inPlayAd, CBExternal._plugin);
				result = cbinPlay;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x00026A24 File Offset: 0x00024C24
		public static void cacheRewardedVideo(CBLocation location)
		{
			if (!CBExternal.checkInitialized())
			{
				return;
			}
			if (location == null)
			{
				Debug.LogError("Chartboost SDK: location passed is null cannot perform the operation requested");
				return;
			}
			CBExternal._plugin.Call("cacheRewardedVideo", new object[]
			{
				location.ToString()
			});
			CBExternal.Log("Android : cacheRewardedVideo at location = " + location.ToString());
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x00026A80 File Offset: 0x00024C80
		public static bool hasRewardedVideo(CBLocation location)
		{
			if (!CBExternal.checkInitialized())
			{
				return false;
			}
			if (location == null)
			{
				Debug.LogError("Chartboost SDK: location passed is null cannot perform the operation requested");
				return false;
			}
			CBExternal.Log("Android : hasRewardedVideo at location = " + location.ToString());
			return CBExternal._plugin.Call<bool>("hasRewardedVideo", new object[]
			{
				location.ToString()
			});
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x00026AE0 File Offset: 0x00024CE0
		public static void showRewardedVideo(CBLocation location)
		{
			if (!CBExternal.checkInitialized())
			{
				return;
			}
			if (location == null)
			{
				Debug.LogError("Chartboost SDK: location passed is null cannot perform the operation requested");
				return;
			}
			CBExternal._plugin.Call("showRewardedVideo", new object[]
			{
				location.ToString()
			});
			CBExternal.Log("Android : showRewardedVideo at location = " + location.ToString());
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x00026B3C File Offset: 0x00024D3C
		public static void chartBoostShouldDisplayInterstitialCallbackResult(bool result)
		{
			if (!CBExternal.checkInitialized())
			{
				return;
			}
			CBExternal._plugin.Call("chartBoostShouldDisplayInterstitialCallbackResult", new object[]
			{
				result
			});
			CBExternal.Log("Android : chartBoostShouldDisplayInterstitialCallbackResult");
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x00026B74 File Offset: 0x00024D74
		public static void chartBoostShouldDisplayRewardedVideoCallbackResult(bool result)
		{
			if (!CBExternal.checkInitialized())
			{
				return;
			}
			CBExternal._plugin.Call("chartBoostShouldDisplayRewardedVideoCallbackResult", new object[]
			{
				result
			});
			CBExternal.Log("Android : chartBoostShouldDisplayRewardedVideoCallbackResult");
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x00026BAC File Offset: 0x00024DAC
		public static void chartBoostShouldDisplayMoreAppsCallbackResult(bool result)
		{
			if (!CBExternal.checkInitialized())
			{
				return;
			}
			CBExternal._plugin.Call("chartBoostShouldDisplayMoreAppsCallbackResult", new object[]
			{
				result
			});
			CBExternal.Log("Android : chartBoostShouldDisplayMoreAppsCallbackResult");
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x00026BE4 File Offset: 0x00024DE4
		public static void didPassAgeGate(bool pass)
		{
			CBExternal._plugin.Call("didPassAgeGate", new object[]
			{
				pass
			});
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x00026C04 File Offset: 0x00024E04
		public static void setShouldPauseClickForConfirmation(bool shouldPause)
		{
			CBExternal._plugin.Call("setShouldPauseClickForConfirmation", new object[]
			{
				shouldPause
			});
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x00026C24 File Offset: 0x00024E24
		public static string getCustomId()
		{
			return CBExternal._plugin.Call<string>("getCustomId", new object[0]);
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x00026C3C File Offset: 0x00024E3C
		public static void setCustomId(string customId)
		{
			CBExternal._plugin.Call("setCustomId", new object[]
			{
				customId
			});
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x00026C58 File Offset: 0x00024E58
		public static bool getAutoCacheAds()
		{
			return CBExternal._plugin.Call<bool>("getAutoCacheAds", new object[0]);
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x00026C70 File Offset: 0x00024E70
		public static void setAutoCacheAds(bool autoCacheAds)
		{
			CBExternal._plugin.Call("setAutoCacheAds", new object[]
			{
				autoCacheAds
			});
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x00026C90 File Offset: 0x00024E90
		public static void setShouldRequestInterstitialsInFirstSession(bool shouldRequest)
		{
			CBExternal._plugin.Call("setShouldRequestInterstitialsInFirstSession", new object[]
			{
				shouldRequest
			});
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x00026CB0 File Offset: 0x00024EB0
		public static void setShouldDisplayLoadingViewForMoreApps(bool shouldDisplay)
		{
			CBExternal._plugin.Call("setShouldDisplayLoadingViewForMoreApps", new object[]
			{
				shouldDisplay
			});
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x00026CD0 File Offset: 0x00024ED0
		public static void setShouldPrefetchVideoContent(bool shouldPrefetch)
		{
			CBExternal._plugin.Call("setShouldPrefetchVideoContent", new object[]
			{
				shouldPrefetch
			});
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x00026CF0 File Offset: 0x00024EF0
		public static void setGameObjectName(string name)
		{
			CBExternal._plugin.Call("setGameObjectName", new object[]
			{
				name
			});
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x00026D0C File Offset: 0x00024F0C
		public static void pause(bool paused)
		{
			if (!CBExternal.checkInitialized())
			{
				return;
			}
			CBExternal._plugin.Call("pause", new object[]
			{
				paused
			});
			CBExternal.Log("Android : pause");
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x00026D44 File Offset: 0x00024F44
		public static void destroy()
		{
			if (!CBExternal.checkInitialized())
			{
				return;
			}
			CBExternal._plugin.Call("destroy", new object[0]);
			CBExternal.initialized = false;
			CBExternal.Log("Android : destroy");
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x00026D84 File Offset: 0x00024F84
		public static bool onBackPressed()
		{
			if (!CBExternal.checkInitialized())
			{
				return false;
			}
			bool result = CBExternal._plugin.Call<bool>("onBackPressed", new object[0]);
			CBExternal.Log("Android : onBackPressed");
			return result;
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x00026DC0 File Offset: 0x00024FC0
		public static void trackInAppGooglePlayPurchaseEvent(string title, string description, string price, string currency, string productID, string purchaseData, string purchaseSignature)
		{
			CBExternal.Log("Android: trackInAppGooglePlayPurchaseEvent");
			CBExternal._plugin.Call("trackInAppGooglePlayPurchaseEvent", new object[]
			{
				title,
				description,
				price,
				currency,
				productID,
				purchaseData,
				purchaseSignature
			});
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x00026E0C File Offset: 0x0002500C
		public static void trackInAppAmazonStorePurchaseEvent(string title, string description, string price, string currency, string productID, string userID, string purchaseToken)
		{
			CBExternal.Log("Android: trackInAppAmazonStorePurchaseEvent");
			CBExternal._plugin.Call("trackInAppAmazonStorePurchaseEvent", new object[]
			{
				title,
				description,
				price,
				currency,
				productID,
				userID,
				purchaseToken
			});
		}

		// Token: 0x04000823 RID: 2083
		private static bool initialized;

		// Token: 0x04000824 RID: 2084
		private static string _logTag = "ChartboostSDK";

		// Token: 0x04000825 RID: 2085
		private static AndroidJavaObject _plugin;
	}
}
