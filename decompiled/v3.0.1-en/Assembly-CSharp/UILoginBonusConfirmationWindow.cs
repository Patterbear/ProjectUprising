using System;
using EB.Sparx;

// Token: 0x02000A06 RID: 2566
public class UILoginBonusConfirmationWindow : UIModalWindow
{
	// Token: 0x06004E50 RID: 20048 RVA: 0x0019274C File Offset: 0x0019094C
	public override void SetModel(UIModalModel model)
	{
		base.SetModel(model);
		UILoginBonusConfirmationModel uiloginBonusConfirmationModel = model as UILoginBonusConfirmationModel;
		if (uiloginBonusConfirmationModel.redeemers != null && uiloginBonusConfirmationModel.redeemers.Count > 0)
		{
			for (int i = 0; i < uiloginBonusConfirmationModel.redeemers.Count; i++)
			{
				if (uiloginBonusConfirmationModel.redeemers[i].GetPrizeType() != PrizeData.PrizeType.Unknown)
				{
					FusionIcon fusionIcon = FusionIcon.Create(this.iconGrid.gameObject);
					PrizeData.PrizeType prizeType = uiloginBonusConfirmationModel.redeemers[i].GetPrizeType();
					GearModel prizeGear = uiloginBonusConfirmationModel.redeemers[i].GetPrizeGear();
					if (prizeGear != null)
					{
						fusionIcon.SetModel(prizeGear, 1);
					}
					else if (prizeType == PrizeData.PrizeType.GrubbinsFamily)
					{
						fusionIcon.SetTexture(PrizeData.PrizeType.GrubbinsFamily.GetPrizeIcon(), string.Empty);
					}
					else
					{
						fusionIcon.SetSprite(prizeType.GetPrizeIcon(), null);
					}
				}
			}
			if (uiloginBonusConfirmationModel.redeemers.Count == 1)
			{
				this.prizeDescription.LiteralText = uiloginBonusConfirmationModel.redeemers[0].GetLocalizedPrizeName();
			}
			else
			{
				this.prizeDescription.text = "ID_UI_Various_Rewards";
			}
		}
		else
		{
			NGUITools.SetActive(this.nextLogInLabel.gameObject, false);
		}
		this.iconGrid.Reposition();
	}

	// Token: 0x04005291 RID: 21137
	public UIGrid iconGrid;

	// Token: 0x04005292 RID: 21138
	public UILabel prizeDescription;

	// Token: 0x04005293 RID: 21139
	public UILabel nextLogInLabel;
}
