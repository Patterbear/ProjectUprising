using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000921 RID: 2337
public class AccountNameChangeUIController : FusionScreenUI
{
	// Token: 0x17000BC3 RID: 3011
	// (get) Token: 0x0600467A RID: 18042 RVA: 0x0016B0E4 File Offset: 0x001692E4
	public override bool HasUIBlocker
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000BC4 RID: 3012
	// (get) Token: 0x0600467B RID: 18043 RVA: 0x0016B0E8 File Offset: 0x001692E8
	public override bool IsFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600467C RID: 18044 RVA: 0x0016B0EC File Offset: 0x001692EC
	public void Awake()
	{
		UIInput uiinput = this.nameInput;
		string name = Hub.Instance.LoginManager.LocalUser.Name;
		this.nameInput.value = name;
		uiinput.defaultText = name;
		this.currencyLabel.LiteralText = ProfileManager.Instance.HardCurrency.ToString();
		ProfileManager.Instance.onCurrencyChange += this.OnCurrencyChange;
		EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton), true);
		EventDelegate.Add(this.nameInput.onChange, new EventDelegate.Callback(this.OnInputChanged));
		this.confirmButton.isEnabled = false;
		this._cost = 0;
		this.costLabel.LiteralText = string.Empty;
		SparxAPI.ShowLoadingSpinner();
		Hub.Instance.LoginManager.GetNameChangeCost(delegate(string error, int numberOfChanges, int cost, object result)
		{
			SparxAPI.HideLoadingSpinner();
			if (this == null)
			{
				return;
			}
			if (error == null)
			{
				this._cost = cost;
				this.costLabel.LiteralText = this._cost.ToString();
			}
		});
	}

	// Token: 0x0600467D RID: 18045 RVA: 0x0016B1D0 File Offset: 0x001693D0
	protected override void OnDestroy()
	{
		EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton));
		ProfileManager.Instance.onCurrencyChange -= this.OnCurrencyChange;
		EventDelegate.Remove(this.nameInput.onChange, new EventDelegate.Callback(this.OnInputChanged));
		base.OnDestroy();
	}

	// Token: 0x0600467E RID: 18046 RVA: 0x0016B22C File Offset: 0x0016942C
	private void OnInputChanged()
	{
		this.confirmButton.isEnabled = (this.nameInput.value != Hub.Instance.LoginManager.LocalUser.Name);
	}

	// Token: 0x0600467F RID: 18047 RVA: 0x0016B268 File Offset: 0x00169468
	public void OnBackButton(UnhandledBackButtonEvent evt)
	{
		evt.Use();
		base.Close();
	}

	// Token: 0x06004680 RID: 18048 RVA: 0x0016B278 File Offset: 0x00169478
	public void OnCancelButton()
	{
		base.Close();
	}

	// Token: 0x06004681 RID: 18049 RVA: 0x0016B280 File Offset: 0x00169480
	public void OnConfirmButton()
	{
		if (this.nameInput.value == Hub.Instance.LoginManager.LocalUser.Name)
		{
			return;
		}
		if (ProfileManager.Instance.HardCurrency < this._cost)
		{
			StoreUIController.ShowGoToStoreConfirmation(this._cost, "ID_UI_NeedMoreCurrency_AccountName", null);
			return;
		}
		if (this._cost == 0)
		{
			this.SendRequest();
		}
		else
		{
			UIModalModel uimodalModel = new UIModalModel();
			uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
			uimodalModel.textTitle = "ID_UI_BUYNAMECHANGE";
			uimodalModel.PreLocalizedTextBody = Localizer.Format("ID_UI_BUYNAMECHANGE_BODY", new object[]
			{
				this._cost,
				ProfileManager.Instance.HardCurrency
			});
			uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_YES";
			uimodalModel.action = delegate(eModalButtons button)
			{
				if (button == eModalButtons.Accept)
				{
					this.SendRequest();
				}
			};
			uimodalModel.CreateAndShow();
		}
	}

	// Token: 0x06004682 RID: 18050 RVA: 0x0016B374 File Offset: 0x00169574
	private void SendRequest()
	{
		SparxAPI.ShowLoadingSpinner();
		Hub.Instance.LoginManager.ChangeName(this.nameInput.value, true, delegate(string localizedError, string error, object result)
		{
			SparxAPI.HideLoadingSpinner();
			if (this == null)
			{
				return;
			}
			if (error == null)
			{
				UserData.PlayerName = Hub.Instance.LoginManager.LocalUser.Name;
				UserData.SerializePrefs();
				base.Close();
				int num = Dot.Integer("hc.balance", result, -1);
				if (num != -1)
				{
					ProfileManager.Instance.HardCurrency = num;
				}
				else
				{
					ProfileManager.Instance.HardCurrency = Dot.Integer("hc.0.balance", result, ProfileManager.Instance.HardCurrency);
				}
				return;
			}
			if (error == "ID_SPARX_ERROR_NAME_TAKEN")
			{
				string text = this.nameInput.value;
				string text2 = UnityEngine.Random.Range(10, 1000).ToString();
				localizedError = string.Format(GlobalStringData.GetLocalizedString(error, true), text);
				text = text.Substring(0, Mathf.Min(20 - text2.Length, text.Length));
				this.nameInput.value = text + text2;
			}
			if (this.errorLabel != null)
			{
				this.errorLabel.gameObject.SetActive(true);
				this.errorLabel.LiteralText = localizedError;
			}
		});
	}

	// Token: 0x06004683 RID: 18051 RVA: 0x0016B3B0 File Offset: 0x001695B0
	private void OnCurrencyChange(ProfileManager.eCurrencyType type, int newValue)
	{
		if (type == ProfileManager.eCurrencyType.Hard && this.currencyLabel != null)
		{
			this.currencyLabel.LiteralText = ProfileManager.Instance.HardCurrency.ToString();
		}
	}

	// Token: 0x04004BF1 RID: 19441
	public UIInput nameInput;

	// Token: 0x04004BF2 RID: 19442
	public UILabel errorLabel;

	// Token: 0x04004BF3 RID: 19443
	public UILabel costLabel;

	// Token: 0x04004BF4 RID: 19444
	public UILabel currencyLabel;

	// Token: 0x04004BF5 RID: 19445
	public UIButton confirmButton;

	// Token: 0x04004BF6 RID: 19446
	private int _cost;
}
