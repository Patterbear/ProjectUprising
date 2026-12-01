using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x020007A0 RID: 1952
public class BattleLeaderboardUIController : FusionScreenUI
{
	// Token: 0x060038D0 RID: 14544 RVA: 0x0014086C File Offset: 0x0013EA6C
	public void Start()
	{
		this.UpdateButtonLabel();
		this.UpdateType();
	}

	// Token: 0x060038D1 RID: 14545 RVA: 0x0014087C File Offset: 0x0013EA7C
	public void SetStarSystem(FusionStarSystem system, bool hasBackButton = false)
	{
		this.sectorNameLabel.LiteralText = system.DisplayName;
		this.headerWithBackButton.SetActive(hasBackButton);
		this.headerNoBackButton.SetActive(!hasBackButton);
	}

	// Token: 0x060038D2 RID: 14546 RVA: 0x001408B8 File Offset: 0x0013EAB8
	public void ActionButton()
	{
		if (this.leaderboard.Time == eBattleLeaderboardTime.Current)
		{
			FusionSectorBattleInstance ongoingBattle = SectorMapHelper.GetOngoingBattle();
			FusionSectorBattleParticipant participant = Hub.Instance.GetManager<FusionSectorBattleManager>().Participant;
			if (ongoingBattle != null && participant != null)
			{
				this.leaderboard.SetLoadingSpinner(false);
				SectorBattleRewardDetailsUIController component = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/SectorMap/UI_BattleRankedPrizes_Container", UIHierarchyHelper.eUIType.None, null, false).GetComponent<SectorBattleRewardDetailsUIController>();
				component.Initialize(ongoingBattle, ongoingBattle.GetRankBracket(participant.CurrentRank));
			}
		}
		else if (this.leaderboard.Time == eBattleLeaderboardTime.First)
		{
			this.leaderboard.Time = eBattleLeaderboardTime.Last;
			this.UpdateButtonLabel();
		}
		else if (this.leaderboard.Time == eBattleLeaderboardTime.Last)
		{
			this.leaderboard.Time = eBattleLeaderboardTime.First;
			this.UpdateButtonLabel();
		}
	}

	// Token: 0x060038D3 RID: 14547 RVA: 0x00140988 File Offset: 0x0013EB88
	public void ShowPlayerBoards()
	{
		this.leaderboard.Type = eBattleLeaderboardType.Player;
		this.UpdateType();
	}

	// Token: 0x060038D4 RID: 14548 RVA: 0x0014099C File Offset: 0x0013EB9C
	public void ShowGuildBoards()
	{
		this.leaderboard.Type = eBattleLeaderboardType.Guild;
		this.UpdateType();
	}

	// Token: 0x060038D5 RID: 14549 RVA: 0x001409B0 File Offset: 0x0013EBB0
	private void UpdateButtonLabel()
	{
		switch (this.leaderboard.Time)
		{
		case eBattleLeaderboardTime.First:
			this.toggleButtonLabel.text = "ID_UI_LASTBATTLE";
			break;
		case eBattleLeaderboardTime.Current:
			this.toggleButtonLabel.text = "ID_UI_PRIZES";
			break;
		case eBattleLeaderboardTime.Last:
			this.toggleButtonLabel.text = "ID_UI_FIRSTBATTLE";
			break;
		}
	}

	// Token: 0x060038D6 RID: 14550 RVA: 0x00140A20 File Offset: 0x0013EC20
	private void UpdateType()
	{
		eBattleLeaderboardType type = this.leaderboard.Type;
		if (type != eBattleLeaderboardType.Player)
		{
			if (type == eBattleLeaderboardType.Guild)
			{
				this.leaderboardTypeLabel.text = "ID_UI_TOPGUILDS";
				this.playersButton.isEnabled = true;
				this.guildsButton.isEnabled = false;
				this.guildHeader.SetActive(true);
				this.playerHeader.SetActive(false);
				this.guildIcon.color = this.selectedIconColor;
				this.playersIcon.color = this.deselectedIconColor;
			}
		}
		else
		{
			this.leaderboardTypeLabel.text = "ID_UI_TOPPLAYERS";
			this.playersButton.isEnabled = false;
			this.guildsButton.isEnabled = true;
			this.guildHeader.SetActive(false);
			this.playerHeader.SetActive(true);
			this.guildIcon.color = this.deselectedIconColor;
			this.playersIcon.color = this.selectedIconColor;
		}
		this.titleContainer.center = true;
	}

	// Token: 0x040041DD RID: 16861
	public UILabel sectorNameLabel;

	// Token: 0x040041DE RID: 16862
	public UILabel leaderboardTypeLabel;

	// Token: 0x040041DF RID: 16863
	public UILabel toggleButtonLabel;

	// Token: 0x040041E0 RID: 16864
	public UIFusionWidgetContainer titleContainer;

	// Token: 0x040041E1 RID: 16865
	public BattleLeaderboard leaderboard;

	// Token: 0x040041E2 RID: 16866
	public UIButton playersButton;

	// Token: 0x040041E3 RID: 16867
	public UIButton guildsButton;

	// Token: 0x040041E4 RID: 16868
	public GameObject playerHeader;

	// Token: 0x040041E5 RID: 16869
	public GameObject guildHeader;

	// Token: 0x040041E6 RID: 16870
	public GameObject headerWithBackButton;

	// Token: 0x040041E7 RID: 16871
	public GameObject headerNoBackButton;

	// Token: 0x040041E8 RID: 16872
	public UISprite guildIcon;

	// Token: 0x040041E9 RID: 16873
	public UISprite playersIcon;

	// Token: 0x040041EA RID: 16874
	public Color selectedIconColor;

	// Token: 0x040041EB RID: 16875
	public Color deselectedIconColor;
}
