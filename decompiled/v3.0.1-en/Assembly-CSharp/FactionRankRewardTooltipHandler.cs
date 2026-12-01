using System;
using EB.Sparx;

// Token: 0x02000980 RID: 2432
public class FactionRankRewardTooltipHandler : TooltipHandler, ITooltippable<FusionFactionRankReward>, ITooltippable
{
	// Token: 0x17000C15 RID: 3093
	// (get) Token: 0x0600497D RID: 18813 RVA: 0x0017C120 File Offset: 0x0017A320
	public FusionFactionRankReward TooltipData
	{
		get
		{
			return this._reward;
		}
	}

	// Token: 0x0600497E RID: 18814 RVA: 0x0017C128 File Offset: 0x0017A328
	public void Awake()
	{
		this._tooltipType = TooltipHandler.eTooltipType.FactionRankReward;
	}

	// Token: 0x0600497F RID: 18815 RVA: 0x0017C134 File Offset: 0x0017A334
	public void SetRank(eFaction faction, FusionGlobalSettingsFactionReputationData.eRankType rank, bool isLocalPlayer, bool hasAlreadyRedeemed)
	{
		if (rank > FusionGlobalSettingsFactionReputationData.eRankType.Undiscovered && rank <= FusionGlobalSettingsFactionReputationData.eRankType.Trusted)
		{
			this.rankLabel.text = "ID_FACTION_RANK_UNRANKED";
			this.rankIcon.gameObject.SetActive(false);
		}
		else
		{
			this.rankLabel.LiteralText = faction.GetLocalizedRankName(rank);
			this.rankIcon.gameObject.SetActive(true);
			this.rankIcon.LoadMainTexture(rank.GetIcon());
			FusionFactionRankRewardCatalog catalog = Hub.Instance.GetManager<FusionFactionRankRewardsManager>().Catalog;
			this._reward = catalog.GetRankRewards(faction, rank);
		}
		this._isLocalPlayer = isLocalPlayer;
		this._hasAlreadyRedeemed = hasAlreadyRedeemed;
	}

	// Token: 0x06004980 RID: 18816 RVA: 0x0017C1D8 File Offset: 0x0017A3D8
	public void OnTooltipped(ITooltipController tooltip)
	{
		FactionRankRewardTooltipController factionRankRewardTooltipController = (FactionRankRewardTooltipController)tooltip;
		if (factionRankRewardTooltipController != null)
		{
			factionRankRewardTooltipController.SetRewardStatus(this._isLocalPlayer, this._hasAlreadyRedeemed);
		}
	}

	// Token: 0x04004EC7 RID: 20167
	public UILabel rankLabel;

	// Token: 0x04004EC8 RID: 20168
	public UITextureAsync rankIcon;

	// Token: 0x04004EC9 RID: 20169
	private FusionFactionRankReward _reward;

	// Token: 0x04004ECA RID: 20170
	private bool _isLocalPlayer;

	// Token: 0x04004ECB RID: 20171
	private bool _hasAlreadyRedeemed;
}
