using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000982 RID: 2434
public class FactionReputationPanelUI : MonoBehaviour
{
	// Token: 0x140000C1 RID: 193
	// (add) Token: 0x06004988 RID: 18824 RVA: 0x0017C488 File Offset: 0x0017A688
	// (remove) Token: 0x06004989 RID: 18825 RVA: 0x0017C4A4 File Offset: 0x0017A6A4
	public event Action<eFaction> OnPrimaryFactionSet;

	// Token: 0x0600498A RID: 18826 RVA: 0x0017C4C0 File Offset: 0x0017A6C0
	public void SetFaction(eFaction faction)
	{
		this._faction = faction;
		FusionGlobalSettingsFactionReputationData.eRankType rank = faction.GetRank(eFactionDataTime.Current);
		int reputation = faction.GetReputation(eFactionDataTime.Current);
		if (this.factionName != null)
		{
			this.factionName.LiteralText = this._faction.GetLocalizedName();
			NGUITools.SetActive(this.factionName.gameObject, rank != FusionGlobalSettingsFactionReputationData.eRankType.Undiscovered);
		}
		if (this.factionIcon != null)
		{
			this.factionIcon.SetTexture(this._faction.GetTexturePath(), this._faction.GetSprite());
		}
		if (this.thisMonthRankLabel != null)
		{
			if (rank == FusionGlobalSettingsFactionReputationData.eRankType.Trusted)
			{
				this.thisMonthRankLabel.text = "ID_FACTION_RANK_UNRANKED";
			}
			else
			{
				this.thisMonthRankLabel.LiteralText = faction.GetLocalizedRankName(rank);
			}
		}
		if (this.primaryFactionLabel != null)
		{
			this.primaryFactionLabel.gameObject.SetActive(faction.IsPrimaryFaction());
		}
		if (rank < FusionGlobalSettingsFactionReputationData.eRankType.Trusted && rank >= FusionGlobalSettingsFactionReputationData.eRankType.Joined)
		{
			FusionGlobalSettingsFactionReputationData.eRankType eRankType = (FusionGlobalSettingsFactionReputationData.eRankType)Mathf.Min((int)rank, 3);
			for (int i = 0; i < this.rankPoints.Length; i++)
			{
				this.rankPoints[i].gameObject.SetActive(i <= (int)eRankType);
			}
			if (this.nextRankLabel != null)
			{
				this.nextRankLabel.LiteralText = faction.GetLocalizedRankName(faction.GetRank(eFactionDataTime.Current) + 1);
			}
			int nextRankThreshold = rank.GetNextRankThreshold();
			this.thisMonthPointsLabel.LiteralText = string.Format(GlobalStringData.GetLocalizedString("ID_UI_AMT_OF_AMT", true), reputation, nextRankThreshold);
			this.progressBar.value = (float)reputation / (float)nextRankThreshold;
		}
		else if (rank != FusionGlobalSettingsFactionReputationData.eRankType.Undiscovered)
		{
			this.thisMonthPointsLabel.LiteralText = reputation.ToString();
		}
		this.SetPrimaryFactionSelectionVisible(false);
	}

	// Token: 0x0600498B RID: 18827 RVA: 0x0017C694 File Offset: 0x0017A894
	public void DisplayFactionInfo()
	{
		this._faction.ShowFactionDetails();
	}

	// Token: 0x0600498C RID: 18828 RVA: 0x0017C6A4 File Offset: 0x0017A8A4
	public void GoToLeaderboards()
	{
		if (this._faction.GetRank(eFactionDataTime.Current) > FusionGlobalSettingsFactionReputationData.eRankType.Undiscovered)
		{
			GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/Factions/UI_FactionStandings_Container", UIHierarchyHelper.eUIType.None, null, false);
			FactionLeaderboardUI component = gameObject.GetComponent<FactionLeaderboardUI>();
			component.SetCurrentFaction(this._faction);
		}
	}

	// Token: 0x0600498D RID: 18829 RVA: 0x0017C6F4 File Offset: 0x0017A8F4
	public void SetPrimaryFactionSelectionVisible(bool isVisible)
	{
		if (this.showDuringPrimaryFactionSelection != null)
		{
			this.showDuringPrimaryFactionSelection.SetActive(isVisible);
		}
		if (this.hideDuringPrimaryFactionSelection != null)
		{
			this.hideDuringPrimaryFactionSelection.SetActive(!isVisible);
		}
		if (isVisible && this.primaryFactionButton != null && this.primaryFactionQuestNotCompleted != null)
		{
			if (this._faction.CanSetAsPrimaryFaction())
			{
				this.primaryFactionButton.gameObject.SetActive(true);
				this.primaryFactionQuestNotCompleted.gameObject.SetActive(false);
				UILabel componentInChildren = this.primaryFactionButton.GetComponentInChildren<UILabel>();
				if (componentInChildren != null)
				{
					componentInChildren.text = ((!this._faction.IsPrimaryFaction()) ? "ID_UI_SET_AS_PRIMARYFACTION" : "ID_UI_REMOVE_AS_PRIMARYFACTION");
				}
			}
			else
			{
				this.primaryFactionButton.gameObject.SetActive(false);
				this.primaryFactionQuestNotCompleted.gameObject.SetActive(true);
			}
		}
		if (this.primaryFactionLabel != null)
		{
			this.primaryFactionLabel.gameObject.SetActive(this._faction.IsPrimaryFaction());
		}
	}

	// Token: 0x0600498E RID: 18830 RVA: 0x0017C828 File Offset: 0x0017AA28
	public void SetPrimaryFaction()
	{
		if (this.OnPrimaryFactionSet != null)
		{
			if (this._faction.IsPrimaryFaction())
			{
				this.OnPrimaryFactionSet(eFaction.Neutral);
			}
			else
			{
				this.OnPrimaryFactionSet(this._faction);
			}
		}
	}

	// Token: 0x04004ED5 RID: 20181
	public UILabel factionName;

	// Token: 0x04004ED6 RID: 20182
	public FusionIcon factionIcon;

	// Token: 0x04004ED7 RID: 20183
	public UISprite[] rankPoints = new UISprite[4];

	// Token: 0x04004ED8 RID: 20184
	public UILabel thisMonthRankLabel;

	// Token: 0x04004ED9 RID: 20185
	public UILabel nextRankLabel;

	// Token: 0x04004EDA RID: 20186
	public UILabel thisMonthPointsLabel;

	// Token: 0x04004EDB RID: 20187
	public UISlider progressBar;

	// Token: 0x04004EDC RID: 20188
	public GameObject showDuringPrimaryFactionSelection;

	// Token: 0x04004EDD RID: 20189
	public GameObject hideDuringPrimaryFactionSelection;

	// Token: 0x04004EDE RID: 20190
	public UILabel primaryFactionLabel;

	// Token: 0x04004EDF RID: 20191
	public UILabel primaryFactionQuestNotCompleted;

	// Token: 0x04004EE0 RID: 20192
	public UIButton primaryFactionButton;

	// Token: 0x04004EE1 RID: 20193
	private eFaction _faction;
}
