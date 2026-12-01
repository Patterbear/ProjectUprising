using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000932 RID: 2354
public class LoginOptionsContainer : MonoBehaviour
{
	// Token: 0x060046EF RID: 18159 RVA: 0x0016E2FC File Offset: 0x0016C4FC
	public void Start()
	{
		UIWidget w = base.GetComponent<UIWidget>();
		if (w == null)
		{
			w = base.gameObject.AddComponent<UIWidget>();
			w.alpha = 0f;
			if (this.connectingLabel != null)
			{
				this.connectingLabel.SetActive(true);
			}
		}
		foreach (LoginOptionsController loginOptionsController in base.GetComponentsInChildren<LoginOptionsController>())
		{
			this._loginOptions[loginOptionsController.AuthenticatorName] = loginOptionsController;
			loginOptionsController.OnLinkedAccount += this.OnLinkedAccount;
		}
		if (Hub.Instance != null && Hub.Instance.LoginManager != null && Hub.Instance.LoginManager.State == SubSystemState.Connected)
		{
			Hub.Instance.LoginManager.GetLinkedAccounts(delegate(string serverError, AuthData[] authData)
			{
				w.alpha = 1f;
				if (this.connectingLabel != null)
				{
					this.connectingLabel.SetActive(false);
				}
				if (authData != null)
				{
					bool active = false;
					foreach (AuthData authData2 in authData)
					{
						LoginOptionsController loginOptionsController2 = null;
						this._loginOptions.TryGetValue(authData2.Authenticator.Name, out loginOptionsController2);
						if (loginOptionsController2 != null)
						{
							loginOptionsController2.SetAuthData(authData2);
							if (loginOptionsController2.IsLoggedIn)
							{
								active = true;
							}
						}
					}
					if (this.logoutButton != null)
					{
						this.logoutButton.SetActive(active);
					}
				}
			});
		}
		if (this.grid != null)
		{
			this.grid.Reposition();
		}
	}

	// Token: 0x060046F0 RID: 18160 RVA: 0x0016E420 File Offset: 0x0016C620
	private void OnLinkedAccount()
	{
		if (this.logoutButton != null)
		{
			this.logoutButton.SetActive(true);
		}
		if (this.grid != null)
		{
			this.grid.Reposition();
		}
	}

	// Token: 0x04004C78 RID: 19576
	public GameObject logoutButton;

	// Token: 0x04004C79 RID: 19577
	public UIGrid grid;

	// Token: 0x04004C7A RID: 19578
	public GameObject connectingLabel;

	// Token: 0x04004C7B RID: 19579
	private Dictionary<string, LoginOptionsController> _loginOptions = new Dictionary<string, LoginOptionsController>();
}
