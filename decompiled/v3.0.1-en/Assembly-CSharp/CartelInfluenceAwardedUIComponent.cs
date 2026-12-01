using System;

// Token: 0x02000795 RID: 1941
public class CartelInfluenceAwardedUIComponent : UIModalWindow
{
	// Token: 0x060038AE RID: 14510 RVA: 0x0014016C File Offset: 0x0013E36C
	public override void SetModel(UIModalModel model)
	{
		base.SetModel(model);
		CartelInfluenceAwardedModalModel cartelInfluenceAwardedModalModel = (CartelInfluenceAwardedModalModel)model;
		this.buffsUI.SetBuffs(cartelInfluenceAwardedModalModel.buffs);
		this.descriptionLabel.SetFormattedText("ID_UI_CARTELBUFFS_AWARDED", new object[]
		{
			cartelInfluenceAwardedModalModel.starSystem.DisplayName
		});
	}

	// Token: 0x040041B8 RID: 16824
	public CartelInfluenceBuffsUIComponent buffsUI;

	// Token: 0x040041B9 RID: 16825
	public UILabel descriptionLabel;
}
