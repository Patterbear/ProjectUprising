using System;
using EB;
using EB.Sparx;

// Token: 0x0200060E RID: 1550
public class LoginListenerFusion : DefaultLoginListener
{
	// Token: 0x1400009A RID: 154
	// (add) Token: 0x060031F3 RID: 12787 RVA: 0x0011CB8C File Offset: 0x0011AD8C
	// (remove) Token: 0x060031F4 RID: 12788 RVA: 0x0011CBA8 File Offset: 0x0011ADA8
	public event LoginListenerFusion.LoginHandler LoginEvent;

	// Token: 0x1400009B RID: 155
	// (add) Token: 0x060031F5 RID: 12789 RVA: 0x0011CBC4 File Offset: 0x0011ADC4
	// (remove) Token: 0x060031F6 RID: 12790 RVA: 0x0011CBE0 File Offset: 0x0011ADE0
	public event System.Action<string, Response> LoginFailedEvent;

	// Token: 0x1400009C RID: 156
	// (add) Token: 0x060031F7 RID: 12791 RVA: 0x0011CBFC File Offset: 0x0011ADFC
	// (remove) Token: 0x060031F8 RID: 12792 RVA: 0x0011CC18 File Offset: 0x0011AE18
	public event LoginListenerFusion.LogoffHandler LogoffEvent;

	// Token: 0x1400009D RID: 157
	// (add) Token: 0x060031F9 RID: 12793 RVA: 0x0011CC34 File Offset: 0x0011AE34
	// (remove) Token: 0x060031FA RID: 12794 RVA: 0x0011CC50 File Offset: 0x0011AE50
	public event System.Action<Account[]> ResolveMultipleAccountsEvent;

	// Token: 0x1400009E RID: 158
	// (add) Token: 0x060031FB RID: 12795 RVA: 0x0011CC6C File Offset: 0x0011AE6C
	// (remove) Token: 0x060031FC RID: 12796 RVA: 0x0011CC88 File Offset: 0x0011AE88
	public event System.Action<Account[]> EnumerateEvent;

	// Token: 0x1400009F RID: 159
	// (add) Token: 0x060031FD RID: 12797 RVA: 0x0011CCA4 File Offset: 0x0011AEA4
	// (remove) Token: 0x060031FE RID: 12798 RVA: 0x0011CCC0 File Offset: 0x0011AEC0
	public event System.Action<string> OnLinkEvent;

	// Token: 0x1700072B RID: 1835
	// (get) Token: 0x060031FF RID: 12799 RVA: 0x0011CCDC File Offset: 0x0011AEDC
	// (set) Token: 0x06003200 RID: 12800 RVA: 0x0011CCE4 File Offset: 0x0011AEE4
	public static bool IsLoggedIn { get; private set; }

	// Token: 0x06003201 RID: 12801 RVA: 0x0011CCEC File Offset: 0x0011AEEC
	public void CloseLoginScreen()
	{
	}

	// Token: 0x06003202 RID: 12802 RVA: 0x0011CCF0 File Offset: 0x0011AEF0
	public void EnableInput(bool enabled)
	{
	}

	// Token: 0x06003203 RID: 12803 RVA: 0x0011CCF4 File Offset: 0x0011AEF4
	public override void OnLoggedIn()
	{
		LoginListenerFusion.IsLoggedIn = true;
		base.OnLoggedIn();
		this.SendLoginEvent();
	}

	// Token: 0x06003204 RID: 12804 RVA: 0x0011CD08 File Offset: 0x0011AF08
	public void OnOfflineDataLoaded()
	{
	}

	// Token: 0x06003205 RID: 12805 RVA: 0x0011CD0C File Offset: 0x0011AF0C
	public override void OnLoginFailed(string error)
	{
		this.SendLoginFailedEvent(error, null);
	}

	// Token: 0x06003206 RID: 12806 RVA: 0x0011CD18 File Offset: 0x0011AF18
	public override void OnLoginFailed(string error, Response response)
	{
		this.SendLoginFailedEvent(error, response);
	}

	// Token: 0x06003207 RID: 12807 RVA: 0x0011CD24 File Offset: 0x0011AF24
	public override void OnDisconnected(string error)
	{
		this.OnDisconnected(error, null);
	}

	// Token: 0x06003208 RID: 12808 RVA: 0x0011CD30 File Offset: 0x0011AF30
	public override void OnDisconnected(string error, Response response)
	{
		base.OnDisconnected(error, response);
		LoginListenerFusion.IsLoggedIn = false;
		this.SendLogoffEvent(error, response);
	}

	// Token: 0x06003209 RID: 12809 RVA: 0x0011CD48 File Offset: 0x0011AF48
	public void OnNewVersionRequired(string storeUrl)
	{
	}

	// Token: 0x0600320A RID: 12810 RVA: 0x0011CD4C File Offset: 0x0011AF4C
	public override void OnEnumerate(Account[] accounts)
	{
		this.SendEnumerateEvent(accounts);
		if (accounts.Length <= 1)
		{
			base.OnEnumerate(accounts);
		}
		else
		{
			this.SendResolveMultipleAccountsEvent(accounts);
		}
	}

	// Token: 0x0600320B RID: 12811 RVA: 0x0011CD74 File Offset: 0x0011AF74
	public override void OnLinkFailed(string authenticatorName, string error)
	{
		DebugSystem.LogError("Link Failed: " + authenticatorName);
		Debug.LogError("Link Failed {0}", new object[]
		{
			error
		});
		if (this.OnLinkEvent != null)
		{
			this.OnLinkEvent(authenticatorName);
		}
		base.OnLinkFailed(authenticatorName, error);
	}

	// Token: 0x0600320C RID: 12812 RVA: 0x0011CDC4 File Offset: 0x0011AFC4
	public override void OnLinkSuccess(string authenticatorName)
	{
		Debug.LogError("OnLinkSuccess {0}", new object[]
		{
			authenticatorName
		});
		if (this.OnLinkEvent != null)
		{
			this.OnLinkEvent(authenticatorName);
		}
		base.OnLinkSuccess(authenticatorName);
	}

	// Token: 0x0600320D RID: 12813 RVA: 0x0011CE04 File Offset: 0x0011B004
	public override void OnLinkAlreadyLinked(string authenticatorName)
	{
		DebugSystem.LogWarning("Link Already Linked: " + authenticatorName);
		CharacterManager.Instance.LatestCharacterId = -1;
		GameEngine.Instance.StartReturnToLoginCoroutine(authenticatorName);
		if (this.OnLinkEvent != null)
		{
			this.OnLinkEvent(authenticatorName);
		}
		base.OnLinkAlreadyLinked(authenticatorName);
	}

	// Token: 0x0600320E RID: 12814 RVA: 0x0011CE58 File Offset: 0x0011B058
	public override void OnTermsOfService(object data)
	{
		GameUtils.ShowNewTOS(data);
	}

	// Token: 0x0600320F RID: 12815 RVA: 0x0011CE60 File Offset: 0x0011B060
	public override void OnAuthenticatorAttempt(string authenticatorName)
	{
		base.OnAuthenticatorAttempt(authenticatorName);
		if (authenticatorName == GoogleAuthenticator.AuthName || authenticatorName == GameCenterAuthenticator.AuthName || authenticatorName == KabamAuthenticator.AuthName)
		{
			string connectingText = "ID_UI_LOGGING_IN";
			switch (authenticatorName)
			{
			case "gamecenter":
				connectingText = "ID_UI_CONNECTING_GAME_CENTER";
				break;
			case "wske":
				connectingText = "ID_UI_CONNECTING_KABAM_ID";
				break;
			case "google":
				connectingText = "ID_UI_CONNECTING_GOOGLE_PLAY";
				break;
			}
			Initializer.SetConnectingText(connectingText);
			Initializer.ShowConnectingText();
		}
	}

	// Token: 0x06003210 RID: 12816 RVA: 0x0011CF44 File Offset: 0x0011B144
	private void SendLoginEvent()
	{
		if (this.LoginEvent != null)
		{
			this.LoginEvent();
		}
	}

	// Token: 0x06003211 RID: 12817 RVA: 0x0011CF5C File Offset: 0x0011B15C
	private void SendLoginFailedEvent(string error, Response response)
	{
		if (this.LoginFailedEvent != null)
		{
			this.LoginFailedEvent(error, response);
		}
	}

	// Token: 0x06003212 RID: 12818 RVA: 0x0011CF78 File Offset: 0x0011B178
	private void SendLogoffEvent(string error, Response response)
	{
		if (this.LogoffEvent != null)
		{
			this.LogoffEvent(error, response);
		}
	}

	// Token: 0x06003213 RID: 12819 RVA: 0x0011CF94 File Offset: 0x0011B194
	private void SendResolveMultipleAccountsEvent(Account[] accounts)
	{
		if (this.ResolveMultipleAccountsEvent != null)
		{
			this.ResolveMultipleAccountsEvent(accounts);
		}
	}

	// Token: 0x06003214 RID: 12820 RVA: 0x0011CFB0 File Offset: 0x0011B1B0
	private void SendEnumerateEvent(Account[] accounts)
	{
		if (this.EnumerateEvent != null)
		{
			this.EnumerateEvent(accounts);
		}
	}

	// Token: 0x040039C5 RID: 14789
	public const string strVersion = "fusion_game";

	// Token: 0x02000B95 RID: 2965
	// (Invoke) Token: 0x06005990 RID: 22928
	public delegate void LoginHandler();

	// Token: 0x02000B96 RID: 2966
	// (Invoke) Token: 0x06005994 RID: 22932
	public delegate void LogoffHandler(string error, Response response);
}
