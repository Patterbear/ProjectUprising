using System;
using UnityEngine;

// Token: 0x020007C3 RID: 1987
public class UIDescriptionModalWindow : UIModalWindow
{
	// Token: 0x060039A4 RID: 14756 RVA: 0x00145104 File Offset: 0x00143304
	public override void SetModel(UIModalModel model)
	{
		base.SetModel(model);
		UIDescriptionModalModel uidescriptionModalModel = model as UIDescriptionModalModel;
		this.description.LiteralText = uidescriptionModalModel.description;
		this.description.ResizeCollider();
		if (uidescriptionModalModel.isLocked && uidescriptionModalModel.isSectorBattle)
		{
			this.lockedContainer.gameObject.SetActive(true);
			this.lockedLabel.SetFormattedText("ID_UI_Guild_TooLowLevel", new object[]
			{
				Mathf.RoundToInt(GlobalUIData.Instance.sectorBattlesAvailable.comparison.value)
			});
			this.lockedContainer.Center();
		}
		else
		{
			this.lockedContainer.gameObject.SetActive(false);
		}
	}

	// Token: 0x040042CC RID: 17100
	public UILabel description;

	// Token: 0x040042CD RID: 17101
	public UILabel lockedLabel;

	// Token: 0x040042CE RID: 17102
	public UIFusionWidgetContainer lockedContainer;
}
