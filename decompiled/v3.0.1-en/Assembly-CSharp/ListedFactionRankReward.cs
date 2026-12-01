using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000985 RID: 2437
public class ListedFactionRankReward : MonoBehaviour
{
	// Token: 0x17000C16 RID: 3094
	// (get) Token: 0x0600499B RID: 18843 RVA: 0x0017CFC0 File Offset: 0x0017B1C0
	// (set) Token: 0x0600499C RID: 18844 RVA: 0x0017CFC8 File Offset: 0x0017B1C8
	public FusionGlobalSettingsFactionReputationData.eRankType Rank { get; set; }

	// Token: 0x0600499D RID: 18845 RVA: 0x0017CFD4 File Offset: 0x0017B1D4
	public void SetReward(FusionFactionRankReward reward)
	{
		this.Rank = reward.Rank;
		if (this.rankNameLabel != null)
		{
			this.rankNameLabel.LiteralText = reward.Faction.GetLocalizedRankName(this.Rank);
		}
		if (this.ranksSpanLabel != null)
		{
			this.ranksSpanLabel.LiteralText = string.Format(GlobalStringData.GetLocalizedString("ID_UI_RANKS_X_TO_Y", true), UIUtils.FormatNumberString(reward.RangeMin), UIUtils.FormatNumberString(reward.RangeMax));
		}
		if (this.frameSprite != null)
		{
			this.frameSprite.color = this.Rank.GetColor();
		}
		List<RedeemerItem> redeemers = reward.GetRedeemers();
		if (redeemers != null)
		{
			for (int i = 0; i < redeemers.Count; i++)
			{
				RedeemerItem redeemer = redeemers[i];
				if (i >= this.rewardIcons.Count)
				{
					this.rewardIcons.Add(RewardIcon.Create(this.rewardGrid.gameObject, redeemer, true, false));
				}
				else
				{
					this.rewardIcons[i].gameObject.SetActive(true);
					this.rewardIcons[i].SetRedeemer(redeemer, false);
				}
			}
			for (int j = redeemers.Count; j < this.rewardIcons.Count; j++)
			{
				this.rewardIcons[j].gameObject.SetActive(false);
			}
			this.rewardGrid.Reposition();
		}
		if (this.tier5VFX != null && this.Rank == FusionGlobalSettingsFactionReputationData.eRankType.Tier5)
		{
			this.tier5VFX.SetActive(true);
		}
	}

	// Token: 0x04004EF6 RID: 20214
	public UIGrid rewardGrid;

	// Token: 0x04004EF7 RID: 20215
	public UILabel rankNameLabel;

	// Token: 0x04004EF8 RID: 20216
	public UILabel ranksSpanLabel;

	// Token: 0x04004EF9 RID: 20217
	public GameObject tier5VFX;

	// Token: 0x04004EFA RID: 20218
	public UISprite frameSprite;

	// Token: 0x04004EFB RID: 20219
	private List<RewardIcon> rewardIcons = new List<RewardIcon>();
}
