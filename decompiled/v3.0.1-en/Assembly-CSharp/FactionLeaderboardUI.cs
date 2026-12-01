using System;

// Token: 0x0200097E RID: 2430
public class FactionLeaderboardUI : TabbedFactionUIController
{
	// Token: 0x06004976 RID: 18806 RVA: 0x0017BF44 File Offset: 0x0017A144
	public void ShowRewards()
	{
		FactionRankRewardsUIController component = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/Factions/UI_FactionLeaderboard_Rewards_Container", UIHierarchyHelper.eUIType.None, new UIAnchor.Side?(UIAnchor.Side.Center), false).GetComponent<FactionRankRewardsUIController>();
		component.SetCurrentFaction(this.leaderboard.Faction);
	}

	// Token: 0x06004977 RID: 18807 RVA: 0x0017BF80 File Offset: 0x0017A180
	public void ToggleTime()
	{
		this.leaderboard.Time = ((this.leaderboard.Time != eFactionDataTime.Current) ? eFactionDataTime.Current : eFactionDataTime.LastMonth);
		this.lastMonthButtonLabel.text = ((this.leaderboard.Time != eFactionDataTime.Current) ? "ID_UIPREFAB_THISMONTH" : "ID_UIPREFAB_LASTMONTH");
		this.updateTimeLabel.text = ((this.leaderboard.Time != eFactionDataTime.Current) ? "ID_UIPREFAB_LASTMONTH" : "ID_UIPREFAB_LeaderboardUpdateInfo");
		base.SetTint(this.timeButton, (this.leaderboard.Time != eFactionDataTime.Current) ? this.factionSelectedTint : this.factionUnselectedTint);
	}

	// Token: 0x06004978 RID: 18808 RVA: 0x0017C030 File Offset: 0x0017A230
	public override bool SetCurrentFaction(eFaction faction)
	{
		if (base.SetCurrentFaction(faction))
		{
			this.leaderboard.Faction = faction;
			return true;
		}
		return false;
	}

	// Token: 0x04004EBF RID: 20159
	public FactionLeaderboard leaderboard;

	// Token: 0x04004EC0 RID: 20160
	public FusionIcon timeButton;

	// Token: 0x04004EC1 RID: 20161
	public UILabel lastMonthButtonLabel;

	// Token: 0x04004EC2 RID: 20162
	public UILabel updateTimeLabel;
}
