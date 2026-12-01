using System;
using System.Collections;
using Facebook;

namespace EB.Sparx
{
	// Token: 0x0200051F RID: 1311
	public class FacebookManager : Manager
	{
		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x0600224A RID: 8778 RVA: 0x0008C320 File Offset: 0x0008A520
		public bool IsLoggedIn
		{
			get
			{
				return this._sdkInitialized && FB.IsLoggedIn;
			}
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x0600224B RID: 8779 RVA: 0x0008C338 File Offset: 0x0008A538
		public string AccessToken
		{
			get
			{
				return (!this._sdkInitialized) ? string.Empty : FB.AccessToken;
			}
		}

		// Token: 0x0600224C RID: 8780 RVA: 0x0008C354 File Offset: 0x0008A554
		public override void Initialize(Config config)
		{
		}

		// Token: 0x0600224D RID: 8781 RVA: 0x0008C358 File Offset: 0x0008A558
		public void InitializeSDK(object options, Action<string, bool> callback)
		{
			if (this._sdkInitialized)
			{
				callback(null, true);
				return;
			}
			Debug.Log("FacebookSDK initailize {0}", new object[]
			{
				options
			});
			string text = Dot.String("appId", options, string.Empty);
			if (string.IsNullOrEmpty(text))
			{
				Debug.Log("Facebook disabled", new object[0]);
				callback(null, false);
				return;
			}
			string[] appIds = FBSettings.Instance.AppIds;
			int num = Array.IndexOf<string>(appIds, text);
			if (num < 0)
			{
				Debug.LogError("AppId {0} is missing from FBSettings. Please add to the settings object", new object[]
				{
					text
				});
				callback(null, false);
				return;
			}
			FBSettings.Instance.SetAppIndex(num);
			FBSettings.Logging = Dot.Bool("logging", options, FBSettings.Logging);
			FBSettings.Xfbml = Dot.Bool("xfbml", options, FBSettings.Xfbml);
			FBSettings.Status = Dot.Bool("status", options, FBSettings.Status);
			FBSettings.Cookie = Dot.Bool("cookie", options, FBSettings.Cookie);
			FBSettings.IosURLSuffix = Dot.String("suffix", options, FBSettings.IosURLSuffix);
			Nanigans.Init(text);
			FB.Init(delegate()
			{
				this._sdkInitialized = true;
				try
				{
					FB.ActivateApp();
				}
				catch
				{
				}
				if (FB.IsLoggedIn)
				{
					this.DoMe(delegate(string err)
					{
						callback(null, true);
					});
				}
				else
				{
					callback(null, true);
				}
			}, new HideUnityDelegate(this.OnHideUnity), null);
		}

		// Token: 0x0600224E RID: 8782 RVA: 0x0008C4B4 File Offset: 0x0008A6B4
		public void Login(string[] scope, Action<string> callback)
		{
			if (!this._sdkInitialized)
			{
				callback("ID_SPARX_ERROR_FACEBOOK_INIT");
				return;
			}
			this.DoCheckPermissionsAndLogin(scope, callback);
		}

		// Token: 0x0600224F RID: 8783 RVA: 0x0008C4D8 File Offset: 0x0008A6D8
		private void DoCheckPermissionsAndLogin(string[] scope, Action<string> callback)
		{
			if (this.IsLoggedIn)
			{
				this.DoMe(delegate(string err)
				{
					if (!string.IsNullOrEmpty(err))
					{
						callback(err);
						return;
					}
					if (this.HasPermissions(scope))
					{
						callback(null);
					}
					else
					{
						this.DoLogin(scope, callback);
					}
				});
			}
			else
			{
				this.DoLogin(scope, callback);
			}
		}

		// Token: 0x06002250 RID: 8784 RVA: 0x0008C534 File Offset: 0x0008A734
		private bool HasPermissions(string[] scope)
		{
			Hashtable obj = Dot.Object("permissions", this._me, null);
			bool flag = true;
			foreach (string name in scope)
			{
				flag &= (Dot.Integer(name, obj, 0) == 1);
			}
			return flag;
		}

		// Token: 0x06002251 RID: 8785 RVA: 0x0008C584 File Offset: 0x0008A784
		private void DoMe(Action<string> callback)
		{
			if (this._me != null)
			{
				callback(null);
				return;
			}
			FB.API("/me?fields=first_name,last_name,name,email,birthday,name,permissions", HttpMethod.GET, delegate(FBResult result)
			{
				if (!string.IsNullOrEmpty(result.Error))
				{
					Debug.LogError("Failed to fetch me from facebook! " + result.Error, new object[0]);
					callback("ID_SPARX_ERROR_FACEBOOK");
					return;
				}
				this._me = JSON.Parse(result.Text);
				Debug.Log("Me: {0}", new object[]
				{
					this._me
				});
				callback(null);
			}, null);
		}

		// Token: 0x06002252 RID: 8786 RVA: 0x0008C5DC File Offset: 0x0008A7DC
		private void DoLogin(string[] scope, Action<string> callback)
		{
			FB.Login(ArrayUtils.Join(scope, ','), delegate(FBResult result)
			{
				Debug.Log("Facebook login result: " + result.Text, new object[0]);
				if (!string.IsNullOrEmpty(result.Error))
				{
					Debug.LogError("Failed to login with facebook! " + result.Error, new object[0]);
					callback(Localizer.Format("ID_SPARX_ERROR_FACEBOOK_LOGIN", new object[]
					{
						result.Error
					}));
					return;
				}
				if (FB.IsLoggedIn)
				{
					this._me = null;
					this.DoMe(callback);
				}
				else
				{
					Debug.Log("FBLogin canceled!", new object[0]);
					callback(null);
				}
			});
		}

		// Token: 0x06002253 RID: 8787 RVA: 0x0008C618 File Offset: 0x0008A818
		private void OnHideUnity(bool isUnityShown)
		{
		}

		// Token: 0x040015B3 RID: 5555
		private bool _sdkInitialized;

		// Token: 0x040015B4 RID: 5556
		private object _me;
	}
}
