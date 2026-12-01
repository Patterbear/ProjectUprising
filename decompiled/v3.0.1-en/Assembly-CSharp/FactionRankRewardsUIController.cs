using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000981 RID: 2433
public class FactionRankRewardsUIController : FusionScreenUI
{
	// Token: 0x06004982 RID: 18818 RVA: 0x0017C214 File Offset: 0x0017A414
	public void SetCurrentFaction(eFaction faction)
	{
		this._currentFaction = faction;
		this.factionName.LiteralText = this._currentFaction.GetLocalizedName();
		this.factionIcon.SetTexture(this._currentFaction.GetTexturePath(), this._currentFaction.GetSprite());
		FusionGlobalSettingsFactionReputationData.eRankType rank = this._currentFaction.GetRank(eFactionDataTime.Current);
		if (rank <= FusionGlobalSettingsFactionReputationData.eRankType.Trusted)
		{
			this.rankLabel.text = "ID_FACTION_RANK_UNRANKED";
		}
		else
		{
			this.rankLabel.LiteralText = this._currentFaction.GetLocalizedRankName(rank);
		}
		FusionFactionRankRewardCatalog catalog = Hub.Instance.GetManager<FusionFactionRankRewardsManager>().Catalog;
		if (this.rewardUIs == null)
		{
			this.rewardUIs = new List<ListedFactionRankReward>();
			for (int i = 4; i <= 8; i++)
			{
				GameObject gameObject = this.rewardsPrefab.LoadAsChild(this.rewardsGrid.gameObject);
				ListedFactionRankReward component = gameObject.GetComponent<ListedFactionRankReward>();
				component.Rank = (FusionGlobalSettingsFactionReputationData.eRankType)i;
				this.rewardUIs.Add(component);
			}
			this.rewardsGrid.Reposition();
		}
		foreach (ListedFactionRankReward listedFactionRankReward in this.rewardUIs)
		{
			listedFactionRankReward.SetReward(catalog.GetRankRewards(this._currentFaction, listedFactionRankReward.Rank));
		}
		eFaction[] kPlayerFacingFactions = SWATSpecificFactionExtensions.kPlayerFacingFactions;
		int num = 0;
		for (int j = 0; j < kPlayerFacingFactions.Length; j++)
		{
			if (this.IsFactionDiscovered((int)kPlayerFacingFactions[j]))
			{
				num++;
			}
		}
		if (num <= 1)
		{
			this.leftArrow.isEnabled = false;
			this.rightArrow.isEnabled = false;
		}
	}

	// Token: 0x06004983 RID: 18819 RVA: 0x0017C3E0 File Offset: 0x0017A5E0
	public void ClickLeftArrow()
	{
		this.IncrementFaction(-1);
	}

	// Token: 0x06004984 RID: 18820 RVA: 0x0017C3EC File Offset: 0x0017A5EC
	public void ClickRightArrow()
	{
		this.IncrementFaction(1);
	}

	// Token: 0x06004985 RID: 18821 RVA: 0x0017C3F8 File Offset: 0x0017A5F8
	private void IncrementFaction(int amount)
	{
		int num = (int)this._currentFaction;
		eFaction[] kPlayerFacingFactions = SWATSpecificFactionExtensions.kPlayerFacingFactions;
		do
		{
			num += amount;
			if (num < 0)
			{
				num += kPlayerFacingFactions.Length;
			}
			else if (num >= kPlayerFacingFactions.Length)
			{
				num -= kPlayerFacingFactions.Length;
			}
		}
		while (!this.IsFactionDiscovered(num) && num != (int)this._currentFaction);
		if (this.IsFactionDiscovered(num))
		{
			this.SetCurrentFaction((eFaction)num);
		}
	}

	// Token: 0x06004986 RID: 18822 RVA: 0x0017C464 File Offset: 0x0017A664
	private bool IsFactionDiscovered(int factionIndex)
	{
		return ((eFaction)factionIndex).GetRank(eFactionDataTime.Current) != FusionGlobalSettingsFactionReputationData.eRankType.Undiscovered;
	}

	// Token: 0x04004ECC RID: 20172
	public UIGrid rewardsGrid;

	// Token: 0x04004ECD RID: 20173
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference rewardsPrefab;

	// Token: 0x04004ECE RID: 20174
	public UILabel factionName;

	// Token: 0x04004ECF RID: 20175
	public FusionIcon factionIcon;

	// Token: 0x04004ED0 RID: 20176
	public UILabel rankLabel;

	// Token: 0x04004ED1 RID: 20177
	public UIButton leftArrow;

	// Token: 0x04004ED2 RID: 20178
	public UIButton rightArrow;

	// Token: 0x04004ED3 RID: 20179
	private eFaction _currentFaction;

	// Token: 0x04004ED4 RID: 20180
	private List<ListedFactionRankReward> rewardUIs;
}
