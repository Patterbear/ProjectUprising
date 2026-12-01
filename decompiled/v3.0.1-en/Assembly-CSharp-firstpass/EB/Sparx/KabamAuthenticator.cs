using System;
using System.Collections;
using Kabam;

namespace EB.Sparx
{
	// Token: 0x020004DA RID: 1242
	public class KabamAuthenticator : Authenticator
	{
		// Token: 0x06001F4B RID: 8011 RVA: 0x000822A4 File Offset: 0x000804A4
		public void Init(object initData, Action<string, bool> callback)
		{
			bool obj = Hub.Instance.SodaManager.Init(initData);
			this._soda = Hub.Instance.SodaManager.Plugin;
			this._url = Dot.String("wskeUrl", initData, this._url);
			this._soda.OnKabamAccountLogin = new KabamSODA.OnKabamAccountLoginCallback(this.OnKabamLogin);
			this._soda.OnKabamAccountLoginFailure = new KabamSODA.OnKabamAccountLoginFailureCallback(this.OnKabamLoginFailure);
			callback(null, obj);
		}

		// Token: 0x06001F4C RID: 8012 RVA: 0x00082324 File Offset: 0x00080524
		public AuthData GetAuthData(object obj)
		{
			return new KabamAuthenticator.KabamAuthData(this, obj);
		}

		// Token: 0x06001F4D RID: 8013 RVA: 0x00082330 File Offset: 0x00080530
		public void Logout()
		{
			if (this._soda != null)
			{
				this._soda.Logout();
			}
		}

		// Token: 0x06001F4E RID: 8014 RVA: 0x00082350 File Offset: 0x00080550
		private void OnKabamLogin(string token)
		{
			Debug.Log("OnKabamLoginResult {0}", new object[]
			{
				token
			});
			string arg = null;
			this._loggedIn = true;
			Hashtable hashtable = new Hashtable();
			hashtable["token"] = token;
			hashtable["url"] = this._url;
			object arg2 = hashtable;
			this._events.Emit<string, object>("login", arg, arg2);
		}

		// Token: 0x06001F4F RID: 8015 RVA: 0x000823B4 File Offset: 0x000805B4
		private void OnKabamLoginFailure(AccountError error)
		{
			Debug.Log("OnKabamLoginFailure {0}", new object[]
			{
				error
			});
			string arg = null;
			object arg2 = null;
			if (error == AccountError.INVALID_AUTH_TOKEN || error == AccountError.AUTH_TOKEN_NOT_VALIDATED)
			{
				if (this._silent)
				{
					this._silent = false;
					this._soda.Logout();
					this._soda.KabamAccountLogin(true);
					return;
				}
			}
			else if (error == AccountError.TOO_YOUNG)
			{
				arg = "ID_SPARX_ERROR_KABAM_AGE";
			}
			else if (this._retryNonSilent)
			{
				this._retryNonSilent = false;
				this._soda.Logout();
				this._soda.KabamAccountLogin(true);
				return;
			}
			this._events.Emit<string, object>("login", arg, arg2);
		}

		// Token: 0x06001F50 RID: 8016 RVA: 0x0008246C File Offset: 0x0008066C
		public void Authenticate(bool silent, Action<string, object> callback)
		{
			this._events.Once<string, object>("login", callback);
			this._silent = silent;
			this._retryNonSilent = !silent;
			this._soda.KabamAccountLogin(false);
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06001F51 RID: 8017 RVA: 0x000824A0 File Offset: 0x000806A0
		public string Name
		{
			get
			{
				return KabamAuthenticator.AuthName;
			}
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06001F52 RID: 8018 RVA: 0x000824A8 File Offset: 0x000806A8
		public bool IsLoggedIn
		{
			get
			{
				return this._loggedIn;
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06001F53 RID: 8019 RVA: 0x000824B0 File Offset: 0x000806B0
		public AuthenticatorQuailty Quailty
		{
			get
			{
				return AuthenticatorQuailty.High;
			}
		}

		// Token: 0x04001441 RID: 5185
		public static string AuthName = "wske";

		// Token: 0x04001442 RID: 5186
		private SparxSODA _soda;

		// Token: 0x04001443 RID: 5187
		private EventEmitter _events = new EventEmitter();

		// Token: 0x04001444 RID: 5188
		private string _url = string.Empty;

		// Token: 0x04001445 RID: 5189
		private bool _loggedIn;

		// Token: 0x04001446 RID: 5190
		private bool _silent;

		// Token: 0x04001447 RID: 5191
		private bool _retryNonSilent;

		// Token: 0x020004DB RID: 1243
		private class KabamAuthData : AuthData
		{
			// Token: 0x06001F54 RID: 8020 RVA: 0x000824B4 File Offset: 0x000806B4
			public KabamAuthData(Authenticator auth, object obj) : base(auth, obj)
			{
			}

			// Token: 0x17000464 RID: 1124
			// (get) Token: 0x06001F55 RID: 8021 RVA: 0x000824C0 File Offset: 0x000806C0
			public override string Name
			{
				get
				{
					return Dot.String("username", base.Data, Localizer.GetString("ID_SPARX_KABAM_ACCOUNT_NAME"));
				}
			}

			// Token: 0x17000465 RID: 1125
			// (get) Token: 0x06001F56 RID: 8022 RVA: 0x000824DC File Offset: 0x000806DC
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
