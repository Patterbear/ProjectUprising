using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000986 RID: 2438
public class ListedShortRankInfoUI : MonoBehaviour
{
	// Token: 0x0600499F RID: 18847 RVA: 0x0017D184 File Offset: 0x0017B384
	private void Awake()
	{
		if (this.icon != null)
		{
			this.icon.SetTexture(this.faction.GetTexturePath(), this.faction.GetSprite());
			this.icon.SetTint(this.faction.GetColor());
		}
		int leaderboardRank = this.faction.GetLeaderboardRank(eFactionDataTime.LastMonth);
		this.rankOrder.LiteralText = ((leaderboardRank < 0) ? "-" : leaderboardRank.ToString());
		FusionGlobalSettingsFactionReputationData.eRankType rank = this.faction.GetRank(eFactionDataTime.LastMonth);
		if (rank > FusionGlobalSettingsFactionReputationData.eRankType.Undiscovered && rank <= FusionGlobalSettingsFactionReputationData.eRankType.Trusted)
		{
			this.rankName.text = "ID_FACTION_RANK_UNRANKED";
		}
		else
		{
			this.rankName.LiteralText = this.faction.GetLocalizedRankName(rank);
		}
		FusionGlobalSettingsFactionReputationData.eRankType rank2 = this.faction.GetRank(eFactionDataTime.Current);
		if (this.discoveredIcon != null)
		{
			this.discoveredIcon.SetActive(rank2 > FusionGlobalSettingsFactionReputationData.eRankType.Undiscovered);
		}
		if (this.undiscoveredIcon != null)
		{
			this.undiscoveredIcon.SetActive(rank2 <= FusionGlobalSettingsFactionReputationData.eRankType.Undiscovered);
		}
	}

	// Token: 0x04004EFD RID: 20221
	public eFaction faction;

	// Token: 0x04004EFE RID: 20222
	public FusionIcon icon;

	// Token: 0x04004EFF RID: 20223
	public UILabel rankOrder;

	// Token: 0x04004F00 RID: 20224
	public UILabel rankName;

	// Token: 0x04004F01 RID: 20225
	public GameObject undiscoveredIcon;

	// Token: 0x04004F02 RID: 20226
	public GameObject discoveredIcon;
}
