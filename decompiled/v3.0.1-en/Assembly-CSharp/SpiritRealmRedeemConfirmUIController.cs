using System;
using System.Collections.Generic;

// Token: 0x02000A76 RID: 2678
public class SpiritRealmRedeemConfirmUIController : UIModalWindow
{
	// Token: 0x06005253 RID: 21075 RVA: 0x001A844C File Offset: 0x001A664C
	public override void SetModel(UIModalModel model)
	{
		base.SetModel(model);
		UIModalSpiritRealmRedeemConfirmModel uimodalSpiritRealmRedeemConfirmModel = (UIModalSpiritRealmRedeemConfirmModel)model;
		if (uimodalSpiritRealmRedeemConfirmModel.redeemers != null && uimodalSpiritRealmRedeemConfirmModel.redeemers.Count > 0)
		{
			this.gridLogic.SetUp(uimodalSpiritRealmRedeemConfirmModel.redeemers, new List<ItemModel>(), 5, true);
			if (uimodalSpiritRealmRedeemConfirmModel.redeemers.Count == 1)
			{
				this.prizeDescription.LiteralText = uimodalSpiritRealmRedeemConfirmModel.redeemers[0].GetLocalizedPrizeName();
			}
			else
			{
				this.prizeDescription.LiteralText = string.Empty;
			}
		}
	}

	// Token: 0x040056C9 RID: 22217
	public List<UISprite> bannerSprites;

	// Token: 0x040056CA RID: 22218
	public StoryTaskRewardsGridLogic gridLogic;

	// Token: 0x040056CB RID: 22219
	public UILabel prizeDescription;
}
