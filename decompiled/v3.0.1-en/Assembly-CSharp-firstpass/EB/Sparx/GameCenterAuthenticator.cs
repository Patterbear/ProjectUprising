using System;

namespace EB.Sparx
{
	// Token: 0x020004D5 RID: 1237
	public class GameCenterAuthenticator : Authenticator
	{
		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06001F28 RID: 7976 RVA: 0x00081EA4 File Offset: 0x000800A4
		// (set) Token: 0x06001F29 RID: 7977 RVA: 0x00081EAC File Offset: 0x000800AC
		public static GameCenterAuthenticator Instance { get; private set; }

		// Token: 0x06001F2A RID: 7978 RVA: 0x00081EB4 File Offset: 0x000800B4
		public void Init(object initData, Action<string, bool> callback)
		{
			bool obj = false;
			callback(null, obj);
		}

		// Token: 0x06001F2B RID: 7979 RVA: 0x00081ECC File Offset: 0x000800CC
		public void Authenticate(bool silent, Action<string, object> callback)
		{
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06001F2C RID: 7980 RVA: 0x00081ED0 File Offset: 0x000800D0
		public string Name
		{
			get
			{
				return GameCenterAuthenticator.AuthName;
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06001F2D RID: 7981 RVA: 0x00081ED8 File Offset: 0x000800D8
		public bool IsLoggedIn
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001F2E RID: 7982 RVA: 0x00081EDC File Offset: 0x000800DC
		public AuthData GetAuthData(object obj)
		{
			return new GameCenterAuthenticator.GameCenterAuthData(this, obj);
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06001F2F RID: 7983 RVA: 0x00081EE8 File Offset: 0x000800E8
		public AuthenticatorQuailty Quailty
		{
			get
			{
				return AuthenticatorQuailty.Med;
			}
		}

		// Token: 0x06001F30 RID: 7984 RVA: 0x00081EEC File Offset: 0x000800EC
		public void Logout()
		{
		}

		// Token: 0x06001F31 RID: 7985 RVA: 0x00081EF0 File Offset: 0x000800F0
		private void CheckId(string id)
		{
			Debug.Log("GameCenterAuthenticator: CheckId: New {0}, Old: {1} ", new object[]
			{
				id,
				this._currentId
			});
			if (id != this._currentId && this.IsLoggedIn && Hub.Instance.State == HubState.Connected && Hub.Instance.LoginManager.AuthenticatorName == GameCenterAuthenticator.AuthName)
			{
				if (string.IsNullOrEmpty(id))
				{
					Hub.Instance.FatalError(Localizer.GetString("ID_SPARX_ERROR_GAMECENTER_LOGGED_OUT"));
				}
				else
				{
					Hub.Instance.FatalError(Localizer.GetString("ID_SPARX_ERROR_GAMECENTER_CHANGED"));
				}
			}
		}

		// Token: 0x06001F32 RID: 7986 RVA: 0x00081F9C File Offset: 0x0008019C
		public void OnAuthenticateError(string error)
		{
			Debug.Log("GameCenterAuthenticator: OnAuthenticateError: {0}", new object[]
			{
				error
			});
			if (this._authCallback != null)
			{
				if (!string.IsNullOrEmpty(error))
				{
					error = "ID_UI_SERVER_CANNOT_CONNECT";
				}
				this._authCallback(error, null);
				this._authCallback = null;
			}
			else
			{
				this.CheckId(string.Empty);
			}
			this._currentId = string.Empty;
		}

		// Token: 0x06001F33 RID: 7987 RVA: 0x0008200C File Offset: 0x0008020C
		public void OnAuthenticate(object data)
		{
			Debug.Log("GameCenterAuthenticator: OnAuthenticate: {0}", new object[]
			{
				data
			});
			string text = Dot.String("id", data, string.Empty);
			if (this._authCallback != null)
			{
				this._authCallback(null, data);
				this._authCallback = null;
			}
			else
			{
				this.CheckId(text);
			}
			this._currentId = text;
		}

		// Token: 0x04001438 RID: 5176
		public static string AuthName = "gamecenter";

		// Token: 0x04001439 RID: 5177
		private string _currentId = string.Empty;

		// Token: 0x0400143A RID: 5178
		private Action<string, object> _authCallback;

		// Token: 0x020004D6 RID: 1238
		private class GameCenterAuthData : AuthData
		{
			// Token: 0x06001F34 RID: 7988 RVA: 0x00082070 File Offset: 0x00080270
			public GameCenterAuthData(Authenticator auth, object obj) : base(auth, obj)
			{
			}

			// Token: 0x17000459 RID: 1113
			// (get) Token: 0x06001F35 RID: 7989 RVA: 0x0008207C File Offset: 0x0008027C
			public override string Name
			{
				get
				{
					return Dot.String("alias", base.Data, string.Empty);
				}
			}

			// Token: 0x1700045A RID: 1114
			// (get) Token: 0x06001F36 RID: 7990 RVA: 0x00082094 File Offset: 0x00080294
			public override string Email
			{
				get
				{
					return string.Empty;
				}
			}
		}
	}
}
