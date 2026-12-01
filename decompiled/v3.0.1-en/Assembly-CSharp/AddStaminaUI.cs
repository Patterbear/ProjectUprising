using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000924 RID: 2340
public class AddStaminaUI : MonoBehaviour
{
	// Token: 0x06004692 RID: 18066 RVA: 0x0016B720 File Offset: 0x00169920
	private void Start()
	{
		this._characterRecord = CharacterManager.Instance.CurrentCharacter;
		this._btn = base.GetComponent<UIButton>();
		this._btn.isEnabled = false;
		this._btnIsEnabled = false;
	}

	// Token: 0x06004693 RID: 18067 RVA: 0x0016B75C File Offset: 0x0016995C
	private void Update()
	{
		if (this._characterRecord != null && this._characterRecord.SparxCharacterData != null)
		{
			bool flag = this._characterRecord.SparxCharacterData.MaxStamina - this._characterRecord.SparxCharacterData.Stamina >= 1;
			if (flag != this._btnIsEnabled)
			{
				this._btn.isEnabled = flag;
				this._btnIsEnabled = flag;
			}
		}
	}

	// Token: 0x06004694 RID: 18068 RVA: 0x0016B7CC File Offset: 0x001699CC
	public void OnButtonClick()
	{
		this._btn.isEnabled = false;
		AddStaminaUI.ShowModal();
		this._btn.isEnabled = true;
	}

	// Token: 0x06004695 RID: 18069 RVA: 0x0016B7EC File Offset: 0x001699EC
	public static void ShowModal()
	{
		UIModalModel model = new UIModalModel();
		model.visualStyle = eModalVisualStyle.GeneralConfirmation;
		model.PreLocalizedTextBody = Localizer.Format("ID_UI_MOONSTONE_PURCHASE_CONFIRM", new object[]
		{
			GlobalBalanceData.Instance.staminaRefillCost
		});
		model.textTitle = "ID_UI_RECHARGE_STAMINA";
		model.buttons[eModalButtons.Accept].text = "ID_UI_OK";
		model.closeWindowOnAnswer = false;
		UIModalWindow window = model.CreateAndShow();
		model.action = delegate(eModalButtons button)
		{
			if (button == eModalButtons.Accept && CharacterManager.Instance.CurrentCharacter.SparxCharacterData.Stamina < CharacterManager.Instance.CurrentCharacter.SparxCharacterData.MaxStamina)
			{
				if (ProfileManager.Instance.HardCurrency < GlobalBalanceData.Instance.staminaRefillCost)
				{
					eResponseCode.InsufficientHardCurrency.ShowErrorModal(null, null);
					window.Reset();
				}
				else
				{
					CharacterManager.Instance.RefillStamina(new System.Action<eResponseCode>(AddStaminaUI.OnStaminaRefilled));
					window.SetButtonsEnabled(eModalButtons.Accept | eModalButtons.Decline | eModalButtons.Cancel, false);
				}
			}
			else
			{
				model.CloseModalWindow();
			}
		};
		AddStaminaUI._confirmPurchaseWindow = window.Window;
	}

	// Token: 0x06004696 RID: 18070 RVA: 0x0016B8B4 File Offset: 0x00169AB4
	public static void OnStaminaRefilled(eResponseCode response)
	{
		if (AddStaminaUI._confirmPurchaseWindow != null)
		{
			AddStaminaUI._confirmPurchaseWindow.Close();
			AddStaminaUI._confirmPurchaseWindow = null;
		}
		if (response.CheckAndShowModal(null))
		{
			UIModalModel uimodalModel = new UIModalModel();
			uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
			CharacterManager.Instance.CurrentCharacter.ProgressFlagsRecord.hardCurrencySpent += GlobalBalanceData.Instance.staminaRefillCost;
			CharacterManager.Instance.UpdateCharacter(CharacterManager.Instance.CurrentCharacter, false, null, true, false);
			uimodalModel.textBody = "ID_UI_STAMINA_REFILLED";
			uimodalModel.CreateAndShow();
		}
	}

	// Token: 0x04004BFE RID: 19454
	private CharacterRecord _characterRecord;

	// Token: 0x04004BFF RID: 19455
	private UIButton _btn;

	// Token: 0x04004C00 RID: 19456
	private bool _btnIsEnabled;

	// Token: 0x04004C01 RID: 19457
	private static Window _confirmPurchaseWindow;
}
