using System;

// Token: 0x0200078C RID: 1932
public class BattlePlansConvertedModalWindow : UIModalWindow
{
	// Token: 0x06003883 RID: 14467 RVA: 0x0013F85C File Offset: 0x0013DA5C
	public override void SetModel(UIModalModel model)
	{
		base.SetModel(model);
		BattlePlansConvertedModalModel battlePlansConvertedModalModel = model as BattlePlansConvertedModalModel;
		this.battlePlansLabel.LiteralText = battlePlansConvertedModalModel.battlePlans.ToString();
		this.battleReadinessLabel.LiteralText = battlePlansConvertedModalModel.battleReadiness.ToString();
	}

	// Token: 0x04004186 RID: 16774
	public UILabel battlePlansLabel;

	// Token: 0x04004187 RID: 16775
	public UILabel battleReadinessLabel;
}
