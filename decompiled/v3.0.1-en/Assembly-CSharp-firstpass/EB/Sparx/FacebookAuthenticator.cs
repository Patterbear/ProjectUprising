using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004D3 RID: 1235
	public class FacebookAuthenticator : Authenticator
	{
		// Token: 0x06001F1B RID: 7963 RVA: 0x00081CF8 File Offset: 0x0007FEF8
		public void Init(object initData, Action<string, bool> callback)
		{
			this._scope = (string[])Dot.Array("scope", initData, Dot.EmptyArray).ToArray(typeof(string));
			this._manager = Hub.Instance.FacebookManager;
			this._manager.InitializeSDK(initData, callback);
		}

		// Token: 0x06001F1C RID: 7964 RVA: 0x00081D4C File Offset: 0x0007FF4C
		private Hashtable GetCredentials()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["access_token"] = this._manager.AccessToken;
			return hashtable;
		}

		// Token: 0x06001F1D RID: 7965 RVA: 0x00081D78 File Offset: 0x0007FF78
		public AuthData GetAuthData(object obj)
		{
			return new FacebookAuthenticator.FacebookAuthData(this, obj);
		}

		// Token: 0x06001F1E RID: 7966 RVA: 0x00081D84 File Offset: 0x0007FF84
		public void Logout()
		{
			FB.Logout();
		}

		// Token: 0x06001F1F RID: 7967 RVA: 0x00081D8C File Offset: 0x0007FF8C
		public void Authenticate(bool silent, Action<string, object> callback)
		{
			if (!silent)
			{
				this._manager.Login(this._scope, delegate(string err)
				{
					if (!string.IsNullOrEmpty(err))
					{
						callback(err, null);
						return;
					}
					if (this.IsLoggedIn)
					{
						callback(null, this.GetCredentials());
						return;
					}
					callback(null, null);
				});
				return;
			}
			if (this.IsLoggedIn)
			{
				callback(null, this.GetCredentials());
				return;
			}
			callback(null, null);
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06001F20 RID: 7968 RVA: 0x00081DFC File Offset: 0x0007FFFC
		public string Name
		{
			get
			{
				return "facebook";
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06001F21 RID: 7969 RVA: 0x00081E04 File Offset: 0x00080004
		public bool IsLoggedIn
		{
			get
			{
				return this._manager.IsLoggedIn;
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06001F22 RID: 7970 RVA: 0x00081E14 File Offset: 0x00080014
		public AuthenticatorQuailty Quailty
		{
			get
			{
				return AuthenticatorQuailty.High;
			}
		}

		// Token: 0x04001435 RID: 5173
		public const string AuthName = "facebook";

		// Token: 0x04001436 RID: 5174
		public string[] _scope;

		// Token: 0x04001437 RID: 5175
		public FacebookManager _manager;

		// Token: 0x020004D4 RID: 1236
		private class FacebookAuthData : AuthData
		{
			// Token: 0x06001F23 RID: 7971 RVA: 0x00081E18 File Offset: 0x00080018
			public FacebookAuthData(Authenticator auth, object obj) : base(auth, obj)
			{
			}

			// Token: 0x17000453 RID: 1107
			// (get) Token: 0x06001F24 RID: 7972 RVA: 0x00081E24 File Offset: 0x00080024
			public override string Name
			{
				get
				{
					string str = Dot.String("first_name", base.Data, string.Empty);
					string str2 = Dot.String("last_name", base.Data, string.Empty);
					return str + " " + str2;
				}
			}

			// Token: 0x17000454 RID: 1108
			// (get) Token: 0x06001F25 RID: 7973 RVA: 0x00081E6C File Offset: 0x0008006C
			public override string Email
			{
				get
				{
					return Dot.String("email", base.Data, string.Empty);
				}
			}
		}
	}
}
