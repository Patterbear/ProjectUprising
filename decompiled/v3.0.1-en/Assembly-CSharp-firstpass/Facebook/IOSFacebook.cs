using System;
using System.Collections.Generic;
using Facebook.MiniJSON;

namespace Facebook
{
	// Token: 0x0200032A RID: 810
	internal class IOSFacebook : AbstractFacebook, IFacebook
	{
		// Token: 0x060012E9 RID: 4841 RVA: 0x0004E3F8 File Offset: 0x0004C5F8
		private void iosInit(string appId, bool cookie, bool logging, bool status, bool frictionlessRequests, string urlSuffix)
		{
		}

		// Token: 0x060012EA RID: 4842 RVA: 0x0004E3FC File Offset: 0x0004C5FC
		private void iosLogin(string scope)
		{
		}

		// Token: 0x060012EB RID: 4843 RVA: 0x0004E400 File Offset: 0x0004C600
		private void iosLogout()
		{
		}

		// Token: 0x060012EC RID: 4844 RVA: 0x0004E404 File Offset: 0x0004C604
		private void iosSetShareDialogMode(int mode)
		{
		}

		// Token: 0x060012ED RID: 4845 RVA: 0x0004E408 File Offset: 0x0004C608
		private void iosFeedRequest(int requestId, string toId, string link, string linkName, string linkCaption, string linkDescription, string picture, string mediaSource, string actionName, string actionLink, string reference)
		{
		}

		// Token: 0x060012EE RID: 4846 RVA: 0x0004E40C File Offset: 0x0004C60C
		private void iosAppRequest(int requestId, string message, string actionType, string objectId, string[] to = null, int toLength = 0, string filters = "", string[] excludeIds = null, int excludeIdsLength = 0, bool hasMaxRecipients = false, int maxRecipients = 0, string data = "", string title = "")
		{
		}

		// Token: 0x060012EF RID: 4847 RVA: 0x0004E410 File Offset: 0x0004C610
		private void iosCreateGameGroup(int requestId, string name, string description, string privacy)
		{
		}

		// Token: 0x060012F0 RID: 4848 RVA: 0x0004E414 File Offset: 0x0004C614
		private void iosJoinGameGroup(int requestId, string id)
		{
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x0004E418 File Offset: 0x0004C618
		private void iosFBSettingsPublishInstall(int requestId, string appId)
		{
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x0004E41C File Offset: 0x0004C61C
		private void iosFBSettingsActivateApp(string appId)
		{
		}

		// Token: 0x060012F3 RID: 4851 RVA: 0x0004E420 File Offset: 0x0004C620
		private void iosFBAppEventsLogEvent(string logEvent, double valueToSum, int numParams, string[] paramKeys, string[] paramVals)
		{
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x0004E424 File Offset: 0x0004C624
		private void iosFBAppEventsLogPurchase(double logPurchase, string currency, int numParams, string[] paramKeys, string[] paramVals)
		{
		}

		// Token: 0x060012F5 RID: 4853 RVA: 0x0004E428 File Offset: 0x0004C628
		private void iosFBAppEventsSetLimitEventUsage(bool limitEventUsage)
		{
		}

		// Token: 0x060012F6 RID: 4854 RVA: 0x0004E42C File Offset: 0x0004C62C
		private void iosGetDeepLink()
		{
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060012F7 RID: 4855 RVA: 0x0004E430 File Offset: 0x0004C630
		// (set) Token: 0x060012F8 RID: 4856 RVA: 0x0004E438 File Offset: 0x0004C638
		public override int DialogMode
		{
			get
			{
				return this.dialogMode;
			}
			set
			{
				this.dialogMode = value;
				this.iosSetShareDialogMode(this.dialogMode);
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060012F9 RID: 4857 RVA: 0x0004E450 File Offset: 0x0004C650
		// (set) Token: 0x060012FA RID: 4858 RVA: 0x0004E458 File Offset: 0x0004C658
		public override bool LimitEventUsage
		{
			get
			{
				return this.limitEventUsage;
			}
			set
			{
				this.limitEventUsage = value;
				this.iosFBAppEventsSetLimitEventUsage(value);
			}
		}

		// Token: 0x060012FB RID: 4859 RVA: 0x0004E468 File Offset: 0x0004C668
		protected override void OnAwake()
		{
			this.accessToken = "NOT_USED_ON_IOS_FACEBOOK";
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x0004E478 File Offset: 0x0004C678
		public override void Init(InitDelegate onInitComplete, string appId, bool cookie = false, bool logging = true, bool status = true, bool xfbml = false, string channelUrl = "", string authResponse = null, bool frictionlessRequests = false, HideUnityDelegate hideUnityDelegate = null)
		{
			this.iosInit(appId, cookie, logging, status, frictionlessRequests, FBSettings.IosURLSuffix);
			this.externalInitDelegate = onInitComplete;
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x0004E4A0 File Offset: 0x0004C6A0
		public override void Login(string scope = "", FacebookDelegate callback = null)
		{
			base.AddAuthDelegate(callback);
			this.iosLogin(scope);
		}

		// Token: 0x060012FE RID: 4862 RVA: 0x0004E4B0 File Offset: 0x0004C6B0
		public override void Logout()
		{
			this.iosLogout();
			this.isLoggedIn = false;
		}

		// Token: 0x060012FF RID: 4863 RVA: 0x0004E4C0 File Offset: 0x0004C6C0
		public override void AppRequest(string message, OGActionType actionType, string objectId, string[] to = null, List<object> filters = null, string[] excludeIds = null, int? maxRecipients = null, string data = "", string title = "", FacebookDelegate callback = null)
		{
			if (string.IsNullOrEmpty(message))
			{
				throw new ArgumentNullException("message", "message cannot be null or empty!");
			}
			if (actionType != null && string.IsNullOrEmpty(objectId))
			{
				throw new ArgumentNullException("objectId", "You cannot provide an actionType without an objectId");
			}
			if (actionType == null && !string.IsNullOrEmpty(objectId))
			{
				throw new ArgumentNullException("actionType", "You cannot provide an objectId without an actionType");
			}
			string text = null;
			if (filters != null && filters.Count > 0)
			{
				text = (filters[0] as string);
			}
			this.iosAppRequest(Convert.ToInt32(base.AddFacebookDelegate(callback)), message, (actionType == null) ? null : actionType.ToString(), objectId, to, (to == null) ? 0 : to.Length, (text == null) ? string.Empty : text, excludeIds, (excludeIds == null) ? 0 : excludeIds.Length, maxRecipients != null, (maxRecipients == null) ? 0 : maxRecipients.Value, data, title);
		}

		// Token: 0x06001300 RID: 4864 RVA: 0x0004E5D0 File Offset: 0x0004C7D0
		public override void FeedRequest(string toId = "", string link = "", string linkName = "", string linkCaption = "", string linkDescription = "", string picture = "", string mediaSource = "", string actionName = "", string actionLink = "", string reference = "", Dictionary<string, string[]> properties = null, FacebookDelegate callback = null)
		{
			this.iosFeedRequest(Convert.ToInt32(base.AddFacebookDelegate(callback)), toId, link, linkName, linkCaption, linkDescription, picture, mediaSource, actionName, actionLink, reference);
		}

		// Token: 0x06001301 RID: 4865 RVA: 0x0004E604 File Offset: 0x0004C804
		public override void Pay(string product, string action = "purchaseitem", int quantity = 1, int? quantityMin = null, int? quantityMax = null, string requestId = null, string pricepointId = null, string testCurrency = null, FacebookDelegate callback = null)
		{
			throw new PlatformNotSupportedException("There is no Facebook Pay Dialog on iOS");
		}

		// Token: 0x06001302 RID: 4866 RVA: 0x0004E610 File Offset: 0x0004C810
		public override void GameGroupCreate(string name, string description, string privacy = "CLOSED", FacebookDelegate callback = null)
		{
			this.iosCreateGameGroup(Convert.ToInt32(base.AddFacebookDelegate(callback)), name, description, privacy);
		}

		// Token: 0x06001303 RID: 4867 RVA: 0x0004E634 File Offset: 0x0004C834
		public override void GameGroupJoin(string id, FacebookDelegate callback = null)
		{
			this.iosJoinGameGroup(Convert.ToInt32(base.AddFacebookDelegate(callback)), id);
		}

		// Token: 0x06001304 RID: 4868 RVA: 0x0004E64C File Offset: 0x0004C84C
		public override void GetDeepLink(FacebookDelegate callback)
		{
			if (callback == null)
			{
				return;
			}
			this.deepLinkDelegate = callback;
			this.iosGetDeepLink();
		}

		// Token: 0x06001305 RID: 4869 RVA: 0x0004E664 File Offset: 0x0004C864
		public void OnGetDeepLinkComplete(string message)
		{
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Json.Deserialize(message);
			if (this.deepLinkDelegate == null)
			{
				return;
			}
			object empty = string.Empty;
			dictionary.TryGetValue("deep_link", out empty);
			this.deepLinkDelegate(new FBResult(empty.ToString(), null));
		}

		// Token: 0x06001306 RID: 4870 RVA: 0x0004E6B4 File Offset: 0x0004C8B4
		public override void AppEventsLogEvent(string logEvent, float? valueToSum = null, Dictionary<string, object> parameters = null)
		{
			IOSFacebook.NativeDict nativeDict = this.MarshallDict(parameters);
			if (valueToSum != null)
			{
				this.iosFBAppEventsLogEvent(logEvent, (double)valueToSum.Value, nativeDict.numEntries, nativeDict.keys, nativeDict.vals);
			}
			else
			{
				this.iosFBAppEventsLogEvent(logEvent, 0.0, nativeDict.numEntries, nativeDict.keys, nativeDict.vals);
			}
		}

		// Token: 0x06001307 RID: 4871 RVA: 0x0004E720 File Offset: 0x0004C920
		public override void AppEventsLogPurchase(float logPurchase, string currency = "USD", Dictionary<string, object> parameters = null)
		{
			IOSFacebook.NativeDict nativeDict = this.MarshallDict(parameters);
			if (string.IsNullOrEmpty(currency))
			{
				currency = "USD";
			}
			this.iosFBAppEventsLogPurchase((double)logPurchase, currency, nativeDict.numEntries, nativeDict.keys, nativeDict.vals);
		}

		// Token: 0x06001308 RID: 4872 RVA: 0x0004E764 File Offset: 0x0004C964
		public override void PublishInstall(string appId, FacebookDelegate callback = null)
		{
			this.iosFBSettingsPublishInstall(Convert.ToInt32(base.AddFacebookDelegate(callback)), appId);
		}

		// Token: 0x06001309 RID: 4873 RVA: 0x0004E77C File Offset: 0x0004C97C
		public override void ActivateApp(string appId = null)
		{
			this.iosFBSettingsActivateApp(appId);
		}

		// Token: 0x0600130A RID: 4874 RVA: 0x0004E788 File Offset: 0x0004C988
		private IOSFacebook.NativeDict MarshallDict(Dictionary<string, object> dict)
		{
			IOSFacebook.NativeDict nativeDict = new IOSFacebook.NativeDict();
			if (dict != null && dict.Count > 0)
			{
				nativeDict.keys = new string[dict.Count];
				nativeDict.vals = new string[dict.Count];
				nativeDict.numEntries = 0;
				foreach (KeyValuePair<string, object> keyValuePair in dict)
				{
					nativeDict.keys[nativeDict.numEntries] = keyValuePair.Key;
					nativeDict.vals[nativeDict.numEntries] = keyValuePair.Value.ToString();
					nativeDict.numEntries++;
				}
			}
			return nativeDict;
		}

		// Token: 0x0600130B RID: 4875 RVA: 0x0004E860 File Offset: 0x0004CA60
		private IOSFacebook.NativeDict MarshallDict(Dictionary<string, string> dict)
		{
			IOSFacebook.NativeDict nativeDict = new IOSFacebook.NativeDict();
			if (dict != null && dict.Count > 0)
			{
				nativeDict.keys = new string[dict.Count];
				nativeDict.vals = new string[dict.Count];
				nativeDict.numEntries = 0;
				foreach (KeyValuePair<string, string> keyValuePair in dict)
				{
					nativeDict.keys[nativeDict.numEntries] = keyValuePair.Key;
					nativeDict.vals[nativeDict.numEntries] = keyValuePair.Value;
					nativeDict.numEntries++;
				}
			}
			return nativeDict;
		}

		// Token: 0x0600130C RID: 4876 RVA: 0x0004E934 File Offset: 0x0004CB34
		private void OnInitComplete(string msg)
		{
			this.isInitialized = true;
			if (!string.IsNullOrEmpty(msg))
			{
				this.OnLogin(msg);
			}
			this.externalInitDelegate();
		}

		// Token: 0x0600130D RID: 4877 RVA: 0x0004E968 File Offset: 0x0004CB68
		public void OnLogin(string msg)
		{
			if (string.IsNullOrEmpty(msg))
			{
				base.OnAuthResponse(new FBResult("{\"cancelled\":true}", null));
				return;
			}
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Json.Deserialize(msg);
			if (dictionary.ContainsKey("user_id"))
			{
				this.isLoggedIn = true;
			}
			this.ParseLoginDict(dictionary);
			base.OnAuthResponse(new FBResult(msg, null));
		}

		// Token: 0x0600130E RID: 4878 RVA: 0x0004E9CC File Offset: 0x0004CBCC
		public void ParseLoginDict(Dictionary<string, object> parameters)
		{
			if (parameters.ContainsKey("user_id"))
			{
				this.userId = (string)parameters["user_id"];
			}
			if (parameters.ContainsKey("access_token"))
			{
				this.accessToken = (string)parameters["access_token"];
			}
			if (parameters.ContainsKey("expiration_timestamp"))
			{
				this.accessTokenExpiresAt = this.FromTimestamp(int.Parse((string)parameters["expiration_timestamp"]));
			}
		}

		// Token: 0x0600130F RID: 4879 RVA: 0x0004EA58 File Offset: 0x0004CC58
		public void OnAccessTokenRefresh(string message)
		{
			Dictionary<string, object> parameters = (Dictionary<string, object>)Json.Deserialize(message);
			this.ParseLoginDict(parameters);
		}

		// Token: 0x06001310 RID: 4880 RVA: 0x0004EA78 File Offset: 0x0004CC78
		private DateTime FromTimestamp(int timestamp)
		{
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0);
			return dateTime.AddSeconds((double)timestamp);
		}

		// Token: 0x06001311 RID: 4881 RVA: 0x0004EAA0 File Offset: 0x0004CCA0
		public void OnLogout(string msg)
		{
			this.isLoggedIn = false;
		}

		// Token: 0x06001312 RID: 4882 RVA: 0x0004EAAC File Offset: 0x0004CCAC
		public void OnRequestComplete(string msg)
		{
			int num = msg.IndexOf(":");
			if (num <= 0)
			{
				FbDebug.Error("Malformed callback from ios.  I expected the form id:message but couldn't find either the ':' character or the id.");
				FbDebug.Error("Here's the message that errored: " + msg);
				return;
			}
			string text = msg.Substring(0, num);
			string text2 = msg.Substring(num + 1);
			FbDebug.Info("id:" + text + " msg:" + text2);
			base.OnFacebookResponse(text, new FBResult(text2, null));
		}

		// Token: 0x04000D07 RID: 3335
		private const string CancelledResponse = "{\"cancelled\":true}";

		// Token: 0x04000D08 RID: 3336
		private int dialogMode = 1;

		// Token: 0x04000D09 RID: 3337
		private InitDelegate externalInitDelegate;

		// Token: 0x04000D0A RID: 3338
		private FacebookDelegate deepLinkDelegate;

		// Token: 0x0200032B RID: 811
		private class NativeDict
		{
			// Token: 0x06001313 RID: 4883 RVA: 0x0004EB20 File Offset: 0x0004CD20
			public NativeDict()
			{
				this.numEntries = 0;
				this.keys = null;
				this.vals = null;
			}

			// Token: 0x04000D0B RID: 3339
			public int numEntries;

			// Token: 0x04000D0C RID: 3340
			public string[] keys;

			// Token: 0x04000D0D RID: 3341
			public string[] vals;
		}

		// Token: 0x0200032C RID: 812
		public enum FBInsightsFlushBehavior
		{
			// Token: 0x04000D0F RID: 3343
			FBInsightsFlushBehaviorAuto,
			// Token: 0x04000D10 RID: 3344
			FBInsightsFlushBehaviorExplicitOnly
		}
	}
}
