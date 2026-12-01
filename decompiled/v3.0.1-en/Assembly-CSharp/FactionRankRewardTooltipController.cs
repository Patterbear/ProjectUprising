using System;
using EB.Sparx;

// Token: 0x0200097F RID: 2431
public class FactionRankRewardTooltipController : TooltipController, ITooltipController<FusionFactionRankReward>, ITooltipController
{
	// Token: 0x0600497A RID: 18810 RVA: 0x0017C058 File Offset: 0x0017A258
	public void SetTooltipData(FusionFactionRankReward reward)
	{
		this.titleLabel.text = reward.Faction.GetLocalizedRankName(reward.Rank);
		this.rankReward.SetReward(reward);
		this.rankNameLabel.SetFormattedText("ID_UI_FACTION_REWARDS", new object[]
		{
			reward.Faction.GetLocalizedRankName(reward.Rank)
		});
	}

	// Token: 0x0600497B RID: 18811 RVA: 0x0017C0B8 File Offset: 0x0017A2B8
	public void SetRewardStatus(bool isLocalPlayer, bool hasAlreadyRedeemed)
	{
		if (!hasAlreadyRedeemed)
		{
			this.awardTimeLabel.text = "ID_UI_REWARDS_WILL_BE_AWARDED";
		}
		else if (isLocalPlayer)
		{
			this.awardTimeLabel.text = "ID_UI_REWARDS_ALREADY_AWARDED";
		}
		else
		{
			this.awardTimeLabel.bottomAnchor.target = null;
			this.awardTimeLabel.height = 0;
		}
	}

	// Token: 0x04004EC3 RID: 20163
	public UILabel titleLabel;

	// Token: 0x04004EC4 RID: 20164
	public UILabel awardTimeLabel;

	// Token: 0x04004EC5 RID: 20165
	public UILabel rankNameLabel;

	// Token: 0x04004EC6 RID: 20166
	public ListedFactionRankReward rankReward;
}
