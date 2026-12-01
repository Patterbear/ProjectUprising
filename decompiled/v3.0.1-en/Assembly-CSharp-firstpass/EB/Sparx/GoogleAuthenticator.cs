using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020004D8 RID: 1240
	public class GoogleAuthenticator : Authenticator
	{
		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06001F3D RID: 7997 RVA: 0x00082114 File Offset: 0x00080314
		// (set) Token: 0x06001F3E RID: 7998 RVA: 0x00082124 File Offset: 0x00080324
		private bool TrySilent
		{
			get
			{
				return PlayerPrefs.GetInt("g-silent", 1) == 1;
			}
			set
			{
				PlayerPrefs.SetInt("g-silent", (!value) ? 0 : 1);
				PlayerPrefs.Save();
			}
		}

		// Token: 0x06001F3F RID: 7999 RVA: 0x00082144 File Offset: 0x00080344
		public void Init(object initData, Action<string, bool> callback)
		{
			if (this.TrySilent)
			{
				this._silent = false;
			}
			this._clientId = Dot.String("client_id", initData, string.Empty);
			bool flag = Dot.Bool("enabled", initData, true);
			if (flag)
			{
				this._manager = Hub.Instance.GooglePlayGamesManager;
				flag = (this._manager != null);
			}
			callback(null, flag);
		}

		// Token: 0x06001F40 RID: 8000 RVA: 0x000821B4 File Offset: 0x000803B4
		public void Logout()
		{
			this._silent = true;
			this._manager.Logout();
		}

		// Token: 0x06001F41 RID: 8001 RVA: 0x000821C8 File Offset: 0x000803C8
		public AuthData GetAuthData(object obj)
		{
			return new GoogleAuthenticator.GoogleAuthData(this, obj);
		}

		// Token: 0x06001F42 RID: 8002 RVA: 0x000821D4 File Offset: 0x000803D4
		public void Authenticate(bool silent, Action<string, object> callback)
		{
			silent = (this._silent && silent);
			this._manager.Authenticate(silent, delegate(bool result)
			{
				if (result)
				{
					this._manager.GetToken(this._clientId, delegate(string accessToken)
					{
						if (!string.IsNullOrEmpty(accessToken))
						{
							Hashtable hashtable = new Hashtable();
							hashtable["accessToken"] = accessToken;
							hashtable["email"] = this._manager.GetEmail();
							callback(null, hashtable);
						}
						else
						{
							callback(null, null);
						}
					});
				}
				else
				{
					this.TrySilent = false;
					callback(null, null);
				}
			});
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06001F43 RID: 8003 RVA: 0x00082220 File Offset: 0x00080420
		public string Name
		{
			get
			{
				return GoogleAuthenticator.AuthName;
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06001F44 RID: 8004 RVA: 0x00082228 File Offset: 0x00080428
		public bool IsLoggedIn
		{
			get
			{
				return this._manager.IsLoggedIn;
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06001F45 RID: 8005 RVA: 0x00082238 File Offset: 0x00080438
		public AuthenticatorQuailty Quailty
		{
			get
			{
				return AuthenticatorQuailty.High;
			}
		}

		// Token: 0x0400143C RID: 5180
		private const string kGoogleSilent = "g-silent";

		// Token: 0x0400143D RID: 5181
		public static string AuthName = "google";

		// Token: 0x0400143E RID: 5182
		private GooglePlayGamesManager _manager;

		// Token: 0x0400143F RID: 5183
		private bool _silent = true;

		// Token: 0x04001440 RID: 5184
		private string _clientId = string.Empty;

		// Token: 0x020004D9 RID: 1241
		private class GoogleAuthData : AuthData
		{
			// Token: 0x06001F46 RID: 8006 RVA: 0x0008223C File Offset: 0x0008043C
			public GoogleAuthData(Authenticator auth, object obj) : base(auth, obj)
			{
			}

			// Token: 0x1700045F RID: 1119
			// (get) Token: 0x06001F47 RID: 8007 RVA: 0x00082248 File Offset: 0x00080448
			public override string Name
			{
				get
				{
					return Dot.String("displayName", base.Data, this.Email);
				}
			}

			// Token: 0x17000460 RID: 1120
			// (get) Token: 0x06001F48 RID: 8008 RVA: 0x00082260 File Offset: 0x00080460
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
