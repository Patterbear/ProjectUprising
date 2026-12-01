using System;
using System.Collections;
using System.Collections.Generic;
using Facebook.MiniJSON;
using UnityEngine;

namespace Facebook
{
	// Token: 0x02000319 RID: 793
	internal class EditorFacebook : AbstractFacebook, IFacebook
	{
		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x0600126D RID: 4717 RVA: 0x0004D374 File Offset: 0x0004B574
		// (set) Token: 0x0600126E RID: 4718 RVA: 0x0004D378 File Offset: 0x0004B578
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

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x0600126F RID: 4719 RVA: 0x0004D37C File Offset: 0x0004B57C
		// (set) Token: 0x06001270 RID: 4720 RVA: 0x0004D384 File Offset: 0x0004B584
		public override bool LimitEventUsage
		{
			get
			{
				return this.limitEventUsage;
			}
			set
			{
				this.limitEventUsage = value;
			}
		}

		// Token: 0x06001271 RID: 4721 RVA: 0x0004D390 File Offset: 0x0004B590
		protected override void OnAwake()
		{
			base.StartCoroutine(FB.RemoteFacebookLoader.LoadFacebookClass("CanvasFacebook", new FB.RemoteFacebookLoader.LoadedDllCallback(this.OnDllLoaded)));
		}

		// Token: 0x06001272 RID: 4722 RVA: 0x0004D3B0 File Offset: 0x0004B5B0
		public override void Init(InitDelegate onInitComplete, string appId, bool cookie = false, bool logging = true, bool status = true, bool xfbml = false, string channelUrl = "", string authResponse = null, bool frictionlessRequests = false, HideUnityDelegate hideUnityDelegate = null)
		{
			base.StartCoroutine(this.OnInit(onInitComplete, appId, cookie, logging, status, xfbml, channelUrl, authResponse, frictionlessRequests, hideUnityDelegate));
		}

		// Token: 0x06001273 RID: 4723 RVA: 0x0004D3DC File Offset: 0x0004B5DC
		private IEnumerator OnInit(InitDelegate onInitComplete, string appId, bool cookie = false, bool logging = true, bool status = true, bool xfbml = false, string channelUrl = "", string authResponse = null, bool frictionlessRequests = false, HideUnityDelegate hideUnityDelegate = null)
		{
			while (this.fb == null)
			{
				yield return null;
			}
			this.fb.Init(onInitComplete, appId, cookie, logging, status, xfbml, channelUrl, authResponse, frictionlessRequests, hideUnityDelegate);
			this.isInitialized = true;
			if (onInitComplete != null)
			{
				onInitComplete();
			}
			yield break;
		}

		// Token: 0x06001274 RID: 4724 RVA: 0x0004D494 File Offset: 0x0004B694
		private void OnDllLoaded(IFacebook fb)
		{
			this.fb = (AbstractFacebook)fb;
		}

		// Token: 0x06001275 RID: 4725 RVA: 0x0004D4A4 File Offset: 0x0004B6A4
		public override void Login(string scope = "", FacebookDelegate callback = null)
		{
			base.AddAuthDelegate(callback);
			FBComponentFactory.GetComponent<EditorFacebookAccessToken>(IfNotExist.AddNew);
		}

		// Token: 0x06001276 RID: 4726 RVA: 0x0004D4B4 File Offset: 0x0004B6B4
		public override void Logout()
		{
			this.isLoggedIn = false;
			this.userId = string.Empty;
			this.accessToken = string.Empty;
			this.fb.UserId = string.Empty;
			this.fb.AccessToken = string.Empty;
		}

		// Token: 0x06001277 RID: 4727 RVA: 0x0004D4F4 File Offset: 0x0004B6F4
		public override void AppRequest(string message, OGActionType actionType, string objectId, string[] to = null, List<object> filters = null, string[] excludeIds = null, int? maxRecipients = null, string data = "", string title = "", FacebookDelegate callback = null)
		{
			this.fb.AppRequest(message, actionType, objectId, to, filters, excludeIds, maxRecipients, data, title, callback);
		}

		// Token: 0x06001278 RID: 4728 RVA: 0x0004D520 File Offset: 0x0004B720
		public override void FeedRequest(string toId = "", string link = "", string linkName = "", string linkCaption = "", string linkDescription = "", string picture = "", string mediaSource = "", string actionName = "", string actionLink = "", string reference = "", Dictionary<string, string[]> properties = null, FacebookDelegate callback = null)
		{
			this.fb.FeedRequest(toId, link, linkName, linkCaption, linkDescription, picture, mediaSource, actionName, actionLink, reference, properties, callback);
		}

		// Token: 0x06001279 RID: 4729 RVA: 0x0004D550 File Offset: 0x0004B750
		public override void Pay(string product, string action = "purchaseitem", int quantity = 1, int? quantityMin = null, int? quantityMax = null, string requestId = null, string pricepointId = null, string testCurrency = null, FacebookDelegate callback = null)
		{
			FbDebug.Info("Pay method only works with Facebook Canvas.  Does nothing in the Unity Editor, iOS or Android");
		}

		// Token: 0x0600127A RID: 4730 RVA: 0x0004D55C File Offset: 0x0004B75C
		public override void GameGroupCreate(string name, string description, string privacy = "CLOSED", FacebookDelegate callback = null)
		{
			throw new PlatformNotSupportedException("There is no Facebook GameGroupCreate Dialog on Editor");
		}

		// Token: 0x0600127B RID: 4731 RVA: 0x0004D568 File Offset: 0x0004B768
		public override void GameGroupJoin(string id, FacebookDelegate callback = null)
		{
			throw new PlatformNotSupportedException("There is no Facebook GameGroupJoin Dialog on Editor");
		}

		// Token: 0x0600127C RID: 4732 RVA: 0x0004D574 File Offset: 0x0004B774
		public override void GetAuthResponse(FacebookDelegate callback = null)
		{
			this.fb.GetAuthResponse(callback);
		}

		// Token: 0x0600127D RID: 4733 RVA: 0x0004D584 File Offset: 0x0004B784
		public override void PublishInstall(string appId, FacebookDelegate callback = null)
		{
		}

		// Token: 0x0600127E RID: 4734 RVA: 0x0004D588 File Offset: 0x0004B788
		public override void ActivateApp(string appId = null)
		{
			FbDebug.Info("This only needs to be called for iOS or Android.");
		}

		// Token: 0x0600127F RID: 4735 RVA: 0x0004D594 File Offset: 0x0004B794
		public override void GetDeepLink(FacebookDelegate callback)
		{
			FbDebug.Info("No Deep Linking in the Editor");
			if (callback != null)
			{
				callback(new FBResult("<platform dependent>", null));
			}
		}

		// Token: 0x06001280 RID: 4736 RVA: 0x0004D5B8 File Offset: 0x0004B7B8
		public override void AppEventsLogEvent(string logEvent, float? valueToSum = null, Dictionary<string, object> parameters = null)
		{
			FbDebug.Log("Pew! Pretending to send this off.  Doesn't actually work in the editor");
		}

		// Token: 0x06001281 RID: 4737 RVA: 0x0004D5C4 File Offset: 0x0004B7C4
		public override void AppEventsLogPurchase(float logPurchase, string currency = "USD", Dictionary<string, object> parameters = null)
		{
			FbDebug.Log("Pew! Pretending to send this off.  Doesn't actually work in the editor");
		}

		// Token: 0x06001282 RID: 4738 RVA: 0x0004D5D0 File Offset: 0x0004B7D0
		public void MockLoginCallback(FBResult result)
		{
			UnityEngine.Object.Destroy(FBComponentFactory.GetComponent<EditorFacebookAccessToken>(IfNotExist.AddNew));
			if (result.Error != null)
			{
				this.BadAccessToken(result.Error);
				return;
			}
			try
			{
				List<object> list = (List<object>)Json.Deserialize(result.Text);
				List<string> list2 = new List<string>();
				foreach (object obj in list)
				{
					if (obj is Dictionary<string, object>)
					{
						Dictionary<string, object> dictionary = (Dictionary<string, object>)obj;
						if (dictionary.ContainsKey("body"))
						{
							list2.Add((string)dictionary["body"]);
						}
					}
				}
				Dictionary<string, object> dictionary2 = (Dictionary<string, object>)Json.Deserialize(list2[0]);
				Dictionary<string, object> dictionary3 = (Dictionary<string, object>)Json.Deserialize(list2[1]);
				if (FB.AppId != (string)dictionary3["id"])
				{
					this.BadAccessToken("Access token is not for current app id: " + FB.AppId);
				}
				else
				{
					this.userId = (string)dictionary2["id"];
					this.fb.UserId = this.userId;
					this.fb.AccessToken = this.accessToken;
					this.isLoggedIn = true;
					base.OnAuthResponse(new FBResult(string.Empty, null));
				}
			}
			catch (Exception ex)
			{
				this.BadAccessToken("Could not get data from access token: " + ex.Message);
			}
		}

		// Token: 0x06001283 RID: 4739 RVA: 0x0004D798 File Offset: 0x0004B998
		public void MockCancelledLoginCallback()
		{
			base.OnAuthResponse(new FBResult(string.Empty, null));
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x0004D7AC File Offset: 0x0004B9AC
		private void BadAccessToken(string error)
		{
			FbDebug.Error(error);
			this.userId = string.Empty;
			this.fb.UserId = string.Empty;
			this.accessToken = string.Empty;
			this.fb.AccessToken = string.Empty;
			FBComponentFactory.GetComponent<EditorFacebookAccessToken>(IfNotExist.AddNew);
		}

		// Token: 0x04000CE1 RID: 3297
		private AbstractFacebook fb;

		// Token: 0x04000CE2 RID: 3298
		private FacebookDelegate loginCallback;
	}
}
