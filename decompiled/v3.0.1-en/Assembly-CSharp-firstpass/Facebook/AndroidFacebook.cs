using System;
using System.Collections.Generic;
using Facebook.MiniJSON;
using UnityEngine;

namespace Facebook
{
	// Token: 0x02000316 RID: 790
	internal sealed class AndroidFacebook : AbstractFacebook, IFacebook
	{
		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06001247 RID: 4679 RVA: 0x0004C640 File Offset: 0x0004A840
		public string KeyHash
		{
			get
			{
				return this.keyHash;
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06001248 RID: 4680 RVA: 0x0004C648 File Offset: 0x0004A848
		// (set) Token: 0x06001249 RID: 4681 RVA: 0x0004C64C File Offset: 0x0004A84C
		public override int DialogMode
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x0600124A RID: 4682 RVA: 0x0004C650 File Offset: 0x0004A850
		// (set) Token: 0x0600124B RID: 4683 RVA: 0x0004C658 File Offset: 0x0004A858
		public override bool LimitEventUsage
		{
			get
			{
				return this.limitEventUsage;
			}
			set
			{
				this.limitEventUsage = value;
				this.CallFB("SetLimitEventUsage", value.ToString());
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x0600124C RID: 4684 RVA: 0x0004C674 File Offset: 0x0004A874
		private AndroidJavaClass FB
		{
			get
			{
				if (this.fbJava == null)
				{
					this.fbJava = new AndroidJavaClass("com.facebook.unity.FB");
					if (this.fbJava == null)
					{
						throw new MissingReferenceException(string.Format("AndroidFacebook failed to load {0} class", "com.facebook.unity.FB"));
					}
				}
				return this.fbJava;
			}
		}

		// Token: 0x0600124D RID: 4685 RVA: 0x0004C6C4 File Offset: 0x0004A8C4
		private void CallFB(string method, string args)
		{
			this.FB.CallStatic(method, new object[]
			{
				args
			});
		}

		// Token: 0x0600124E RID: 4686 RVA: 0x0004C6DC File Offset: 0x0004A8DC
		protected override void OnAwake()
		{
			this.keyHash = string.Empty;
		}

		// Token: 0x0600124F RID: 4687 RVA: 0x0004C6EC File Offset: 0x0004A8EC
		private bool IsErrorResponse(string response)
		{
			return false;
		}

		// Token: 0x06001250 RID: 4688 RVA: 0x0004C6F0 File Offset: 0x0004A8F0
		public override void Init(InitDelegate onInitComplete, string appId, bool cookie = false, bool logging = true, bool status = true, bool xfbml = false, string channelUrl = "", string authResponse = null, bool frictionlessRequests = false, HideUnityDelegate hideUnityDelegate = null)
		{
			if (string.IsNullOrEmpty(appId))
			{
				throw new ArgumentException("appId cannot be null or empty!");
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("appId", appId);
			if (cookie)
			{
				dictionary.Add("cookie", true);
			}
			if (!logging)
			{
				dictionary.Add("logging", false);
			}
			if (!status)
			{
				dictionary.Add("status", false);
			}
			if (xfbml)
			{
				dictionary.Add("xfbml", true);
			}
			if (!string.IsNullOrEmpty(channelUrl))
			{
				dictionary.Add("channelUrl", channelUrl);
			}
			if (!string.IsNullOrEmpty(authResponse))
			{
				dictionary.Add("authResponse", authResponse);
			}
			if (frictionlessRequests)
			{
				dictionary.Add("frictionlessRequests", true);
			}
			string text = Json.Serialize(dictionary);
			this.onInitComplete = onInitComplete;
			this.CallFB("Init", text.ToString());
		}

		// Token: 0x06001251 RID: 4689 RVA: 0x0004C7F0 File Offset: 0x0004A9F0
		public void OnInitComplete(string message)
		{
			this.isInitialized = true;
			this.OnLoginComplete(message);
			if (this.onInitComplete != null)
			{
				this.onInitComplete();
			}
		}

		// Token: 0x06001252 RID: 4690 RVA: 0x0004C824 File Offset: 0x0004AA24
		public override void Login(string scope = "", FacebookDelegate callback = null)
		{
			string args = Json.Serialize(new Dictionary<string, object>
			{
				{
					"scope",
					scope
				}
			});
			base.AddAuthDelegate(callback);
			this.CallFB("Login", args);
		}

		// Token: 0x06001253 RID: 4691 RVA: 0x0004C860 File Offset: 0x0004AA60
		public void OnLoginComplete(string message)
		{
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Json.Deserialize(message);
			if (dictionary.ContainsKey("user_id"))
			{
				this.isLoggedIn = true;
				this.userId = (string)dictionary["user_id"];
				this.accessToken = (string)dictionary["access_token"];
				this.accessTokenExpiresAt = this.FromTimestamp(int.Parse((string)dictionary["expiration_timestamp"]));
			}
			if (dictionary.ContainsKey("key_hash"))
			{
				this.keyHash = (string)dictionary["key_hash"];
			}
			base.OnAuthResponse(new FBResult(message, null));
		}

		// Token: 0x06001254 RID: 4692 RVA: 0x0004C910 File Offset: 0x0004AB10
		public void OnGroupCreateComplete(string message)
		{
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Json.Deserialize(message);
			string uniqueId = (string)dictionary["callback_id"];
			dictionary.Remove("callback_id");
			base.OnFacebookResponse(uniqueId, new FBResult(Json.Serialize(dictionary), null));
		}

		// Token: 0x06001255 RID: 4693 RVA: 0x0004C95C File Offset: 0x0004AB5C
		public void OnAccessTokenRefresh(string message)
		{
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Json.Deserialize(message);
			if (dictionary.ContainsKey("access_token"))
			{
				this.accessToken = (string)dictionary["access_token"];
				this.accessTokenExpiresAt = this.FromTimestamp(int.Parse((string)dictionary["expiration_timestamp"]));
			}
		}

		// Token: 0x06001256 RID: 4694 RVA: 0x0004C9BC File Offset: 0x0004ABBC
		public override void Logout()
		{
			this.CallFB("Logout", string.Empty);
		}

		// Token: 0x06001257 RID: 4695 RVA: 0x0004C9D0 File Offset: 0x0004ABD0
		public void OnLogoutComplete(string message)
		{
			this.isLoggedIn = false;
			this.userId = string.Empty;
			this.accessToken = string.Empty;
		}

		// Token: 0x06001258 RID: 4696 RVA: 0x0004C9F0 File Offset: 0x0004ABF0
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
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["message"] = message;
			if (callback != null)
			{
				dictionary["callback_id"] = base.AddFacebookDelegate(callback);
			}
			if (actionType != null && !string.IsNullOrEmpty(objectId))
			{
				dictionary["action_type"] = actionType.ToString();
				dictionary["object_id"] = objectId;
			}
			if (to != null)
			{
				dictionary["to"] = string.Join(",", to);
			}
			if (filters != null && filters.Count > 0)
			{
				string text = filters[0] as string;
				if (text != null)
				{
					dictionary["filters"] = text;
				}
			}
			if (maxRecipients != null)
			{
				dictionary["max_recipients"] = maxRecipients.Value;
			}
			if (!string.IsNullOrEmpty(data))
			{
				dictionary["data"] = data;
			}
			if (!string.IsNullOrEmpty(title))
			{
				dictionary["title"] = title;
			}
			this.CallFB("AppRequest", Json.Serialize(dictionary));
		}

		// Token: 0x06001259 RID: 4697 RVA: 0x0004CB6C File Offset: 0x0004AD6C
		public void OnAppRequestsComplete(string message)
		{
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Json.Deserialize(message);
			if (dictionary.ContainsKey("callback_id"))
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				string uniqueId = (string)dictionary["callback_id"];
				dictionary.Remove("callback_id");
				if (dictionary.Count > 0)
				{
					List<string> list = new List<string>(dictionary.Count - 1);
					foreach (string text in dictionary.Keys)
					{
						if (!text.StartsWith("to"))
						{
							dictionary2[text] = dictionary[text];
						}
						else
						{
							list.Add((string)dictionary[text]);
						}
					}
					dictionary2.Add("to", list);
					dictionary.Clear();
					base.OnFacebookResponse(uniqueId, new FBResult(Json.Serialize(dictionary2), null));
				}
				else
				{
					base.OnFacebookResponse(uniqueId, new FBResult(Json.Serialize(dictionary2), "Malformed request response.  Please file a bug with facebook here: https://developers.facebook.com/bugs/create"));
				}
			}
		}

		// Token: 0x0600125A RID: 4698 RVA: 0x0004CCA4 File Offset: 0x0004AEA4
		public override void FeedRequest(string toId = "", string link = "", string linkName = "", string linkCaption = "", string linkDescription = "", string picture = "", string mediaSource = "", string actionName = "", string actionLink = "", string reference = "", Dictionary<string, string[]> properties = null, FacebookDelegate callback = null)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (callback != null)
			{
				dictionary["callback_id"] = base.AddFacebookDelegate(callback);
			}
			if (!string.IsNullOrEmpty(toId))
			{
				dictionary.Add("to", toId);
			}
			if (!string.IsNullOrEmpty(link))
			{
				dictionary.Add("link", link);
			}
			if (!string.IsNullOrEmpty(linkName))
			{
				dictionary.Add("name", linkName);
			}
			if (!string.IsNullOrEmpty(linkCaption))
			{
				dictionary.Add("caption", linkCaption);
			}
			if (!string.IsNullOrEmpty(linkDescription))
			{
				dictionary.Add("description", linkDescription);
			}
			if (!string.IsNullOrEmpty(picture))
			{
				dictionary.Add("picture", picture);
			}
			if (!string.IsNullOrEmpty(mediaSource))
			{
				dictionary.Add("source", mediaSource);
			}
			if (!string.IsNullOrEmpty(actionName) && !string.IsNullOrEmpty(actionLink))
			{
				dictionary.Add("actions", new Dictionary<string, object>[]
				{
					new Dictionary<string, object>
					{
						{
							"name",
							actionName
						},
						{
							"link",
							actionLink
						}
					}
				});
			}
			if (!string.IsNullOrEmpty(reference))
			{
				dictionary.Add("ref", reference);
			}
			if (properties != null)
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				foreach (KeyValuePair<string, string[]> keyValuePair in properties)
				{
					if (keyValuePair.Value.Length >= 1)
					{
						if (keyValuePair.Value.Length == 1)
						{
							dictionary2.Add(keyValuePair.Key, keyValuePair.Value[0]);
						}
						else
						{
							Dictionary<string, object> dictionary3 = new Dictionary<string, object>();
							dictionary3.Add("text", keyValuePair.Value[0]);
							dictionary3.Add("href", keyValuePair.Value[1]);
							dictionary2.Add(keyValuePair.Key, dictionary3);
						}
					}
				}
				dictionary.Add("properties", dictionary2);
			}
			this.CallFB("FeedRequest", Json.Serialize(dictionary));
		}

		// Token: 0x0600125B RID: 4699 RVA: 0x0004CED8 File Offset: 0x0004B0D8
		public void OnFeedRequestComplete(string message)
		{
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Json.Deserialize(message);
			if (dictionary.ContainsKey("callback_id"))
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				string uniqueId = (string)dictionary["callback_id"];
				dictionary.Remove("callback_id");
				if (dictionary.Count > 0)
				{
					foreach (string key in dictionary.Keys)
					{
						dictionary2[key] = dictionary[key];
					}
					dictionary.Clear();
					base.OnFacebookResponse(uniqueId, new FBResult(Json.Serialize(dictionary2), null));
				}
				else
				{
					base.OnFacebookResponse(uniqueId, new FBResult(Json.Serialize(dictionary2), "Malformed request response.  Please file a bug with facebook here: https://developers.facebook.com/bugs/create"));
				}
			}
		}

		// Token: 0x0600125C RID: 4700 RVA: 0x0004CFC8 File Offset: 0x0004B1C8
		public override void Pay(string product, string action = "purchaseitem", int quantity = 1, int? quantityMin = null, int? quantityMax = null, string requestId = null, string pricepointId = null, string testCurrency = null, FacebookDelegate callback = null)
		{
			throw new PlatformNotSupportedException("There is no Facebook Pay Dialog on Android");
		}

		// Token: 0x0600125D RID: 4701 RVA: 0x0004CFD4 File Offset: 0x0004B1D4
		public override void GameGroupCreate(string name, string description, string privacy = "CLOSED", FacebookDelegate callback = null)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["name"] = name;
			dictionary["description"] = description;
			dictionary["privacy"] = privacy;
			if (callback != null)
			{
				dictionary["callback_id"] = base.AddFacebookDelegate(callback);
			}
			this.CallFB("GameGroupCreate", Json.Serialize(dictionary));
		}

		// Token: 0x0600125E RID: 4702 RVA: 0x0004D038 File Offset: 0x0004B238
		public override void GameGroupJoin(string id, FacebookDelegate callback = null)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["id"] = id;
			if (callback != null)
			{
				dictionary["callback_id"] = base.AddFacebookDelegate(callback);
			}
			this.CallFB("GameGroupJoin", Json.Serialize(dictionary));
		}

		// Token: 0x0600125F RID: 4703 RVA: 0x0004D080 File Offset: 0x0004B280
		public override void GetDeepLink(FacebookDelegate callback)
		{
			if (callback != null)
			{
				this.deepLinkDelegate = callback;
				this.CallFB("GetDeepLink", string.Empty);
			}
		}

		// Token: 0x06001260 RID: 4704 RVA: 0x0004D0A0 File Offset: 0x0004B2A0
		public void OnGetDeepLinkComplete(string message)
		{
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Json.Deserialize(message);
			if (this.deepLinkDelegate != null)
			{
				object empty = string.Empty;
				dictionary.TryGetValue("deep_link", out empty);
				this.deepLinkDelegate(new FBResult(empty.ToString(), null));
			}
		}

		// Token: 0x06001261 RID: 4705 RVA: 0x0004D0F0 File Offset: 0x0004B2F0
		public override void AppEventsLogEvent(string logEvent, float? valueToSum = null, Dictionary<string, object> parameters = null)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["logEvent"] = logEvent;
			if (valueToSum != null)
			{
				dictionary["valueToSum"] = valueToSum.Value;
			}
			if (parameters != null)
			{
				dictionary["parameters"] = this.ToStringDict(parameters);
			}
			this.CallFB("AppEvents", Json.Serialize(dictionary));
		}

		// Token: 0x06001262 RID: 4706 RVA: 0x0004D15C File Offset: 0x0004B35C
		public override void AppEventsLogPurchase(float logPurchase, string currency = "USD", Dictionary<string, object> parameters = null)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["logPurchase"] = logPurchase;
			dictionary["currency"] = (string.IsNullOrEmpty(currency) ? "USD" : currency);
			if (parameters != null)
			{
				dictionary["parameters"] = this.ToStringDict(parameters);
			}
			this.CallFB("AppEvents", Json.Serialize(dictionary));
		}

		// Token: 0x06001263 RID: 4707 RVA: 0x0004D1CC File Offset: 0x0004B3CC
		public override void PublishInstall(string appId, FacebookDelegate callback = null)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(2);
			dictionary["app_id"] = appId;
			if (callback != null)
			{
				dictionary["callback_id"] = base.AddFacebookDelegate(callback);
			}
			this.CallFB("PublishInstall", Json.Serialize(dictionary));
		}

		// Token: 0x06001264 RID: 4708 RVA: 0x0004D218 File Offset: 0x0004B418
		public void OnPublishInstallComplete(string message)
		{
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Json.Deserialize(message);
			if (dictionary.ContainsKey("callback_id"))
			{
				base.OnFacebookResponse((string)dictionary["callback_id"], new FBResult(string.Empty, null));
			}
		}

		// Token: 0x06001265 RID: 4709 RVA: 0x0004D264 File Offset: 0x0004B464
		public override void ActivateApp(string appId = null)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(1);
			if (!string.IsNullOrEmpty(appId))
			{
				dictionary["app_id"] = appId;
			}
			this.CallFB("ActivateApp", Json.Serialize(dictionary));
		}

		// Token: 0x06001266 RID: 4710 RVA: 0x0004D2A0 File Offset: 0x0004B4A0
		private Dictionary<string, string> ToStringDict(Dictionary<string, object> dict)
		{
			if (dict == null)
			{
				return null;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (KeyValuePair<string, object> keyValuePair in dict)
			{
				dictionary[keyValuePair.Key] = keyValuePair.Value.ToString();
			}
			return dictionary;
		}

		// Token: 0x06001267 RID: 4711 RVA: 0x0004D324 File Offset: 0x0004B524
		private DateTime FromTimestamp(int timestamp)
		{
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0);
			return dateTime.AddSeconds((double)timestamp);
		}

		// Token: 0x04000CDA RID: 3290
		public const int BrowserDialogMode = 0;

		// Token: 0x04000CDB RID: 3291
		private const string AndroidJavaFacebookClass = "com.facebook.unity.FB";

		// Token: 0x04000CDC RID: 3292
		private const string CallbackIdKey = "callback_id";

		// Token: 0x04000CDD RID: 3293
		private string keyHash;

		// Token: 0x04000CDE RID: 3294
		private FacebookDelegate deepLinkDelegate;

		// Token: 0x04000CDF RID: 3295
		private AndroidJavaClass fbJava;

		// Token: 0x04000CE0 RID: 3296
		private InitDelegate onInitComplete;
	}
}
