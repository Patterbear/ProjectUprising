using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004E3 RID: 1251
	public class DefaultLoginListener : LoginListener
	{
		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06001FF9 RID: 8185 RVA: 0x00083AC8 File Offset: 0x00081CC8
		// (set) Token: 0x06001FFA RID: 8186 RVA: 0x00083ADC File Offset: 0x00081CDC
		protected string LastLoginName
		{
			get
			{
				return SecurePrefs.GetString("last-auth", DeviceAuthenticator.AuthName);
			}
			set
			{
				SecurePrefs.SetString("last-auth", value);
			}
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06001FFB RID: 8187 RVA: 0x00083AEC File Offset: 0x00081CEC
		protected string PlatformName
		{
			get
			{
				return GoogleAuthenticator.AuthName;
			}
		}

		// Token: 0x06001FFC RID: 8188 RVA: 0x00083AF4 File Offset: 0x00081CF4
		protected Authenticator GetBest(Account account, Authenticator bestAuthenticator = null)
		{
			if (account != null)
			{
				foreach (AuthData authData in account.Authenticators)
				{
					if (bestAuthenticator == null || authData.Authenticator.Quailty > bestAuthenticator.Quailty)
					{
						bestAuthenticator = authData.Authenticator;
					}
				}
			}
			return bestAuthenticator;
		}

		// Token: 0x06001FFD RID: 8189 RVA: 0x00083B4C File Offset: 0x00081D4C
		protected Authenticator GetBest(Authenticator bestAuthenticator)
		{
			foreach (Authenticator authenticator in Hub.Instance.LoginManager.Authenticators)
			{
				if (authenticator.IsLoggedIn && authenticator.Quailty > bestAuthenticator.Quailty)
				{
					bestAuthenticator = authenticator;
				}
			}
			return bestAuthenticator;
		}

		// Token: 0x06001FFE RID: 8190 RVA: 0x00083BA4 File Offset: 0x00081DA4
		protected Authenticator FindAuthenticator(Account[] accounts, string name)
		{
			foreach (Account account in accounts)
			{
				AuthData authData = account.GetAuthData(name);
				if (authData != null)
				{
					return authData.Authenticator;
				}
			}
			return null;
		}

		// Token: 0x06001FFF RID: 8191 RVA: 0x00083BE4 File Offset: 0x00081DE4
		protected Authenticator GetAuthenticator(string name)
		{
			return Hub.Instance.LoginManager.GetAuthenticator(name);
		}

		// Token: 0x06002000 RID: 8192 RVA: 0x00083BF8 File Offset: 0x00081DF8
		public virtual void SelectNewOrContinue(Account account)
		{
			Authenticator best = this.GetBest(account, null);
			Hub.Instance.LoginManager.Login(best);
		}

		// Token: 0x06002001 RID: 8193 RVA: 0x00083C20 File Offset: 0x00081E20
		public virtual void OnLoginStateChanged(LoginState state)
		{
		}

		// Token: 0x06002002 RID: 8194 RVA: 0x00083C24 File Offset: 0x00081E24
		public virtual void SelectAccount(Account[] accounts)
		{
			Authenticator authenticator = this.FindAuthenticator(accounts, this.LastLoginName);
			if (authenticator != null)
			{
				this.Login(authenticator);
				return;
			}
			authenticator = this.FindAuthenticator(accounts, DeviceAuthenticator.AuthName);
			if (authenticator != null)
			{
				this.Login(authenticator);
				return;
			}
			Account account = accounts[0];
			for (int i = 1; i < accounts.Length; i++)
			{
				if (accounts[i].User.LoginDate > account.User.LoginDate)
				{
					account = accounts[i];
				}
			}
			authenticator = this.GetBest(account, null);
			this.Login(authenticator);
		}

		// Token: 0x06002003 RID: 8195 RVA: 0x00083CB4 File Offset: 0x00081EB4
		protected virtual void Login(Authenticator auth)
		{
			if (auth == null)
			{
				Debug.LogError("Error logging in with NULL authenticator, defaulting to device", new object[0]);
				auth = this.GetAuthenticator(DeviceAuthenticator.AuthName);
			}
			Hub.Instance.LoginManager.Login(auth);
		}

		// Token: 0x06002004 RID: 8196 RVA: 0x00083CF4 File Offset: 0x00081EF4
		public virtual void OnEnumerate(Account[] accounts)
		{
			this._linkPlatform = false;
			if (this.FindAuthenticator(accounts, this.PlatformName) == null)
			{
				Authenticator authenticator = this.GetAuthenticator(this.PlatformName);
				if (authenticator != null && authenticator.IsLoggedIn)
				{
					this._linkPlatform = true;
				}
			}
			Authenticator authenticator2 = this.GetAuthenticator(DeviceAuthenticator.AuthName);
			if (accounts.Length == 0)
			{
				authenticator2 = this.GetBest(authenticator2);
				Hub.Instance.LoginManager.Login(authenticator2);
			}
			else if (accounts.Length == 1)
			{
				AuthData authData = accounts[0].GetAuthData(DeviceAuthenticator.AuthName);
				if (authData != null)
				{
					authenticator2 = this.GetBest(accounts[0], authenticator2);
					Hub.Instance.LoginManager.Login(authenticator2);
				}
				else
				{
					this.SelectNewOrContinue(accounts[0]);
				}
			}
			else
			{
				this.SelectAccount(accounts);
			}
		}

		// Token: 0x06002005 RID: 8197 RVA: 0x00083DC4 File Offset: 0x00081FC4
		public virtual void OnLoggedIn()
		{
			Util.BroadcastMessage("OnLoggedIn");
			if (this._linkPlatform)
			{
				this._linkPlatform = false;
				Debug.Log("Trying to link account to platform account", new object[0]);
				Hub.Instance.LoginManager.Link(this.PlatformName);
			}
			this.LastLoginName = Hub.Instance.LoginManager.AuthenticatorName;
		}

		// Token: 0x06002006 RID: 8198 RVA: 0x00083E28 File Offset: 0x00082028
		public virtual void OnLoginFailed(string error)
		{
			this.OnLoginFailed(error, null);
		}

		// Token: 0x06002007 RID: 8199 RVA: 0x00083E34 File Offset: 0x00082034
		public virtual void OnLoginFailed(string error, Response response)
		{
			Util.BroadcastMessage("OnLoginFailed", error);
		}

		// Token: 0x06002008 RID: 8200 RVA: 0x00083E44 File Offset: 0x00082044
		public virtual void OnDisconnected(string error)
		{
			this.OnDisconnected(error, null);
		}

		// Token: 0x06002009 RID: 8201 RVA: 0x00083E50 File Offset: 0x00082050
		public virtual void OnDisconnected(string error, Response response)
		{
			Util.BroadcastMessage("OnDisconnected", error);
		}

		// Token: 0x0600200A RID: 8202 RVA: 0x00083E60 File Offset: 0x00082060
		public virtual void OnUpdateRequired(string storeUrl)
		{
			Util.BroadcastMessage("OnUpdateRequire", storeUrl);
		}

		// Token: 0x0600200B RID: 8203 RVA: 0x00083E70 File Offset: 0x00082070
		public virtual void OnLoginSupportUrl(string err, string url)
		{
			Hashtable hashtable = new Hashtable();
			hashtable["err"] = err;
			hashtable["url"] = url;
			Util.BroadcastMessage("OnLoginSupportUrl", hashtable);
		}

		// Token: 0x0600200C RID: 8204 RVA: 0x00083EA8 File Offset: 0x000820A8
		public virtual void OnLinkFailed(string authenticatorName, string error)
		{
			Util.BroadcastMessage("OnLinkFailed", error);
		}

		// Token: 0x0600200D RID: 8205 RVA: 0x00083EB8 File Offset: 0x000820B8
		public virtual void OnLinkAlreadyLinked(string authenticatorName)
		{
			Util.BroadcastMessage("OnLinkAlreadyLinked", authenticatorName);
		}

		// Token: 0x0600200E RID: 8206 RVA: 0x00083EC8 File Offset: 0x000820C8
		public virtual void OnLinkSuccess(string authenticatorName)
		{
			Util.BroadcastMessage("OnLinkSuccess", authenticatorName);
		}

		// Token: 0x0600200F RID: 8207 RVA: 0x00083ED8 File Offset: 0x000820D8
		public virtual void OnTermsOfService(object data)
		{
			Debug.LogError("Warning auto-accepting terms of service {0}", new object[]
			{
				data
			});
			Hub.Instance.TosManager.Accept();
		}

		// Token: 0x06002010 RID: 8208 RVA: 0x00083F00 File Offset: 0x00082100
		public virtual void OnAuthenticatorAttempt(string authenticatorName)
		{
		}

		// Token: 0x040014B3 RID: 5299
		protected bool _linkPlatform;
	}
}
