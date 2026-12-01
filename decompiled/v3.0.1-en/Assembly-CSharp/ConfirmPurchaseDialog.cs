using System;
using EB;

// Token: 0x0200094B RID: 2379
public class ConfirmPurchaseDialog
{
	// Token: 0x060047D2 RID: 18386 RVA: 0x001723EC File Offset: 0x001705EC
	public ConfirmPurchaseDialog(string objectName, float price, System.Action onConfirm, System.Action onCancel)
	{
		this._objectName = objectName;
		this._price = price;
		this._onConfirm = onConfirm;
		this._onCancel = onCancel;
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.PreLocalizedTextBody = Localizer.Format("ID_UI_CONFIRM_ITEM_TO_PURCHASE", new object[]
		{
			this._objectName
		});
		uimodalModel.textTitle = "ID_UI_CONFIRM_PURCHASE";
		uimodalModel.visualStyle = eModalVisualStyle.ConfirmPurchase;
		uimodalModel.buttons[eModalButtons.Accept].PreLocalizedText = Localizer.Format("ID_UI_PRICE", new object[]
		{
			this._price.ToString()
		});
		uimodalModel.buttons[eModalButtons.Cancel].text = null;
		uimodalModel.action = new UIModalModel.OnButtonClick(this.OnButton);
		uimodalModel.CreateAndShow();
	}

	// Token: 0x060047D3 RID: 18387 RVA: 0x001724B8 File Offset: 0x001706B8
	private void OnButton(eModalButtons button)
	{
		if (button == eModalButtons.Accept && this._onConfirm != null)
		{
			this._onConfirm();
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_Purchase, true);
		}
		else if (button == eModalButtons.Cancel && this._onCancel != null)
		{
			this._onCancel();
		}
	}

	// Token: 0x04004D19 RID: 19737
	private string _objectName = string.Empty;

	// Token: 0x04004D1A RID: 19738
	private float _price;

	// Token: 0x04004D1B RID: 19739
	private System.Action _onConfirm;

	// Token: 0x04004D1C RID: 19740
	private System.Action _onCancel;
}
