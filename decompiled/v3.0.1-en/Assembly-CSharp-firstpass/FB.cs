using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Facebook;
using UnityEngine;

// Token: 0x0200031C RID: 796
public sealed class FB : ScriptableObject
{
	// Token: 0x170001E6 RID: 486
	// (get) Token: 0x0600128D RID: 4749 RVA: 0x0004DAE0 File Offset: 0x0004BCE0
	private static IFacebook FacebookImpl
	{
		get
		{
			if (FB.facebook == null)
			{
				throw new NullReferenceException("Facebook object is not yet loaded.  Did you call FB.Init()?");
			}
			return FB.facebook;
		}
	}

	// Token: 0x170001E7 RID: 487
	// (get) Token: 0x0600128E RID: 4750 RVA: 0x0004DAFC File Offset: 0x0004BCFC
	public static string AppId
	{
		get
		{
			return FB.appId;
		}
	}

	// Token: 0x170001E8 RID: 488
	// (get) Token: 0x0600128F RID: 4751 RVA: 0x0004DB04 File Offset: 0x0004BD04
	public static string UserId
	{
		get
		{
			return (FB.facebook == null) ? string.Empty : FB.facebook.UserId;
		}
	}

	// Token: 0x170001E9 RID: 489
	// (get) Token: 0x06001290 RID: 4752 RVA: 0x0004DB24 File Offset: 0x0004BD24
	public static string AccessToken
	{
		get
		{
			return (FB.facebook == null) ? string.Empty : FB.facebook.AccessToken;
		}
	}

	// Token: 0x170001EA RID: 490
	// (get) Token: 0x06001291 RID: 4753 RVA: 0x0004DB44 File Offset: 0x0004BD44
	public static DateTime AccessTokenExpiresAt
	{
		get
		{
			return (FB.facebook == null) ? DateTime.MinValue : FB.facebook.AccessTokenExpiresAt;
		}
	}

	// Token: 0x170001EB RID: 491
	// (get) Token: 0x06001292 RID: 4754 RVA: 0x0004DB64 File Offset: 0x0004BD64
	public static bool IsLoggedIn
	{
		get
		{
			return FB.facebook != null && FB.facebook.IsLoggedIn;
		}
	}

	// Token: 0x170001EC RID: 492
	// (get) Token: 0x06001293 RID: 4755 RVA: 0x0004DB80 File Offset: 0x0004BD80
	public static bool IsInitialized
	{
		get
		{
			return FB.facebook != null && FB.facebook.IsInitialized;
		}
	}

	// Token: 0x06001294 RID: 4756 RVA: 0x0004DB9C File Offset: 0x0004BD9C
	public static void Init(InitDelegate onInitComplete, HideUnityDelegate onHideUnity = null, string authResponse = null)
	{
		FB.Init(onInitComplete, FBSettings.AppId, FBSettings.Cookie, FBSettings.Logging, FBSettings.Status, FBSettings.Xfbml, FBSettings.FrictionlessRequests, onHideUnity, authResponse);
	}

	// Token: 0x06001295 RID: 4757 RVA: 0x0004DBD0 File Offset: 0x0004BDD0
	public static void Init(InitDelegate onInitComplete, string appId, bool cookie = true, bool logging = true, bool status = true, bool xfbml = false, bool frictionlessRequests = true, HideUnityDelegate onHideUnity = null, string authResponse = null)
	{
		FB.appId = appId;
		FB.cookie = cookie;
		FB.logging = logging;
		FB.status = status;
		FB.xfbml = xfbml;
		FB.frictionlessRequests = frictionlessRequests;
		FB.authResponse = authResponse;
		FB.OnInitComplete = onInitComplete;
		FB.OnHideUnity = onHideUnity;
		if (!FB.isInitCalled)
		{
			FBBuildVersionAttribute versionAttributeOfType = FBBuildVersionAttribute.GetVersionAttributeOfType(typeof(IFacebook));
			if (versionAttributeOfType == null)
			{
				FbDebug.Warn("Cannot find Facebook SDK Version");
			}
			else
			{
				FbDebug.Info(string.Format("Using SDK {0}, Build {1}", versionAttributeOfType.SdkVersion, versionAttributeOfType.BuildVersion));
			}
			FBComponentFactory.GetComponent<AndroidFacebookLoader>(IfNotExist.AddNew);
			FB.isInitCalled = true;
			return;
		}
		FbDebug.Warn("FB.Init() has already been called.  You only need to call this once and only once.");
		if (FB.FacebookImpl != null)
		{
			FB.OnDllLoaded();
		}
	}

	// Token: 0x06001296 RID: 4758 RVA: 0x0004DC8C File Offset: 0x0004BE8C
	private static void OnDllLoaded()
	{
		FBBuildVersionAttribute versionAttributeOfType = FBBuildVersionAttribute.GetVersionAttributeOfType(FB.FacebookImpl.GetType());
		if (versionAttributeOfType != null)
		{
			FbDebug.Log(string.Format("Finished loading Facebook dll. Version {0} Build {1}", versionAttributeOfType.SdkVersion, versionAttributeOfType.BuildVersion));
		}
		FB.FacebookImpl.Init(FB.OnInitComplete, FB.appId, FB.cookie, FB.logging, FB.status, FB.xfbml, FBSettings.ChannelUrl, FB.authResponse, FB.frictionlessRequests, FB.OnHideUnity);
	}

	// Token: 0x06001297 RID: 4759 RVA: 0x0004DD08 File Offset: 0x0004BF08
	public static void Login(string scope = "", FacebookDelegate callback = null)
	{
		FB.FacebookImpl.Login(scope, callback);
	}

	// Token: 0x06001298 RID: 4760 RVA: 0x0004DD18 File Offset: 0x0004BF18
	public static void Logout()
	{
		FB.FacebookImpl.Logout();
	}

	// Token: 0x06001299 RID: 4761 RVA: 0x0004DD24 File Offset: 0x0004BF24
	public static void AppRequest(string message, OGActionType actionType, string objectId, string[] to, string data = "", string title = "", FacebookDelegate callback = null)
	{
		FB.FacebookImpl.AppRequest(message, actionType, objectId, to, null, null, null, data, title, callback);
	}

	// Token: 0x0600129A RID: 4762 RVA: 0x0004DD50 File Offset: 0x0004BF50
	public static void AppRequest(string message, OGActionType actionType, string objectId, List<object> filters = null, string[] excludeIds = null, int? maxRecipients = null, string data = "", string title = "", FacebookDelegate callback = null)
	{
		FB.FacebookImpl.AppRequest(message, actionType, objectId, null, filters, excludeIds, maxRecipients, data, title, callback);
	}

	// Token: 0x0600129B RID: 4763 RVA: 0x0004DD78 File Offset: 0x0004BF78
	public static void AppRequest(string message, string[] to = null, List<object> filters = null, string[] excludeIds = null, int? maxRecipients = null, string data = "", string title = "", FacebookDelegate callback = null)
	{
		FB.FacebookImpl.AppRequest(message, null, null, to, filters, excludeIds, maxRecipients, data, title, callback);
	}

	// Token: 0x0600129C RID: 4764 RVA: 0x0004DDA0 File Offset: 0x0004BFA0
	public static void Feed(string toId = "", string link = "", string linkName = "", string linkCaption = "", string linkDescription = "", string picture = "", string mediaSource = "", string actionName = "", string actionLink = "", string reference = "", Dictionary<string, string[]> properties = null, FacebookDelegate callback = null)
	{
		FB.FacebookImpl.FeedRequest(toId, link, linkName, linkCaption, linkDescription, picture, mediaSource, actionName, actionLink, reference, properties, callback);
	}

	// Token: 0x0600129D RID: 4765 RVA: 0x0004DDCC File Offset: 0x0004BFCC
	public static void API(string query, HttpMethod method, FacebookDelegate callback = null, Dictionary<string, string> formData = null)
	{
		FB.FacebookImpl.API(query, method, formData, callback);
	}

	// Token: 0x0600129E RID: 4766 RVA: 0x0004DDDC File Offset: 0x0004BFDC
	public static void API(string query, HttpMethod method, FacebookDelegate callback, WWWForm formData)
	{
		FB.FacebookImpl.API(query, method, formData, callback);
	}

	// Token: 0x0600129F RID: 4767 RVA: 0x0004DDEC File Offset: 0x0004BFEC
	[Obsolete("use FB.ActivateApp()")]
	public static void PublishInstall(FacebookDelegate callback = null)
	{
		FB.FacebookImpl.PublishInstall(FB.AppId, callback);
	}

	// Token: 0x060012A0 RID: 4768 RVA: 0x0004DE00 File Offset: 0x0004C000
	public static void ActivateApp()
	{
		FB.FacebookImpl.ActivateApp(FB.AppId);
	}

	// Token: 0x060012A1 RID: 4769 RVA: 0x0004DE14 File Offset: 0x0004C014
	public static void GetDeepLink(FacebookDelegate callback)
	{
		FB.FacebookImpl.GetDeepLink(callback);
	}

	// Token: 0x060012A2 RID: 4770 RVA: 0x0004DE24 File Offset: 0x0004C024
	public static void GameGroupCreate(string name, string description, string privacy = "CLOSED", FacebookDelegate callback = null)
	{
		FB.FacebookImpl.GameGroupCreate(name, description, privacy, callback);
	}

	// Token: 0x060012A3 RID: 4771 RVA: 0x0004DE34 File Offset: 0x0004C034
	public static void GameGroupJoin(string id, FacebookDelegate callback = null)
	{
		FB.FacebookImpl.GameGroupJoin(id, callback);
	}

	// Token: 0x04000CE9 RID: 3305
	public static InitDelegate OnInitComplete;

	// Token: 0x04000CEA RID: 3306
	public static HideUnityDelegate OnHideUnity;

	// Token: 0x04000CEB RID: 3307
	private static IFacebook facebook;

	// Token: 0x04000CEC RID: 3308
	private static string authResponse;

	// Token: 0x04000CED RID: 3309
	private static bool isInitCalled;

	// Token: 0x04000CEE RID: 3310
	private static string appId;

	// Token: 0x04000CEF RID: 3311
	private static bool cookie;

	// Token: 0x04000CF0 RID: 3312
	private static bool logging;

	// Token: 0x04000CF1 RID: 3313
	private static bool status;

	// Token: 0x04000CF2 RID: 3314
	private static bool xfbml;

	// Token: 0x04000CF3 RID: 3315
	private static bool frictionlessRequests;

	// Token: 0x0200031D RID: 797
	public sealed class AppEvents
	{
		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060012A5 RID: 4773 RVA: 0x0004DE4C File Offset: 0x0004C04C
		// (set) Token: 0x060012A6 RID: 4774 RVA: 0x0004DE68 File Offset: 0x0004C068
		public static bool LimitEventUsage
		{
			get
			{
				return FB.facebook != null && FB.facebook.LimitEventUsage;
			}
			set
			{
				FB.facebook.LimitEventUsage = value;
			}
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x0004DE78 File Offset: 0x0004C078
		public static void LogEvent(string logEvent, float? valueToSum = null, Dictionary<string, object> parameters = null)
		{
			FB.FacebookImpl.AppEventsLogEvent(logEvent, valueToSum, parameters);
		}

		// Token: 0x060012A8 RID: 4776 RVA: 0x0004DE88 File Offset: 0x0004C088
		public static void LogPurchase(float logPurchase, string currency = "USD", Dictionary<string, object> parameters = null)
		{
			FB.FacebookImpl.AppEventsLogPurchase(logPurchase, currency, parameters);
		}
	}

	// Token: 0x0200031E RID: 798
	public sealed class Canvas
	{
		// Token: 0x060012AA RID: 4778 RVA: 0x0004DEA0 File Offset: 0x0004C0A0
		public static void Pay(string product, string action = "purchaseitem", int quantity = 1, int? quantityMin = null, int? quantityMax = null, string requestId = null, string pricepointId = null, string testCurrency = null, FacebookDelegate callback = null)
		{
			FB.FacebookImpl.Pay(product, action, quantity, quantityMin, quantityMax, requestId, pricepointId, testCurrency, callback);
		}

		// Token: 0x060012AB RID: 4779 RVA: 0x0004DEC8 File Offset: 0x0004C0C8
		public static void SetResolution(int width, int height, bool fullscreen, int preferredRefreshRate = 0, params FBScreen.Layout[] layoutParams)
		{
			FBScreen.SetResolution(width, height, fullscreen, preferredRefreshRate, layoutParams);
		}

		// Token: 0x060012AC RID: 4780 RVA: 0x0004DED8 File Offset: 0x0004C0D8
		public static void SetAspectRatio(int width, int height, params FBScreen.Layout[] layoutParams)
		{
			FBScreen.SetAspectRatio(width, height, layoutParams);
		}
	}

	// Token: 0x0200031F RID: 799
	public sealed class Android
	{
		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060012AE RID: 4782 RVA: 0x0004DEEC File Offset: 0x0004C0EC
		public static string KeyHash
		{
			get
			{
				AndroidFacebook androidFacebook = FB.facebook as AndroidFacebook;
				return (!(androidFacebook != null)) ? string.Empty : androidFacebook.KeyHash;
			}
		}
	}

	// Token: 0x02000320 RID: 800
	public abstract class RemoteFacebookLoader : MonoBehaviour
	{
		// Token: 0x060012B1 RID: 4785 RVA: 0x0004DF2C File Offset: 0x0004C12C
		public static IEnumerator LoadFacebookClass(string className, FB.RemoteFacebookLoader.LoadedDllCallback callback)
		{
			string dllpath = IntegratedPluginCanvasLocation.DllUrl;
			string url = string.Format(dllpath, className);
			WWW www = new WWW(url);
			FbDebug.Log("loading dll: " + url);
			yield return www;
			if (www.error != null)
			{
				FbDebug.Error(www.error);
				if (FB.RemoteFacebookLoader.retryLoadCount < 3)
				{
					FB.RemoteFacebookLoader.retryLoadCount++;
				}
				www.Dispose();
				yield break;
			}
			string authToken = string.Empty;
			WWW authTokenWww = new WWW(IntegratedPluginCanvasLocation.KeyUrl);
			yield return authTokenWww;
			if (authTokenWww.error != null)
			{
				FbDebug.Error("Cannot load from " + IntegratedPluginCanvasLocation.KeyUrl + ": " + authTokenWww.error);
				authTokenWww.Dispose();
				yield break;
			}
			authToken = authTokenWww.text;
			Assembly assembly = Security.LoadAndVerifyAssembly(www.bytes, authToken);
			if (assembly == null)
			{
				FbDebug.Error("Could not securely load assembly from " + url);
				www.Dispose();
				yield break;
			}
			Type facebookClass = assembly.GetType("Facebook." + className);
			if (facebookClass == null)
			{
				FbDebug.Error(className + " not found in assembly!");
				www.Dispose();
				yield break;
			}
			IFacebook fb = typeof(FBComponentFactory).GetMethod("GetComponent").MakeGenericMethod(new Type[]
			{
				facebookClass
			}).Invoke(null, new object[]
			{
				IfNotExist.AddNew
			}) as IFacebook;
			if (fb == null)
			{
				FbDebug.Error(className + " couldn't be created.");
				www.Dispose();
				yield break;
			}
			callback(fb);
			www.Dispose();
			yield break;
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060012B2 RID: 4786
		protected abstract string className { get; }

		// Token: 0x060012B3 RID: 4787 RVA: 0x0004DF5C File Offset: 0x0004C15C
		private IEnumerator Start()
		{
			IEnumerator loader = FB.RemoteFacebookLoader.LoadFacebookClass(this.className, new FB.RemoteFacebookLoader.LoadedDllCallback(this.OnDllLoaded));
			while (loader.MoveNext())
			{
				object obj = loader.Current;
				yield return obj;
			}
			UnityEngine.Object.Destroy(this);
			yield break;
		}

		// Token: 0x060012B4 RID: 4788 RVA: 0x0004DF78 File Offset: 0x0004C178
		private void OnDllLoaded(IFacebook fb)
		{
			FB.facebook = fb;
			FB.OnDllLoaded();
		}

		// Token: 0x04000CF4 RID: 3316
		private const string facebookNamespace = "Facebook.";

		// Token: 0x04000CF5 RID: 3317
		private const int maxRetryLoadCount = 3;

		// Token: 0x04000CF6 RID: 3318
		private static int retryLoadCount;

		// Token: 0x02000919 RID: 2329
		// (Invoke) Token: 0x06003C35 RID: 15413
		public delegate void LoadedDllCallback(IFacebook fb);
	}

	// Token: 0x02000321 RID: 801
	public abstract class CompiledFacebookLoader : MonoBehaviour
	{
		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060012B6 RID: 4790
		protected abstract IFacebook fb { get; }

		// Token: 0x060012B7 RID: 4791 RVA: 0x0004DF90 File Offset: 0x0004C190
		private void Start()
		{
			FB.facebook = this.fb;
			FB.OnDllLoaded();
			UnityEngine.Object.Destroy(this);
		}
	}
}
