using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200078E RID: 1934
public class BattleLivePhaseStatusUIController : BattleStatusVariationUIController
{
	// Token: 0x1700078D RID: 1933
	// (get) Token: 0x06003889 RID: 14473 RVA: 0x0013F920 File Offset: 0x0013DB20
	public override eBattleStatusType Status
	{
		get
		{
			return eBattleStatusType.Live;
		}
	}

	// Token: 0x0600388A RID: 14474 RVA: 0x0013F924 File Offset: 0x0013DB24
	public void OnEnable()
	{
		FusionSectorBattleManager manager = Hub.Instance.GetManager<FusionSectorBattleManager>();
		if (manager != null)
		{
			FusionSectorBattleManager fusionSectorBattleManager = manager;
			fusionSectorBattleManager.OnBattlePlanChanged = (EB.Action<FusionBattlePlanChangedData>)Delegate.Combine(fusionSectorBattleManager.OnBattlePlanChanged, new EB.Action<FusionBattlePlanChangedData>(this.OnBattlePlanChanged));
		}
	}

	// Token: 0x0600388B RID: 14475 RVA: 0x0013F964 File Offset: 0x0013DB64
	public void OnDisable()
	{
		FusionSectorBattleManager manager = Hub.Instance.GetManager<FusionSectorBattleManager>();
		if (manager != null)
		{
			FusionSectorBattleManager fusionSectorBattleManager = manager;
			fusionSectorBattleManager.OnBattlePlanChanged = (EB.Action<FusionBattlePlanChangedData>)Delegate.Remove(fusionSectorBattleManager.OnBattlePlanChanged, new EB.Action<FusionBattlePlanChangedData>(this.OnBattlePlanChanged));
		}
	}

	// Token: 0x0600388C RID: 14476 RVA: 0x0013F9A4 File Offset: 0x0013DBA4
	public override void SetSystem(MapElementBase currentMapElement, FusionStarSystem system)
	{
		base.SetSystem(currentMapElement, system);
		FusionSectorBattleInstance ongoingBattle = SectorMapHelper.GetOngoingBattle();
		if (ongoingBattle != null)
		{
			this.progress.Initialize(ongoingBattle);
			this.systemNameLabel.SetFormattedText("ID_UI_BATTLENOW", new object[]
			{
				ongoingBattle.Displayname
			});
			if (currentMapElement is FusionStarSystem && currentMapElement.Id == system.Id)
			{
				this.infoButton.SetActive(true);
				this.goButton.SetActive(false);
			}
			else
			{
				this.infoButton.SetActive(false);
				this.goButton.SetActive(true);
			}
			this.statusController.HidePreBattleInfo();
			FusionSectorBattleParticipant participant = SectorMapHelper.GetParticipant();
			this.battlePlansLabel.LiteralText = participant.BattlePlans.ToString();
			this._currentMilestoneLevel = 0;
			this._currentMilestoneVictoryPointsGoal = ongoingBattle.GetNextMilestonePoints(participant, out this._currentMilestoneLevel);
			if (this._currentMilestoneLevel > 0 && this._currentMilestoneLevel <= ongoingBattle.MileStoneRewardRedemptions.Count)
			{
				this._previousMilestoneVictoryPointsGoal = ongoingBattle.MileStoneRewardRedemptions[this._currentMilestoneLevel - 1].milestone;
			}
			this.UpdateMilestoneLabel(participant.VictoryPoints, this._currentMilestoneVictoryPointsGoal, this._currentMilestoneLevel);
			if (participant.VictoryPoints < this._currentMilestoneVictoryPointsGoal)
			{
				this._previousMilestoneLevel = this._currentMilestoneLevel - 1;
			}
			if (ongoingBattle.Status == eFusionSectorBattleInstanceStatus.Resolution || ongoingBattle.Status == eFusionSectorBattleInstanceStatus.Ended)
			{
				this.resolvingButtons.SetActive(true);
				this.activeButtons.SetActive(false);
			}
			else
			{
				this.resolvingButtons.SetActive(false);
				this.activeButtons.SetActive(true);
			}
			if (this.victoryPointsFloater != null)
			{
				this.victoryPointsFloater.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x0600388D RID: 14477 RVA: 0x0013FB70 File Offset: 0x0013DD70
	public void OnCrewRunsButton()
	{
		SpiritMissionListUIController spiritMissionListUIController = SpiritMissionUIController.GoToMissions();
		if (spiritMissionListUIController != null)
		{
			spiritMissionListUIController.SetLaunchParameter(eMissionSet.Battle.ToString());
		}
	}

	// Token: 0x0600388E RID: 14478 RVA: 0x0013FBA0 File Offset: 0x0013DDA0
	public void OnLeaderboardsButton()
	{
		FusionSectorBattleInstance ongoingBattle = SectorMapHelper.GetOngoingBattle();
		if (ongoingBattle != null)
		{
			SectorMapBaseUIController<FusionSector>.ShowBattleLeaderboard(SectorMapHelper.GetSectorRoot().StarSystemsById[ongoingBattle.StarSystemId], eBattleLeaderboardTime.Current, false);
		}
	}

	// Token: 0x0600388F RID: 14479 RVA: 0x0013FBD8 File Offset: 0x0013DDD8
	public void OnPrizesButton()
	{
		UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/SectorMap/UI_BattleRewardDetail_Container", UIHierarchyHelper.eUIType.None, null, false);
	}

	// Token: 0x06003890 RID: 14480 RVA: 0x0013FC00 File Offset: 0x0013DE00
	public void GoToSystem()
	{
		SectorMapBaseUIController<FusionStarSystem>.ShowSystemMap(this._system, false);
	}

	// Token: 0x06003891 RID: 14481 RVA: 0x0013FC10 File Offset: 0x0013DE10
	public override void ClearBarsForAnimation()
	{
		this._passedMilestone = false;
		int earnedVictoryPoints = SectorMapHelper.GetEarnedVictoryPoints();
		if (earnedVictoryPoints > 0)
		{
			int num = SectorMapHelper.GetParticipant().VictoryPoints - earnedVictoryPoints;
			num = Mathf.Max(0, num);
			if (num < this._previousMilestoneVictoryPointsGoal)
			{
				this._passedMilestone = true;
				this.UpdateMilestoneLabel(num, this._previousMilestoneVictoryPointsGoal, this._previousMilestoneLevel);
			}
			else
			{
				this.UpdateMilestoneLabel(num, this._currentMilestoneVictoryPointsGoal, this._currentMilestoneLevel);
			}
			this.progress.ClearBarsForAnimation();
		}
	}

	// Token: 0x06003892 RID: 14482 RVA: 0x0013FC90 File Offset: 0x0013DE90
	public override IEnumerator AnimateBars()
	{
		int victoryPoints = SectorMapHelper.GetEarnedVictoryPoints();
		if (victoryPoints > 0)
		{
			SectorMapHelper.MarkVictoryPointsAnimPlayed();
			yield return base.StartCoroutine(this.progress.AnimateBars(victoryPoints));
			if (this.victoryPointsFloater != null)
			{
				this.victoryPointsFloater.SetFormattedText("ID_UI_PLUSAMT", new object[]
				{
					victoryPoints
				});
				this.victoryPointsFloater.gameObject.SetActive(true);
				UITweenActivator tweenActivator = new UITweenActivator(this.victoryPointsFloater.gameObject, 0, true);
				tweenActivator.ResetToBeginning();
				tweenActivator.PlayForward();
				tweenActivator.onFinished += delegate()
				{
					if (this._passedMilestone && this.victoryPointsIcon != null)
					{
						FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_SectorBattleBar_Fill, true);
						GameUtils.LoadChild(this.victoryPointsIcon, GlobalPrefabData.Instance.sectorMapResPop.PathWithoutExtension);
					}
					this.UpdateMilestoneLabel(SectorMapHelper.GetParticipant().VictoryPoints, this._currentMilestoneVictoryPointsGoal, this._currentMilestoneLevel);
					if (this.victoryPointsFloater != null)
					{
						this.victoryPointsFloater.gameObject.SetActive(false);
					}
				};
			}
		}
		yield break;
	}

	// Token: 0x06003893 RID: 14483 RVA: 0x0013FCAC File Offset: 0x0013DEAC
	private void UpdateMilestoneLabel(int victoryPoints, int goal, int level)
	{
		if (victoryPoints < goal)
		{
			this.milestoneLabel.SetFormattedText("ID_UI_REWARD_MILESTONE:", new object[]
			{
				level + 1
			});
			this.victoryPointsLabel.LiteralText = string.Format(GlobalStringData.GetLocalizedString("ID_UI_OUTOF", true), victoryPoints.ToString(), goal.ToString());
		}
		else
		{
			this.milestoneLabel.text = "ID_UI_ALLMILESTONES_EARNED:";
			this.victoryPointsLabel.LiteralText = victoryPoints.ToString();
		}
	}

	// Token: 0x06003894 RID: 14484 RVA: 0x0013FD34 File Offset: 0x0013DF34
	private void OnBattlePlanChanged(FusionBattlePlanChangedData data)
	{
		if (this.battlePlansLabel != null)
		{
			this.battlePlansLabel.LiteralText = data.NewBattlePlan.ToString();
		}
	}

	// Token: 0x0400418A RID: 16778
	public SectorBattleProgressUIComponent progress;

	// Token: 0x0400418B RID: 16779
	public UILabel systemNameLabel;

	// Token: 0x0400418C RID: 16780
	public GameObject goButton;

	// Token: 0x0400418D RID: 16781
	public GameObject infoButton;

	// Token: 0x0400418E RID: 16782
	public UILabel victoryPointsLabel;

	// Token: 0x0400418F RID: 16783
	public UILabel battlePlansLabel;

	// Token: 0x04004190 RID: 16784
	public UILabel milestoneLabel;

	// Token: 0x04004191 RID: 16785
	public UILabel nextPrizeLabel;

	// Token: 0x04004192 RID: 16786
	public UILabel nextPrizeHeader;

	// Token: 0x04004193 RID: 16787
	public GameObject resolvingButtons;

	// Token: 0x04004194 RID: 16788
	public GameObject activeButtons;

	// Token: 0x04004195 RID: 16789
	public UILabel victoryPointsFloater;

	// Token: 0x04004196 RID: 16790
	public GameObject victoryPointsIcon;

	// Token: 0x04004197 RID: 16791
	private int _currentMilestoneVictoryPointsGoal;

	// Token: 0x04004198 RID: 16792
	private int _previousMilestoneVictoryPointsGoal;

	// Token: 0x04004199 RID: 16793
	private int _currentMilestoneLevel;

	// Token: 0x0400419A RID: 16794
	private int _previousMilestoneLevel;

	// Token: 0x0400419B RID: 16795
	private bool _passedMilestone;
}
