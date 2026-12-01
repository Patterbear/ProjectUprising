using System;
using UnityEngine;

namespace MATSDK
{
	// Token: 0x020006DB RID: 1755
	public class MATBinding : MonoBehaviour
	{
		// Token: 0x06003187 RID: 12679 RVA: 0x000D43E4 File Offset: 0x000D25E4
		public static void Init(string advertiserId, string conversionKey)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.Init(advertiserId, conversionKey);
			}
		}

		// Token: 0x06003188 RID: 12680 RVA: 0x000D43FC File Offset: 0x000D25FC
		public static void CheckForDeferredDeeplinkWithTimeout(double timeoutMillis)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetDeferredDeeplink(true, (int)timeoutMillis);
			}
		}

		// Token: 0x06003189 RID: 12681 RVA: 0x000D4418 File Offset: 0x000D2618
		public static void AutomateIapEventMeasurement(bool automate)
		{
			if (!Application.isEditor)
			{
			}
		}

		// Token: 0x0600318A RID: 12682 RVA: 0x000D4424 File Offset: 0x000D2624
		public static void MeasureEvent(string eventName)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.MeasureEvent(eventName);
			}
		}

		// Token: 0x0600318B RID: 12683 RVA: 0x000D443C File Offset: 0x000D263C
		public static void MeasureEvent(MATEvent matEvent)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.MeasureEvent(matEvent);
			}
		}

		// Token: 0x0600318C RID: 12684 RVA: 0x000D4454 File Offset: 0x000D2654
		public static void MeasureSession()
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.MeasureSession();
			}
		}

		// Token: 0x0600318D RID: 12685 RVA: 0x000D446C File Offset: 0x000D266C
		public static void SetAge(int age)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetAge(age);
			}
		}

		// Token: 0x0600318E RID: 12686 RVA: 0x000D4484 File Offset: 0x000D2684
		public static void SetAllowDuplicates(bool allow)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetAllowDuplicates(allow);
			}
		}

		// Token: 0x0600318F RID: 12687 RVA: 0x000D449C File Offset: 0x000D269C
		public static void SetAppAdTracking(bool adTrackingEnabled)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetAppAdTracking(adTrackingEnabled);
			}
		}

		// Token: 0x06003190 RID: 12688 RVA: 0x000D44B4 File Offset: 0x000D26B4
		public static void SetDebugMode(bool debug)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetDebugMode(debug);
			}
		}

		// Token: 0x06003191 RID: 12689 RVA: 0x000D44CC File Offset: 0x000D26CC
		private static void SetEventAttribute1(string eventAttribute)
		{
			if (!Application.isEditor)
			{
			}
		}

		// Token: 0x06003192 RID: 12690 RVA: 0x000D44D8 File Offset: 0x000D26D8
		private static void SetEventAttribute2(string eventAttribute)
		{
			if (!Application.isEditor)
			{
			}
		}

		// Token: 0x06003193 RID: 12691 RVA: 0x000D44E4 File Offset: 0x000D26E4
		private static void SetEventAttribute3(string eventAttribute)
		{
			if (!Application.isEditor)
			{
			}
		}

		// Token: 0x06003194 RID: 12692 RVA: 0x000D44F0 File Offset: 0x000D26F0
		private static void SetEventAttribute4(string eventAttribute)
		{
			if (!Application.isEditor)
			{
			}
		}

		// Token: 0x06003195 RID: 12693 RVA: 0x000D44FC File Offset: 0x000D26FC
		private static void SetEventAttribute5(string eventAttribute)
		{
			if (!Application.isEditor)
			{
			}
		}

		// Token: 0x06003196 RID: 12694 RVA: 0x000D4508 File Offset: 0x000D2708
		private static void SetEventContentId(string eventContentId)
		{
			if (!Application.isEditor)
			{
			}
		}

		// Token: 0x06003197 RID: 12695 RVA: 0x000D4514 File Offset: 0x000D2714
		private static void SetEventContentType(string eventContentType)
		{
			if (!Application.isEditor)
			{
			}
		}

		// Token: 0x06003198 RID: 12696 RVA: 0x000D4520 File Offset: 0x000D2720
		private static void SetEventDate1(DateTime eventDate)
		{
			if (!Application.isEditor)
			{
			}
		}

		// Token: 0x06003199 RID: 12697 RVA: 0x000D452C File Offset: 0x000D272C
		private static void SetEventDate2(DateTime eventDate)
		{
			if (!Application.isEditor)
			{
			}
		}

		// Token: 0x0600319A RID: 12698 RVA: 0x000D4538 File Offset: 0x000D2738
		public static void SetEventLevel(int eventLevel)
		{
			if (!Application.isEditor)
			{
			}
		}

		// Token: 0x0600319B RID: 12699 RVA: 0x000D4544 File Offset: 0x000D2744
		private static void SetEventQuantity(int eventQuantity)
		{
			if (!Application.isEditor)
			{
			}
		}

		// Token: 0x0600319C RID: 12700 RVA: 0x000D4550 File Offset: 0x000D2750
		private static void SetEventRating(float eventRating)
		{
			if (!Application.isEditor)
			{
			}
		}

		// Token: 0x0600319D RID: 12701 RVA: 0x000D455C File Offset: 0x000D275C
		private static void SetEventSearchString(string eventSearchString)
		{
			if (!Application.isEditor)
			{
			}
		}

		// Token: 0x0600319E RID: 12702 RVA: 0x000D4568 File Offset: 0x000D2768
		public static void SetExistingUser(bool isExistingUser)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetExistingUser(isExistingUser);
			}
		}

		// Token: 0x0600319F RID: 12703 RVA: 0x000D4580 File Offset: 0x000D2780
		public static void SetFacebookEventLogging(bool enable, bool limit)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetFacebookEventLogging(enable, limit);
			}
		}

		// Token: 0x060031A0 RID: 12704 RVA: 0x000D4598 File Offset: 0x000D2798
		public static void SetFacebookUserId(string fbUserId)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetFacebookUserId(fbUserId);
			}
		}

		// Token: 0x060031A1 RID: 12705 RVA: 0x000D45B0 File Offset: 0x000D27B0
		public static void SetGender(int gender)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetGender(gender);
			}
		}

		// Token: 0x060031A2 RID: 12706 RVA: 0x000D45C8 File Offset: 0x000D27C8
		public static void SetGoogleUserId(string googleUserId)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetGoogleUserId(googleUserId);
			}
		}

		// Token: 0x060031A3 RID: 12707 RVA: 0x000D45E0 File Offset: 0x000D27E0
		public static void SetLocation(double latitude, double longitude, double altitude)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetLocation(latitude, longitude, altitude);
			}
		}

		// Token: 0x060031A4 RID: 12708 RVA: 0x000D45FC File Offset: 0x000D27FC
		public static void SetPackageName(string packageName)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetPackageName(packageName);
			}
		}

		// Token: 0x060031A5 RID: 12709 RVA: 0x000D4614 File Offset: 0x000D2814
		public static void SetPayingUser(bool isPayingUser)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetPayingUser(isPayingUser);
			}
		}

		// Token: 0x060031A6 RID: 12710 RVA: 0x000D462C File Offset: 0x000D282C
		public static void SetPhoneNumber(string phoneNumber)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetPhoneNumber(phoneNumber);
			}
		}

		// Token: 0x060031A7 RID: 12711 RVA: 0x000D4644 File Offset: 0x000D2844
		public static void SetTwitterUserId(string twitterUserId)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetTwitterUserId(twitterUserId);
			}
		}

		// Token: 0x060031A8 RID: 12712 RVA: 0x000D465C File Offset: 0x000D285C
		public static void SetUserEmail(string userEmail)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetUserEmail(userEmail);
			}
		}

		// Token: 0x060031A9 RID: 12713 RVA: 0x000D4674 File Offset: 0x000D2874
		public static void SetUserId(string userId)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetUserId(userId);
			}
		}

		// Token: 0x060031AA RID: 12714 RVA: 0x000D468C File Offset: 0x000D288C
		public static void SetUserName(string userName)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetUserName(userName);
			}
		}

		// Token: 0x060031AB RID: 12715 RVA: 0x000D46A4 File Offset: 0x000D28A4
		public static bool GetIsPayingUser()
		{
			return Application.isEditor || MATAndroid.Instance.GetIsPayingUser();
		}

		// Token: 0x060031AC RID: 12716 RVA: 0x000D46BC File Offset: 0x000D28BC
		public static string GetMATId()
		{
			if (!Application.isEditor)
			{
				return MATAndroid.Instance.GetMatId();
			}
			return string.Empty;
		}

		// Token: 0x060031AD RID: 12717 RVA: 0x000D46D8 File Offset: 0x000D28D8
		public static string GetOpenLogId()
		{
			if (!Application.isEditor)
			{
				return MATAndroid.Instance.GetOpenLogId();
			}
			return string.Empty;
		}

		// Token: 0x060031AE RID: 12718 RVA: 0x000D46F4 File Offset: 0x000D28F4
		public static void SetAppleAdvertisingIdentifier(string advertiserIdentifier, bool trackingEnabled)
		{
			if (!Application.isEditor)
			{
			}
		}

		// Token: 0x060031AF RID: 12719 RVA: 0x000D4700 File Offset: 0x000D2900
		public static void SetAppleVendorIdentifier(string vendorIdentifier)
		{
			if (!Application.isEditor)
			{
			}
		}

		// Token: 0x060031B0 RID: 12720 RVA: 0x000D470C File Offset: 0x000D290C
		public static void SetJailbroken(bool isJailbroken)
		{
			if (!Application.isEditor)
			{
			}
		}

		// Token: 0x060031B1 RID: 12721 RVA: 0x000D4718 File Offset: 0x000D2918
		public static void SetShouldAutoDetectJailbroken(bool isAutoDetectJailbroken)
		{
			if (!Application.isEditor)
			{
			}
		}

		// Token: 0x060031B2 RID: 12722 RVA: 0x000D4724 File Offset: 0x000D2924
		public static void SetShouldAutoGenerateVendorIdentifier(bool shouldAutoGenerate)
		{
			if (!Application.isEditor)
			{
			}
		}

		// Token: 0x060031B3 RID: 12723 RVA: 0x000D4730 File Offset: 0x000D2930
		public static void SetUseCookieTracking(bool useCookieTracking)
		{
			if (!Application.isEditor)
			{
			}
		}

		// Token: 0x060031B4 RID: 12724 RVA: 0x000D473C File Offset: 0x000D293C
		public static void SetAndroidId(string androidId)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetAndroidId(androidId);
			}
		}

		// Token: 0x060031B5 RID: 12725 RVA: 0x000D4754 File Offset: 0x000D2954
		public static void SetAndroidIdMd5(string androidIdMd5)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetAndroidIdMd5(androidIdMd5);
			}
		}

		// Token: 0x060031B6 RID: 12726 RVA: 0x000D476C File Offset: 0x000D296C
		public static void SetAndroidIdSha1(string androidIdSha1)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetAndroidIdSha1(androidIdSha1);
			}
		}

		// Token: 0x060031B7 RID: 12727 RVA: 0x000D4784 File Offset: 0x000D2984
		public static void SetAndroidIdSha256(string androidIdSha256)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetAndroidIdSha256(androidIdSha256);
			}
		}

		// Token: 0x060031B8 RID: 12728 RVA: 0x000D479C File Offset: 0x000D299C
		public static void SetDeviceId(string deviceId)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetDeviceId(deviceId);
			}
		}

		// Token: 0x060031B9 RID: 12729 RVA: 0x000D47B4 File Offset: 0x000D29B4
		public static void SetEmailCollection(bool collectEmail)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetEmailCollection(collectEmail);
			}
		}

		// Token: 0x060031BA RID: 12730 RVA: 0x000D47CC File Offset: 0x000D29CC
		public static void SetMacAddress(string macAddress)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetMacAddress(macAddress);
			}
		}

		// Token: 0x060031BB RID: 12731 RVA: 0x000D47E4 File Offset: 0x000D29E4
		public static void SetGoogleAdvertisingId(string adId, bool isLATEnabled)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetGoogleAdvertisingId(adId, isLATEnabled);
			}
		}

		// Token: 0x060031BC RID: 12732 RVA: 0x000D47FC File Offset: 0x000D29FC
		public static void SetPreloadedApp(MATPreloadData preloadData)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetPreloadedApp(preloadData);
			}
		}

		// Token: 0x060031BD RID: 12733 RVA: 0x000D4814 File Offset: 0x000D2A14
		public static void SetAppName(string appName)
		{
			if (!Application.isEditor)
			{
			}
		}

		// Token: 0x060031BE RID: 12734 RVA: 0x000D4820 File Offset: 0x000D2A20
		public static void SetAppVersion(string appVersion)
		{
			if (!Application.isEditor)
			{
			}
		}

		// Token: 0x060031BF RID: 12735 RVA: 0x000D482C File Offset: 0x000D2A2C
		public static void SetLastOpenLogId(string lastOpenLogId)
		{
			if (!Application.isEditor)
			{
			}
		}

		// Token: 0x060031C0 RID: 12736 RVA: 0x000D4838 File Offset: 0x000D2A38
		public static void SetOSVersion(string osVersion)
		{
			if (!Application.isEditor)
			{
			}
		}

		// Token: 0x060031C1 RID: 12737 RVA: 0x000D4844 File Offset: 0x000D2A44
		public static void SetCurrencyCode(string currencyCode)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetCurrencyCode(currencyCode);
			}
		}

		// Token: 0x060031C2 RID: 12738 RVA: 0x000D485C File Offset: 0x000D2A5C
		public static void SetDelegate(bool enable)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetDelegate(enable);
			}
		}

		// Token: 0x060031C3 RID: 12739 RVA: 0x000D4874 File Offset: 0x000D2A74
		public static void SetSiteId(string siteId)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetSiteId(siteId);
			}
		}

		// Token: 0x060031C4 RID: 12740 RVA: 0x000D488C File Offset: 0x000D2A8C
		public static void SetTRUSTeId(string tpid)
		{
			if (!Application.isEditor)
			{
				MATAndroid.Instance.SetTRUSTeId(tpid);
			}
		}
	}
}
