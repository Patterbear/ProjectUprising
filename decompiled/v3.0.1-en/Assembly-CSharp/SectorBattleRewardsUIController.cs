using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x020007A8 RID: 1960
public class SectorBattleRewardsUIController : FusionScreenUI
{
	// Token: 0x060038F0 RID: 14576 RVA: 0x0014119C File Offset: 0x0013F39C
	public void OpenLeaderboard()
	{
		SectorMapBaseUIController<FusionSector>.ShowBattleLeaderboard(SectorMapHelper.GetSectorRoot().StarSystemsById[this._battle.StarSystemId], eBattleLeaderboardTime.Current, true);
	}

	// Token: 0x060038F1 RID: 14577 RVA: 0x001411CC File Offset: 0x0013F3CC
	public void OpenPrizes()
	{
		SectorBattleRewardDetailsUIController component = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/SectorMap/UI_BattleRankedPrizes_Container", UIHierarchyHelper.eUIType.None, null, false).GetComponent<SectorBattleRewardDetailsUIController>();
		component.Initialize(this._battle, this._battle.GetRankBracket(this._participant.CurrentRank));
	}

	// Token: 0x060038F2 RID: 14578 RVA: 0x0014121C File Offset: 0x0013F41C
	public void GoToSystem()
	{
		SectorMapBaseUIController<FusionSector>.ShowSystemMap(Hub.Instance.GetManager<FusionSectorBattleManager>().SectorRoot.StarSystemsById[this._battle.StarSystemId], false);
		base.Close();
	}

	// Token: 0x060038F3 RID: 14579 RVA: 0x0014125C File Offset: 0x0013F45C
	private void Awake()
	{
		this._manager = Hub.Instance.GetManager<FusionSectorBattleManager>();
		this._battle = SectorMapHelper.GetOngoingBattle();
		this.battleNameLabel.LiteralText = this._battle.Displayname;
		this.descriptionLabel.LiteralText = this._battle.Description;
		this.battleTypeLabel.text = ((this._battle.Type != eFusionSectorBattleInstanceType.Empire) ? "ID_UI_RESISTANCEBATTLE" : "ID_UI_IMPERIALBATTLE");
		this.battleTypeIcon.spriteName = ((this._battle.Type != eFusionSectorBattleInstanceType.Empire) ? "SWK_Icon_Resistance" : eFaction.GalacticEmpire.GetRawSprite());
		if (this._battle.Type == eFusionSectorBattleInstanceType.Resistance)
		{
			this.battleTypeLabel.color = GlobalUIData.Instance.resistanceColor;
			this.battleTypeIcon.color = GlobalUIData.Instance.resistanceColor;
		}
		else
		{
			this.battleTypeLabel.color = GlobalUIData.Instance.imperialColor;
			this.battleTypeIcon.color = GlobalUIData.Instance.imperialColor;
		}
		this.progress.Initialize(this._battle);
		this._participant = this._manager.Participant;
		this._guild = this._manager.Guild;
		this._system = this._manager.SectorRoot.StarSystemsById[this._battle.StarSystemId];
		GameObject gameObject = GameUtils.LoadChild(this.currentRewardsGrid.gameObject, "UIPrefabs/SectorMap/UI_ListedBattleReward_Container");
		this._currentTieredRewards = gameObject.GetComponent<TieredBattleRewardsUIController>();
		this.UpdateSelfBattleRank();
		this._manager.RefreshCurrentParticipantLeaderboardRank(this._system, delegate(eResponseCode response)
		{
			if (response == eResponseCode.Success && this != null)
			{
				this.UpdateSelfBattleRank();
			}
		});
		this.UpdateGuildBattleRank();
		this._manager.RefreshCurrentGuildLeaderboardRank(this._system, delegate(eResponseCode response)
		{
			if (response == eResponseCode.Success && this != null)
			{
				this.UpdateGuildBattleRank();
			}
		});
		int num = 0;
		int nextMilestonePoints = this._battle.GetNextMilestonePoints(this._participant, out num);
		if (num < this._battle.MileStoneRewardRedemptions.Count)
		{
			this.milestoneReward.SetRedeemerPackage(this._battle.MileStoneRewardRedemptions[num].RedeemerPackage);
		}
		this.milestonePointsLabel.LiteralText = string.Format(GlobalStringData.GetLocalizedString("ID_UI_AMT_OF_AMT", true), Mathf.Min(this._participant.VictoryPoints, nextMilestonePoints), nextMilestonePoints);
		if (nextMilestonePoints > this._participant.VictoryPoints)
		{
			this.milestonePointsLabel.gameObject.SetActive(true);
			this.milestoneReward.gameObject.SetActive(true);
			this.noMilestonesLabel.gameObject.SetActive(false);
		}
		else
		{
			this.milestonePointsLabel.gameObject.SetActive(false);
			this.milestoneReward.gameObject.SetActive(false);
			this.noMilestonesLabel.gameObject.SetActive(true);
		}
		int currentFreedomRatingChange = this._battle.GetCurrentFreedomRatingChange();
		if (currentFreedomRatingChange > 0)
		{
			this.freedomRatingChangePositive.SetActive(true);
			this.freedomRatingChangeNegative.SetActive(false);
			this.freedomRatingChangeLabelPositive.LiteralText = string.Format("+{0}", currentFreedomRatingChange.ToString());
		}
		else
		{
			this.freedomRatingChangePositive.SetActive(false);
			this.freedomRatingChangeNegative.SetActive(true);
			this.freedomRatingChangeLabelNegative.LiteralText = string.Format("{0}", currentFreedomRatingChange.ToString());
		}
		FusionSectorBattleCartelRankReward influenceRewards = this._battle.GetInfluenceRewards(this._guild.CurrentRank);
		if (influenceRewards.InfluenceLevel != eFusionSectorBattleCartelInfluenceLevel.NoInfluence)
		{
			this.influenceTooltip.SetBuffs(influenceRewards);
			this.influenceContainer.SetActive(true);
		}
		else
		{
			this.influenceContainer.SetActive(false);
		}
		this.currentRewardsGrid.Reposition();
	}

	// Token: 0x060038F4 RID: 14580 RVA: 0x0014160C File Offset: 0x0013F80C
	private void UpdateSelfBattleRank()
	{
		this._currentTieredRewards.Initialize(this._battle, new EB.Sparx.eFusionSectorBattleInstanceResult?(this._battle.GetBattleResult(false)), new eFusionSectorBattleRank?(this._battle.GetRankBracket(this._participant.CurrentRank)));
		this._currentTieredRewards.transform.SetAsFirstSibling();
		this.selfBattleVictoryPoints.LiteralText = this._participant.VictoryPoints.ToString();
		this.selfBattleRank.LiteralText = this._battle.GetRankBracket(this._participant.CurrentRank).GetLocalizedName();
	}

	// Token: 0x060038F5 RID: 14581 RVA: 0x001416AC File Offset: 0x0013F8AC
	private void UpdateGuildBattleRank()
	{
		this.cartelBattleVictoryPoints.LiteralText = this._guild.VictoryPoints.ToString();
		this.cartelBattleRank.LiteralText = this._battle.GetRankBracket(this._guild.CurrentRank).GetLocalizedName();
	}

	// Token: 0x04004209 RID: 16905
	public UILabel battleNameLabel;

	// Token: 0x0400420A RID: 16906
	public UILabel battleTypeLabel;

	// Token: 0x0400420B RID: 16907
	public UISprite battleTypeIcon;

	// Token: 0x0400420C RID: 16908
	public SectorBattleProgressUIComponent progress;

	// Token: 0x0400420D RID: 16909
	public UILabel selfBattleVictoryPoints;

	// Token: 0x0400420E RID: 16910
	public UILabel selfBattleRank;

	// Token: 0x0400420F RID: 16911
	public UILabel cartelBattleVictoryPoints;

	// Token: 0x04004210 RID: 16912
	public UILabel cartelBattleRank;

	// Token: 0x04004211 RID: 16913
	public UILabel descriptionLabel;

	// Token: 0x04004212 RID: 16914
	public UIGrid currentRewardsGrid;

	// Token: 0x04004213 RID: 16915
	public RedeemerPackageUIController milestoneReward;

	// Token: 0x04004214 RID: 16916
	public UILabel milestonePointsLabel;

	// Token: 0x04004215 RID: 16917
	public UILabel noMilestonesLabel;

	// Token: 0x04004216 RID: 16918
	public UILabel freedomRatingChangeLabelPositive;

	// Token: 0x04004217 RID: 16919
	public UILabel freedomRatingChangeLabelNegative;

	// Token: 0x04004218 RID: 16920
	public GameObject freedomRatingChangePositive;

	// Token: 0x04004219 RID: 16921
	public GameObject freedomRatingChangeNegative;

	// Token: 0x0400421A RID: 16922
	public CartelInfluenceTooltipHandler influenceTooltip;

	// Token: 0x0400421B RID: 16923
	public GameObject influenceContainer;

	// Token: 0x0400421C RID: 16924
	private FusionSectorBattleManager _manager;

	// Token: 0x0400421D RID: 16925
	private FusionSectorBattleParticipant _participant;

	// Token: 0x0400421E RID: 16926
	private FusionSectorBattleGuild _guild;

	// Token: 0x0400421F RID: 16927
	private FusionSectorBattleInstance _battle;

	// Token: 0x04004220 RID: 16928
	private FusionStarSystem _system;

	// Token: 0x04004221 RID: 16929
	private TieredBattleRewardsUIController _currentTieredRewards;
}
