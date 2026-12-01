using System;

// Token: 0x02000761 RID: 1889
public static class InventorySellSalvage
{
	// Token: 0x0600373F RID: 14143 RVA: 0x00137594 File Offset: 0x00135794
	public static UIModalWindow CreateConfirmationModel(InventorySellSalvage.eInventoryManagement type, Action onAccept, Action onDeclineOrCancel)
	{
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
		uimodalModel.textTitle = "ID_UI_WARNING";
		switch (type)
		{
		case InventorySellSalvage.eInventoryManagement.SellItem:
			uimodalModel.textBody = "ID_UI_CONFIRM_RARE_ITEM_SELL";
			uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_SELL";
			break;
		case InventorySellSalvage.eInventoryManagement.SalvageItem:
			uimodalModel.textBody = "ID_UI_CONFIRM_RARE_ITEM_SALVAGE";
			uimodalModel.buttons[eModalButtons.Accept].text = "ID_UIPREFAB_Salvage";
			break;
		case InventorySellSalvage.eInventoryManagement.RetireCrew:
			uimodalModel.textBody = "ID_UI_CONFIRM_RARE_SPIRITS_SELL";
			uimodalModel.buttons[eModalButtons.Accept].text = "ID_UIPREFAB_Retire";
			break;
		}
		InventorySellSalvage._confirmationWindow = uimodalModel.CreateAndShow();
		InventorySellSalvage._confirmationWindow.DestroyOnClose = true;
		uimodalModel.action = delegate(eModalButtons button)
		{
			if (button == eModalButtons.Accept)
			{
				if (InventorySellSalvage._confirmationWindow != null)
				{
					InventorySellSalvage._confirmationWindow.SetButtonsEnabled(eModalButtons.Accept | eModalButtons.Decline | eModalButtons.Cancel, false);
				}
				if (onAccept != null)
				{
					onAccept();
				}
			}
			else
			{
				if (onDeclineOrCancel != null)
				{
					onDeclineOrCancel();
				}
				if (InventorySellSalvage._confirmationWindow != null)
				{
					InventorySellSalvage._confirmationWindow.Close();
					InventorySellSalvage._confirmationWindow = null;
				}
			}
		};
		return InventorySellSalvage._confirmationWindow;
	}

	// Token: 0x04004010 RID: 16400
	private static UIModalWindow _confirmationWindow;

	// Token: 0x02000762 RID: 1890
	public enum eInventoryManagement
	{
		// Token: 0x04004012 RID: 16402
		SellItem,
		// Token: 0x04004013 RID: 16403
		SalvageItem,
		// Token: 0x04004014 RID: 16404
		RetireCrew
	}
}
