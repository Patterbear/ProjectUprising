using System;
using EB;
using HutongGames.PlayMaker;

// Token: 0x020006A8 RID: 1704
[ActionCategory("Fusion UI")]
public class FUSION_ShowDialog : FsmStateAction
{
	// Token: 0x06003425 RID: 13349 RVA: 0x00127510 File Offset: 0x00125710
	public override void OnEnter()
	{
		base.OnEnter();
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.visualStyle = this.visualStyle;
		if ((this.buttons & eModalButtons.Accept) != (eModalButtons)0)
		{
			uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_OK";
		}
		if ((this.buttons & eModalButtons.Decline) != (eModalButtons)0)
		{
			uimodalModel.buttons[eModalButtons.Decline].text = "ID_UI_DECLINE";
		}
		uimodalModel.textTitle = this.title;
		if (!Localizer.IsID(this.title))
		{
			DebugSystem.LogWarning("FUSION_ShowDialog.OnEnter() : title is not localizable ID");
		}
		uimodalModel.textBody = this.textToDisplay;
		if (!Localizer.IsID(this.textToDisplay))
		{
			DebugSystem.LogWarning("FUSION_ShowDialog.OnEnter() : textToDisplay is not localizable ID");
		}
		uimodalModel.action = delegate(eModalButtons resultType)
		{
			switch (resultType)
			{
			case eModalButtons.Accept:
				base.Fsm.Event(this.onConfirm);
				break;
			case eModalButtons.Decline:
				base.Fsm.Event(this.onDecline);
				break;
			case eModalButtons.Cancel:
				base.Fsm.Event(this.onCancel);
				break;
			}
			base.Finish();
		};
		uimodalModel.CreateAndShow();
	}

	// Token: 0x04003C3F RID: 15423
	public eModalVisualStyle visualStyle;

	// Token: 0x04003C40 RID: 15424
	public eModalButtons buttons = eModalButtons.Accept;

	// Token: 0x04003C41 RID: 15425
	public string title = string.Empty;

	// Token: 0x04003C42 RID: 15426
	[UIHint(UIHint.TextArea)]
	public string textToDisplay = string.Empty;

	// Token: 0x04003C43 RID: 15427
	public FsmEvent onConfirm;

	// Token: 0x04003C44 RID: 15428
	public FsmEvent onDecline;

	// Token: 0x04003C45 RID: 15429
	public FsmEvent onCancel;
}
