using System;
using System.Collections;
using UnityEngine;

namespace ChartboostSDK
{
	// Token: 0x02000278 RID: 632
	public class Chartboost : MonoBehaviour
	{
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000BF4 RID: 3060 RVA: 0x00027E84 File Offset: 0x00026084
		// (remove) Token: 0x06000BF5 RID: 3061 RVA: 0x00027E9C File Offset: 0x0002609C
		public static event Func<CBLocation, bool> shouldDisplayInterstitial;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000BF6 RID: 3062 RVA: 0x00027EB4 File Offset: 0x000260B4
		// (remove) Token: 0x06000BF7 RID: 3063 RVA: 0x00027ECC File Offset: 0x000260CC
		public static event Action<CBLocation> didDisplayInterstitial;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000BF8 RID: 3064 RVA: 0x00027EE4 File Offset: 0x000260E4
		// (remove) Token: 0x06000BF9 RID: 3065 RVA: 0x00027EFC File Offset: 0x000260FC
		public static event Action<CBLocation> didCacheInterstitial;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000BFA RID: 3066 RVA: 0x00027F14 File Offset: 0x00026114
		// (remove) Token: 0x06000BFB RID: 3067 RVA: 0x00027F2C File Offset: 0x0002612C
		public static event Action<CBLocation> didClickInterstitial;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000BFC RID: 3068 RVA: 0x00027F44 File Offset: 0x00026144
		// (remove) Token: 0x06000BFD RID: 3069 RVA: 0x00027F5C File Offset: 0x0002615C
		public static event Action<CBLocation> didCloseInterstitial;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000BFE RID: 3070 RVA: 0x00027F74 File Offset: 0x00026174
		// (remove) Token: 0x06000BFF RID: 3071 RVA: 0x00027F8C File Offset: 0x0002618C
		public static event Action<CBLocation> didDismissInterstitial;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000C00 RID: 3072 RVA: 0x00027FA4 File Offset: 0x000261A4
		// (remove) Token: 0x06000C01 RID: 3073 RVA: 0x00027FBC File Offset: 0x000261BC
		public static event Action<CBLocation, CBImpressionError> didFailToLoadInterstitial;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06000C02 RID: 3074 RVA: 0x00027FD4 File Offset: 0x000261D4
		// (remove) Token: 0x06000C03 RID: 3075 RVA: 0x00027FEC File Offset: 0x000261EC
		public static event Action<CBLocation, CBImpressionError> didFailToRecordClick;

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000C04 RID: 3076 RVA: 0x00028004 File Offset: 0x00026204
		// (remove) Token: 0x06000C05 RID: 3077 RVA: 0x0002801C File Offset: 0x0002621C
		public static event Func<CBLocation, bool> shouldDisplayMoreApps;

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06000C06 RID: 3078 RVA: 0x00028034 File Offset: 0x00026234
		// (remove) Token: 0x06000C07 RID: 3079 RVA: 0x0002804C File Offset: 0x0002624C
		public static event Action<CBLocation> didDisplayMoreApps;

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06000C08 RID: 3080 RVA: 0x00028064 File Offset: 0x00026264
		// (remove) Token: 0x06000C09 RID: 3081 RVA: 0x0002807C File Offset: 0x0002627C
		public static event Action<CBLocation> didCacheMoreApps;

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06000C0A RID: 3082 RVA: 0x00028094 File Offset: 0x00026294
		// (remove) Token: 0x06000C0B RID: 3083 RVA: 0x000280AC File Offset: 0x000262AC
		public static event Action<CBLocation> didClickMoreApps;

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x06000C0C RID: 3084 RVA: 0x000280C4 File Offset: 0x000262C4
		// (remove) Token: 0x06000C0D RID: 3085 RVA: 0x000280DC File Offset: 0x000262DC
		public static event Action<CBLocation> didCloseMoreApps;

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06000C0E RID: 3086 RVA: 0x000280F4 File Offset: 0x000262F4
		// (remove) Token: 0x06000C0F RID: 3087 RVA: 0x0002810C File Offset: 0x0002630C
		public static event Action<CBLocation> didDismissMoreApps;

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06000C10 RID: 3088 RVA: 0x00028124 File Offset: 0x00026324
		// (remove) Token: 0x06000C11 RID: 3089 RVA: 0x0002813C File Offset: 0x0002633C
		public static event Action<CBLocation, CBImpressionError> didFailToLoadMoreApps;

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06000C12 RID: 3090 RVA: 0x00028154 File Offset: 0x00026354
		// (remove) Token: 0x06000C13 RID: 3091 RVA: 0x0002816C File Offset: 0x0002636C
		public static event Func<CBLocation, bool> shouldDisplayRewardedVideo;

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x06000C14 RID: 3092 RVA: 0x00028184 File Offset: 0x00026384
		// (remove) Token: 0x06000C15 RID: 3093 RVA: 0x0002819C File Offset: 0x0002639C
		public static event Action<CBLocation> didDisplayRewardedVideo;

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x06000C16 RID: 3094 RVA: 0x000281B4 File Offset: 0x000263B4
		// (remove) Token: 0x06000C17 RID: 3095 RVA: 0x000281CC File Offset: 0x000263CC
		public static event Action<CBLocation> didCacheRewardedVideo;

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06000C18 RID: 3096 RVA: 0x000281E4 File Offset: 0x000263E4
		// (remove) Token: 0x06000C19 RID: 3097 RVA: 0x000281FC File Offset: 0x000263FC
		public static event Action<CBLocation> didClickRewardedVideo;

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x06000C1A RID: 3098 RVA: 0x00028214 File Offset: 0x00026414
		// (remove) Token: 0x06000C1B RID: 3099 RVA: 0x0002822C File Offset: 0x0002642C
		public static event Action<CBLocation> didCloseRewardedVideo;

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06000C1C RID: 3100 RVA: 0x00028244 File Offset: 0x00026444
		// (remove) Token: 0x06000C1D RID: 3101 RVA: 0x0002825C File Offset: 0x0002645C
		public static event Action<CBLocation> didDismissRewardedVideo;

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06000C1E RID: 3102 RVA: 0x00028274 File Offset: 0x00026474
		// (remove) Token: 0x06000C1F RID: 3103 RVA: 0x0002828C File Offset: 0x0002648C
		public static event Action<CBLocation, int> didCompleteRewardedVideo;

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x06000C20 RID: 3104 RVA: 0x000282A4 File Offset: 0x000264A4
		// (remove) Token: 0x06000C21 RID: 3105 RVA: 0x000282BC File Offset: 0x000264BC
		public static event Action<CBLocation, CBImpressionError> didFailToLoadRewardedVideo;

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x06000C22 RID: 3106 RVA: 0x000282D4 File Offset: 0x000264D4
		// (remove) Token: 0x06000C23 RID: 3107 RVA: 0x000282EC File Offset: 0x000264EC
		public static event Action<CBLocation> didCacheInPlay;

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x06000C24 RID: 3108 RVA: 0x00028304 File Offset: 0x00026504
		// (remove) Token: 0x06000C25 RID: 3109 RVA: 0x0002831C File Offset: 0x0002651C
		public static event Action<CBLocation, CBImpressionError> didFailToLoadInPlay;

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x06000C26 RID: 3110 RVA: 0x00028334 File Offset: 0x00026534
		// (remove) Token: 0x06000C27 RID: 3111 RVA: 0x0002834C File Offset: 0x0002654C
		public static event Action<CBLocation> willDisplayVideo;

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x06000C28 RID: 3112 RVA: 0x00028364 File Offset: 0x00026564
		// (remove) Token: 0x06000C29 RID: 3113 RVA: 0x0002837C File Offset: 0x0002657C
		public static event Action didPauseClickForConfirmation;

		// Token: 0x06000C2A RID: 3114 RVA: 0x00028394 File Offset: 0x00026594
		public static void cacheInterstitial(CBLocation location)
		{
			CBExternal.cacheInterstitial(location);
		}

		// Token: 0x06000C2B RID: 3115 RVA: 0x0002839C File Offset: 0x0002659C
		public static bool hasInterstitial(CBLocation location)
		{
			return CBExternal.hasInterstitial(location);
		}

		// Token: 0x06000C2C RID: 3116 RVA: 0x000283A4 File Offset: 0x000265A4
		public static void showInterstitial(CBLocation location)
		{
			CBExternal.showInterstitial(location);
		}

		// Token: 0x06000C2D RID: 3117 RVA: 0x000283AC File Offset: 0x000265AC
		public static void cacheMoreApps(CBLocation location)
		{
			CBExternal.cacheMoreApps(location);
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x000283B4 File Offset: 0x000265B4
		public static bool hasMoreApps(CBLocation location)
		{
			return CBExternal.hasMoreApps(location);
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x000283BC File Offset: 0x000265BC
		public static void showMoreApps(CBLocation location)
		{
			CBExternal.showMoreApps(location);
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x000283C4 File Offset: 0x000265C4
		public static void cacheRewardedVideo(CBLocation location)
		{
			CBExternal.cacheRewardedVideo(location);
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x000283CC File Offset: 0x000265CC
		public static bool hasRewardedVideo(CBLocation location)
		{
			return CBExternal.hasRewardedVideo(location);
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x000283D4 File Offset: 0x000265D4
		public static void showRewardedVideo(CBLocation location)
		{
			CBExternal.showRewardedVideo(location);
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x000283DC File Offset: 0x000265DC
		public static void cacheInPlay(CBLocation location)
		{
			CBExternal.cacheInPlay(location);
		}

		// Token: 0x06000C34 RID: 3124 RVA: 0x000283E4 File Offset: 0x000265E4
		public static bool hasInPlay(CBLocation location)
		{
			return CBExternal.hasInPlay(location);
		}

		// Token: 0x06000C35 RID: 3125 RVA: 0x000283EC File Offset: 0x000265EC
		public static CBInPlay getInPlay(CBLocation location)
		{
			return CBExternal.getInPlay(location);
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x000283F4 File Offset: 0x000265F4
		public static void didPassAgeGate(bool pass)
		{
			CBExternal.didPassAgeGate(pass);
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x000283FC File Offset: 0x000265FC
		public static void setShouldPauseClickForConfirmation(bool shouldPause)
		{
			CBExternal.setShouldPauseClickForConfirmation(shouldPause);
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x00028404 File Offset: 0x00026604
		public static string getCustomId()
		{
			return CBExternal.getCustomId();
		}

		// Token: 0x06000C39 RID: 3129 RVA: 0x0002840C File Offset: 0x0002660C
		public static void setCustomId(string customId)
		{
			CBExternal.setCustomId(customId);
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x00028414 File Offset: 0x00026614
		public static bool getAutoCacheAds()
		{
			return CBExternal.getAutoCacheAds();
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x0002841C File Offset: 0x0002661C
		public static void setAutoCacheAds(bool autoCacheAds)
		{
			CBExternal.setAutoCacheAds(autoCacheAds);
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x00028424 File Offset: 0x00026624
		public static void setShouldRequestInterstitialsInFirstSession(bool shouldRequest)
		{
			CBExternal.setShouldRequestInterstitialsInFirstSession(shouldRequest);
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x0002842C File Offset: 0x0002662C
		public static void setShouldDisplayLoadingViewForMoreApps(bool shouldDisplay)
		{
			CBExternal.setShouldDisplayLoadingViewForMoreApps(shouldDisplay);
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x00028434 File Offset: 0x00026634
		public static void setShouldPrefetchVideoContent(bool shouldPrefetch)
		{
			CBExternal.setShouldPrefetchVideoContent(shouldPrefetch);
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x0002843C File Offset: 0x0002663C
		public static void trackInAppGooglePlayPurchaseEvent(string title, string description, string price, string currency, string productID, string purchaseData, string purchaseSignature)
		{
			CBExternal.trackInAppGooglePlayPurchaseEvent(title, description, price, currency, productID, purchaseData, purchaseSignature);
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x00028450 File Offset: 0x00026650
		public static void trackInAppAmazonStorePurchaseEvent(string title, string description, string price, string currency, string productID, string userID, string purchaseToken)
		{
			CBExternal.trackInAppAmazonStorePurchaseEvent(title, description, price, currency, productID, userID, purchaseToken);
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x00028464 File Offset: 0x00026664
		private void Awake()
		{
			CBExternal.init();
			CBExternal.setGameObjectName(base.gameObject.name);
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x00028494 File Offset: 0x00026694
		private void Update()
		{
			if (Input.GetKeyUp(KeyCode.Escape) && CBExternal.onBackPressed())
			{
				return;
			}
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x000284B0 File Offset: 0x000266B0
		private void OnApplicationPause(bool paused)
		{
			CBExternal.pause(paused);
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x000284B8 File Offset: 0x000266B8
		private void OnDisable()
		{
			CBExternal.destroy();
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x000284C0 File Offset: 0x000266C0
		private static CBImpressionError impressionErrorFromInt(object errorObj)
		{
			bool flag = Application.platform == RuntimePlatform.IPhonePlayer;
			int num;
			try
			{
				num = Convert.ToInt32(errorObj);
			}
			catch
			{
				num = -1;
			}
			if (num < 0 || num > 9 || num == 7 || (flag && num == 8))
			{
				return CBImpressionError.Internal;
			}
			if (flag && num == 9)
			{
				return CBImpressionError.UserCancellation;
			}
			return (CBImpressionError)num;
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x00028540 File Offset: 0x00026740
		private void didFailToLoadInterstitialEvent(string dataString)
		{
			Hashtable hashtable = (Hashtable)CBJSON.Deserialize(dataString);
			CBImpressionError arg = Chartboost.impressionErrorFromInt(hashtable["errorCode"]);
			if (Chartboost.didFailToLoadInterstitial != null)
			{
				Chartboost.didFailToLoadInterstitial(CBLocation.locationFromName(hashtable["location"] as string), arg);
			}
		}

		// Token: 0x06000C47 RID: 3143 RVA: 0x00028594 File Offset: 0x00026794
		private void didDismissInterstitialEvent(string location)
		{
			Chartboost.doUnityPause(false);
			if (Chartboost.didDismissInterstitial != null)
			{
				Chartboost.didDismissInterstitial(CBLocation.locationFromName(location));
			}
		}

		// Token: 0x06000C48 RID: 3144 RVA: 0x000285C4 File Offset: 0x000267C4
		private void didClickInterstitialEvent(string location)
		{
			if (Chartboost.didClickInterstitial != null)
			{
				Chartboost.didClickInterstitial(CBLocation.locationFromName(location));
			}
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x000285E0 File Offset: 0x000267E0
		private void didCloseInterstitialEvent(string location)
		{
			if (Chartboost.didCloseInterstitial != null)
			{
				Chartboost.didCloseInterstitial(CBLocation.locationFromName(location));
			}
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x000285FC File Offset: 0x000267FC
		private void didCacheInterstitialEvent(string location)
		{
			if (Chartboost.didCacheInterstitial != null)
			{
				Chartboost.didCacheInterstitial(CBLocation.locationFromName(location));
			}
		}

		// Token: 0x06000C4B RID: 3147 RVA: 0x00028618 File Offset: 0x00026818
		private void shouldDisplayInterstitialEvent(string location)
		{
			bool flag = true;
			if (Chartboost.shouldDisplayInterstitial != null)
			{
				flag = Chartboost.shouldDisplayInterstitial(CBLocation.locationFromName(location));
			}
			CBExternal.chartBoostShouldDisplayInterstitialCallbackResult(flag);
			if (flag)
			{
				Chartboost.showInterstitial(CBLocation.locationFromName(location));
			}
		}

		// Token: 0x06000C4C RID: 3148 RVA: 0x0002865C File Offset: 0x0002685C
		public void didDisplayInterstitialEvent(string location)
		{
			if (Chartboost.didDisplayInterstitial != null)
			{
				Chartboost.doUnityPause(true);
				Chartboost.didDisplayInterstitial(CBLocation.locationFromName(location));
			}
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x0002868C File Offset: 0x0002688C
		private void didFailToLoadMoreAppsEvent(string dataString)
		{
			Hashtable hashtable = (Hashtable)CBJSON.Deserialize(dataString);
			CBImpressionError arg = Chartboost.impressionErrorFromInt(hashtable["errorCode"]);
			if (Chartboost.didFailToLoadMoreApps != null)
			{
				Chartboost.didFailToLoadMoreApps(CBLocation.locationFromName(hashtable["location"] as string), arg);
			}
		}

		// Token: 0x06000C4E RID: 3150 RVA: 0x000286E0 File Offset: 0x000268E0
		private void didDismissMoreAppsEvent(string location)
		{
			Chartboost.doUnityPause(false);
			if (Chartboost.didDismissMoreApps != null)
			{
				Chartboost.didDismissMoreApps(CBLocation.locationFromName(location));
			}
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x00028710 File Offset: 0x00026910
		private void didClickMoreAppsEvent(string location)
		{
			if (Chartboost.didClickMoreApps != null)
			{
				Chartboost.didClickMoreApps(CBLocation.locationFromName(location));
			}
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x0002872C File Offset: 0x0002692C
		private void didCloseMoreAppsEvent(string location)
		{
			if (Chartboost.didCloseMoreApps != null)
			{
				Chartboost.didCloseMoreApps(CBLocation.locationFromName(location));
			}
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x00028748 File Offset: 0x00026948
		private void didCacheMoreAppsEvent(string location)
		{
			if (Chartboost.didCacheMoreApps != null)
			{
				Chartboost.didCacheMoreApps(CBLocation.locationFromName(location));
			}
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x00028764 File Offset: 0x00026964
		private void shouldDisplayMoreAppsEvent(string location)
		{
			bool flag = true;
			if (Chartboost.shouldDisplayMoreApps != null)
			{
				flag = Chartboost.shouldDisplayMoreApps(CBLocation.locationFromName(location));
			}
			CBExternal.chartBoostShouldDisplayMoreAppsCallbackResult(flag);
			if (flag)
			{
				Chartboost.showMoreApps(CBLocation.locationFromName(location));
			}
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x000287A8 File Offset: 0x000269A8
		private void didDisplayMoreAppsEvent(string location)
		{
			if (Chartboost.didDisplayMoreApps != null)
			{
				Chartboost.doUnityPause(true);
				Chartboost.didDisplayMoreApps(CBLocation.locationFromName(location));
			}
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x000287D8 File Offset: 0x000269D8
		private void didFailToRecordClickEvent(string dataString)
		{
			Hashtable hashtable = (Hashtable)CBJSON.Deserialize(dataString);
			CBImpressionError arg = Chartboost.impressionErrorFromInt(hashtable["errorCode"]);
			if (Chartboost.didFailToRecordClick != null)
			{
				Chartboost.didFailToRecordClick(CBLocation.locationFromName(hashtable["location"] as string), arg);
			}
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x0002882C File Offset: 0x00026A2C
		private void didFailToLoadRewardedVideoEvent(string dataString)
		{
			Hashtable hashtable = (Hashtable)CBJSON.Deserialize(dataString);
			CBImpressionError arg = Chartboost.impressionErrorFromInt(hashtable["errorCode"]);
			if (Chartboost.didFailToLoadRewardedVideo != null)
			{
				Chartboost.didFailToLoadRewardedVideo(CBLocation.locationFromName(hashtable["location"] as string), arg);
			}
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x00028880 File Offset: 0x00026A80
		private void didDismissRewardedVideoEvent(string location)
		{
			Chartboost.doUnityPause(false);
			if (Chartboost.didDismissRewardedVideo != null)
			{
				Chartboost.didDismissRewardedVideo(CBLocation.locationFromName(location));
			}
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x000288B0 File Offset: 0x00026AB0
		private void didClickRewardedVideoEvent(string location)
		{
			if (Chartboost.didClickRewardedVideo != null)
			{
				Chartboost.didClickRewardedVideo(CBLocation.locationFromName(location));
			}
		}

		// Token: 0x06000C58 RID: 3160 RVA: 0x000288CC File Offset: 0x00026ACC
		private void didCloseRewardedVideoEvent(string location)
		{
			if (Chartboost.didCloseRewardedVideo != null)
			{
				Chartboost.didCloseRewardedVideo(CBLocation.locationFromName(location));
			}
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x000288E8 File Offset: 0x00026AE8
		private void didCacheRewardedVideoEvent(string location)
		{
			if (Chartboost.didCacheRewardedVideo != null)
			{
				Chartboost.didCacheRewardedVideo(CBLocation.locationFromName(location));
			}
		}

		// Token: 0x06000C5A RID: 3162 RVA: 0x00028904 File Offset: 0x00026B04
		private void shouldDisplayRewardedVideoEvent(string location)
		{
			bool flag = true;
			if (Chartboost.shouldDisplayRewardedVideo != null)
			{
				flag = Chartboost.shouldDisplayRewardedVideo(CBLocation.locationFromName(location));
			}
			CBExternal.chartBoostShouldDisplayRewardedVideoCallbackResult(flag);
			if (flag)
			{
				Chartboost.showRewardedVideo(CBLocation.locationFromName(location));
			}
		}

		// Token: 0x06000C5B RID: 3163 RVA: 0x00028948 File Offset: 0x00026B48
		private void didCompleteRewardedVideoEvent(string dataString)
		{
			Hashtable hashtable = (Hashtable)CBJSON.Deserialize(dataString);
			int arg;
			try
			{
				arg = Convert.ToInt32(hashtable["reward"]);
			}
			catch
			{
				arg = 0;
			}
			if (Chartboost.didCompleteRewardedVideo != null)
			{
				Chartboost.didCompleteRewardedVideo(CBLocation.locationFromName(hashtable["location"] as string), arg);
			}
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x000289C8 File Offset: 0x00026BC8
		private void didDisplayRewardedVideoEvent(string location)
		{
			if (Chartboost.didDisplayRewardedVideo != null)
			{
				Chartboost.doUnityPause(true);
				Chartboost.didDisplayRewardedVideo(CBLocation.locationFromName(location));
			}
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x000289F8 File Offset: 0x00026BF8
		private void didLoadInPlay(string location)
		{
			if (Chartboost.didCacheInPlay != null)
			{
				Chartboost.didCacheInPlay(CBLocation.locationFromName(location));
			}
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x00028A14 File Offset: 0x00026C14
		private void didFailToLoadInPlayEvent(string dataString)
		{
			Hashtable hashtable = (Hashtable)CBJSON.Deserialize(dataString);
			CBImpressionError arg = Chartboost.impressionErrorFromInt(hashtable["errorCode"]);
			if (Chartboost.didFailToLoadInPlay != null)
			{
				Chartboost.didFailToLoadInPlay(CBLocation.locationFromName(hashtable["location"] as string), arg);
			}
		}

		// Token: 0x06000C5F RID: 3167 RVA: 0x00028A68 File Offset: 0x00026C68
		private void didPauseClickForConfirmationEvent()
		{
			if (Chartboost.didPauseClickForConfirmation != null)
			{
				Chartboost.didPauseClickForConfirmation();
			}
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x00028A80 File Offset: 0x00026C80
		private void willDisplayVideoEvent(string location)
		{
			if (Chartboost.willDisplayVideo != null)
			{
				Chartboost.willDisplayVideo(CBLocation.locationFromName(location));
			}
		}

		// Token: 0x06000C61 RID: 3169 RVA: 0x00028A9C File Offset: 0x00026C9C
		private static void doUnityPause(bool pause)
		{
			if (pause && !Chartboost.isPaused)
			{
				Chartboost.lastTimeScale = Time.timeScale;
				Time.timeScale = 0f;
				Chartboost.isPaused = true;
			}
			else if (!pause && Chartboost.isPaused)
			{
				Time.timeScale = Chartboost.lastTimeScale;
				Chartboost.isPaused = false;
			}
		}

		// Token: 0x06000C62 RID: 3170 RVA: 0x00028AF8 File Offset: 0x00026CF8
		public static bool isImpressionVisible()
		{
			return Chartboost.isPaused;
		}

		// Token: 0x04000866 RID: 2150
		private static bool isPaused;

		// Token: 0x04000867 RID: 2151
		private static float lastTimeScale;
	}
}
