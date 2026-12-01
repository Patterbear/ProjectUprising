using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x020007AA RID: 1962
public class TieredBattleRewardsUIController : MonoBehaviour
{
	// Token: 0x06003906 RID: 14598 RVA: 0x00141CB8 File Offset: 0x0013FEB8
	public void Initialize(FusionSectorBattleInstance battle, EB.Sparx.eFusionSectorBattleInstanceResult? result = null, eFusionSectorBattleRank? rank = null)
	{
		EB.Sparx.eFusionSectorBattleInstanceResult result2 = (result == null) ? battle.GetBattleResult(false) : result.Value;
		eFusionSectorBattleRank eFusionSectorBattleRank = (rank == null) ? eFusionSectorBattleRank.Unranked : rank.Value;
		FusionSectorBattleRankReward rewardsForResultAndTier = battle.GetRewardsForResultAndTier(result2, eFusionSectorBattleRank);
		if (rewardsForResultAndTier == null)
		{
			if (rank != eFusionSectorBattleRank.Unranked)
			{
				DebugSystem.LogError(string.Concat(new object[]
				{
					"No rewards for result: ",
					result,
					" and rank: ",
					rank
				}));
			}
			this.rankedContainer.SetActive(false);
			this.unrankedContainer.SetActive(true);
			this.unrankedTitleLabel.LiteralText = eFusionSectorBattleRank.GetLocalizedName();
			return;
		}
		this.rankedContainer.SetActive(true);
		this.unrankedContainer.SetActive(false);
		this.vfx.SetActive(eFusionSectorBattleRank == eFusionSectorBattleRank.General);
		this.tierTitleLabel.LiteralText = eFusionSectorBattleRank.GetLocalizedName();
		this.rankMinAndMaxLabel.LiteralText = string.Format(GlobalStringData.GetLocalizedString("ID_UI_RANKS_X_TO_Y", true), UIUtils.FormatNumberString((int)rewardsForResultAndTier.RankMin), UIUtils.FormatNumberString((int)rewardsForResultAndTier.RankMax));
		this.frameSprite.color = eFusionSectorBattleRank.GetColor();
		this.rankDecorationSprite.color = eFusionSectorBattleRank.GetColor() + new Color(0.2f, 0.2f, 0.2f);
		RedeemerPackageUIController[] componentsInChildren = base.GetComponentsInChildren<RedeemerPackageUIController>(true);
		int num = 0;
		for (int i = 0; i < rewardsForResultAndTier.RedeemerPackages.Count; i++)
		{
			if (num >= componentsInChildren.Length)
			{
				break;
			}
			bool flag = rewardsForResultAndTier.RedeemerPackages[i] != null && (!string.IsNullOrEmpty(rewardsForResultAndTier.RedeemerPackages[i].PackageIcon) || !string.IsNullOrEmpty(rewardsForResultAndTier.RedeemerPackages[i].PackageName) || !string.IsNullOrEmpty(rewardsForResultAndTier.RedeemerPackages[i].PackageDesc));
			if (flag)
			{
				componentsInChildren[num].SetRedeemerPackage(rewardsForResultAndTier.RedeemerPackages[i]);
				NGUITools.SetActive(componentsInChildren[num].gameObject, true);
				num++;
			}
		}
		for (int j = num; j < componentsInChildren.Length; j++)
		{
			NGUITools.SetActive(componentsInChildren[j].gameObject, false);
		}
	}

	// Token: 0x04004222 RID: 16930
	public UILabel tierTitleLabel;

	// Token: 0x04004223 RID: 16931
	public UILabel unrankedTitleLabel;

	// Token: 0x04004224 RID: 16932
	public UILabel rankMinAndMaxLabel;

	// Token: 0x04004225 RID: 16933
	public UISprite frameSprite;

	// Token: 0x04004226 RID: 16934
	public UISprite rankDecorationSprite;

	// Token: 0x04004227 RID: 16935
	public GameObject rankedContainer;

	// Token: 0x04004228 RID: 16936
	public GameObject unrankedContainer;

	// Token: 0x04004229 RID: 16937
	public GameObject vfx;
}
