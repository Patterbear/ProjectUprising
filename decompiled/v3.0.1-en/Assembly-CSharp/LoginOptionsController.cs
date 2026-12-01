using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000933 RID: 2355
public abstract class LoginOptionsController : MonoBehaviour
{
	// Token: 0x140000BD RID: 189
	// (add) Token: 0x060046F2 RID: 18162 RVA: 0x0016E464 File Offset: 0x0016C664
	// (remove) Token: 0x060046F3 RID: 18163 RVA: 0x0016E480 File Offset: 0x0016C680
	public event Action OnLinkedAccount;

	// Token: 0x17000BD2 RID: 3026
	// (get) Token: 0x060046F4 RID: 18164 RVA: 0x0016E49C File Offset: 0x0016C69C
	public bool IsLoggedIn
	{
		get
		{
			Authenticator authenticator = Hub.Instance.LoginManager.GetAuthenticator(this.AuthenticatorName);
			return authenticator != null && this._authData != null && authenticator.IsLoggedIn;
		}
	}

	// Token: 0x17000BD3 RID: 3027
	// (get) Token: 0x060046F5 RID: 18165
	protected abstract string LogoutString { get; }

	// Token: 0x17000BD4 RID: 3028
	// (get) Token: 0x060046F6 RID: 18166
	protected abstract string LoginString { get; }

	// Token: 0x17000BD5 RID: 3029
	// (get) Token: 0x060046F7 RID: 18167
	public abstract string AuthenticatorName { get; }

	// Token: 0x060046F8 RID: 18168 RVA: 0x0016E4DC File Offset: 0x0016C6DC
	public void LoginButtonPressed()
	{
		if (this._waitingForLink)
		{
			return;
		}
		DebugSystem.Log("Logging into platform service...", "Accounts", LogType.Log);
		SparxAPI.ShowLoadingSpinner();
		this._waitingForLink = true;
		GameEngine.Instance.LoginListener.OnLinkEvent += this.OnLinkEvent;
		Hub.Instance.LoginManager.Link(this.AuthenticatorName);
		UserData.PreferredAuthenticator = this.AuthenticatorName;
		UserData.SerializePrefs();
	}

	// Token: 0x060046F9 RID: 18169 RVA: 0x0016E554 File Offset: 0x0016C754
	public void LogoutButtonPressed()
	{
		if (GameStateManager.Instance.State == eGameState.Dungeon)
		{
			SettingsUIController.ShowLeaveDungeonWarning(delegate
			{
				this.DoLogout();
			});
		}
		else
		{
			this.DoLogout();
		}
	}

	// Token: 0x060046FA RID: 18170 RVA: 0x0016E590 File Offset: 0x0016C790
	public void ToggleLogin()
	{
		if (this.IsLoggedIn)
		{
			this.LogoutButtonPressed();
		}
		else
		{
			this.LoginButtonPressed();
		}
	}

	// Token: 0x060046FB RID: 18171 RVA: 0x0016E5B0 File Offset: 0x0016C7B0
	private void DoLogout()
	{
		DebugSystem.Log("Logging out of platform service...", "Accounts", LogType.Log);
		CharacterManager.Instance.LatestCharacterId = -1;
		if (this._authenticator != null)
		{
			this._authenticator.Logout();
		}
		Hub.Instance.Logout();
		UserData.IsLoggedOut = true;
		UserData.PreferredAuthenticator = null;
		UserData.SerializePrefs();
	}

	// Token: 0x060046FC RID: 18172 RVA: 0x0016E60C File Offset: 0x0016C80C
	public void SetAuthData(AuthData authData)
	{
		this._authData = authData;
		this.UpdateState();
	}

	// Token: 0x060046FD RID: 18173 RVA: 0x0016E61C File Offset: 0x0016C81C
	protected virtual void Start()
	{
		this._authenticator = Hub.Instance.LoginManager.GetAuthenticator(this.AuthenticatorName);
		if (this._authenticator == null)
		{
			DebugSystem.LogWarning("Could not get authenticator: " + this.AuthenticatorName);
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		this.UpdateState();
	}

	// Token: 0x060046FE RID: 18174 RVA: 0x0016E678 File Offset: 0x0016C878
	private void UpdateState()
	{
		if (this.shouldButtonToggle)
		{
			if (null != this.buttonText)
			{
				if (this.IsLoggedIn)
				{
					this.buttonText.text = this.LogoutString;
				}
				else
				{
					this.buttonText.text = this.LoginString;
				}
			}
		}
		else
		{
			if (null != this.buttonContainer)
			{
				this.buttonContainer.SetActive(!this.IsLoggedIn);
			}
			if (null != this.loggedInContainer)
			{
				this.loggedInContainer.SetActive(this.IsLoggedIn);
			}
			if (this.IsLoggedIn)
			{
				if (this.loggedInText != null)
				{
					this.loggedInText.LiteralText = this._authData.Email;
				}
			}
			else if (this.buttonText != null)
			{
				this.buttonText.text = this.LoginString;
			}
		}
	}

	// Token: 0x060046FF RID: 18175 RVA: 0x0016E778 File Offset: 0x0016C978
	private void OnLinkEvent(string authenticatorName)
	{
		GameEngine.Instance.LoginListener.OnLinkEvent -= this.OnLinkEvent;
		Hub.Instance.LoginManager.GetLinkedAccounts(delegate(string serverError, AuthData[] authData)
		{
			if (authData != null)
			{
				foreach (AuthData authData2 in authData)
				{
					if (authData2.Authenticator.Name == this.AuthenticatorName)
					{
						this.SetAuthData(authData2);
						if (this.OnLinkedAccount != null)
						{
							this.OnLinkedAccount();
						}
					}
				}
			}
			SparxAPI.HideLoadingSpinner();
			this._waitingForLink = false;
		});
	}

	// Token: 0x04004C7C RID: 19580
	public UILabel buttonText;

	// Token: 0x04004C7D RID: 19581
	public GameObject loggedInContainer;

	// Token: 0x04004C7E RID: 19582
	public GameObject buttonContainer;

	// Token: 0x04004C7F RID: 19583
	public UILabel loggedInText;

	// Token: 0x04004C80 RID: 19584
	public bool shouldButtonToggle;

	// Token: 0x04004C81 RID: 19585
	private Authenticator _authenticator;

	// Token: 0x04004C82 RID: 19586
	protected AuthData _authData;

	// Token: 0x04004C83 RID: 19587
	private bool _waitingForLink;
}
