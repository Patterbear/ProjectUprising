using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;

// Token: 0x02000737 RID: 1847
public static class SectorMapHelper
{
	// Token: 0x1700074B RID: 1867
	// (get) Token: 0x060035F4 RID: 13812 RVA: 0x0013038C File Offset: 0x0012E58C
	private static FusionSectorBattleManager Manager
	{
		get
		{
			if (SectorMapHelper._manager == null)
			{
				SectorMapHelper._manager = Hub.Instance.GetManager<FusionSectorBattleManager>();
			}
			return SectorMapHelper._manager;
		}
	}

	// Token: 0x060035F5 RID: 13813 RVA: 0x001303AC File Offset: 0x0012E5AC
	public static FusionSocialSpace GetCurrentSocialSpace()
	{
		if (SectorMapHelper.GetSectorRoot() == null)
		{
			return null;
		}
		if (GameStateManager.Instance.State == eGameState.Overworld)
		{
			string name = GameStateManager.Instance.GetGameState<GameStateOverworld>().Region.GetName();
			FusionSocialSpace result = null;
			SectorMapHelper.GetSectorRoot().SocialSpacesByRegionId.TryGetValue(name, out result);
			return result;
		}
		return null;
	}

	// Token: 0x060035F6 RID: 13814 RVA: 0x00130404 File Offset: 0x0012E604
	public static FusionWorld GetCurrentWorld()
	{
		FusionSocialSpace currentSocialSpace = SectorMapHelper.GetCurrentSocialSpace();
		if (currentSocialSpace != null)
		{
			return currentSocialSpace.Parent;
		}
		return null;
	}

	// Token: 0x060035F7 RID: 13815 RVA: 0x00130428 File Offset: 0x0012E628
	public static FusionStarSystem GetCurrentStarSystem()
	{
		FusionSocialSpace currentSocialSpace = SectorMapHelper.GetCurrentSocialSpace();
		if (currentSocialSpace != null)
		{
			return currentSocialSpace.Parent.Parent;
		}
		return null;
	}

	// Token: 0x060035F8 RID: 13816 RVA: 0x00130450 File Offset: 0x0012E650
	public static SectorMapContentDescriptor GetContentOutsideSystem(FusionStarSystem currentSystem)
	{
		SectorMapContentDescriptor result = new SectorMapContentDescriptor();
		foreach (QuestLine line in StoryDataInterface.GetAllQuestLines())
		{
			if (!SectorMapHelper.IsQuestLineInSystem(line, currentSystem))
			{
				SectorMapHelper.CheckQuestForContent(line, ref result);
			}
		}
		return result;
	}

	// Token: 0x060035F9 RID: 13817 RVA: 0x001304CC File Offset: 0x0012E6CC
	public static SectorMapContentDescriptor GetContent(MapElementBase mapElement)
	{
		if (mapElement is FusionStarSystem)
		{
			return SectorMapHelper.GetContentInSystem(mapElement as FusionStarSystem);
		}
		if (mapElement is FusionWorld)
		{
			return SectorMapHelper.GetContentInWorld(mapElement as FusionWorld);
		}
		if (mapElement is FusionSocialSpace)
		{
			return SectorMapHelper.GetContentInSocialSpace(mapElement as FusionSocialSpace);
		}
		return new SectorMapContentDescriptor();
	}

	// Token: 0x060035FA RID: 13818 RVA: 0x00130524 File Offset: 0x0012E724
	public static SectorMapContentDescriptor GetContentOutsideSocialSpace(FusionSocialSpace socialSpace)
	{
		SectorMapContentDescriptor result = new SectorMapContentDescriptor();
		foreach (QuestLine questLine in StoryDataInterface.GetAllQuestLines())
		{
			if (StoryPrereqs.AreQuestLinePrereqsMet(questLine) && !SectorMapHelper.IsQuestLineInSocialSpace(questLine, socialSpace))
			{
				SectorMapHelper.CheckQuestForContent(questLine, ref result);
			}
		}
		return result;
	}

	// Token: 0x060035FB RID: 13819 RVA: 0x001305A8 File Offset: 0x0012E7A8
	public static SectorMapContentDescriptor GetContentInSystem(FusionStarSystem system)
	{
		SectorMapContentDescriptor result = new SectorMapContentDescriptor();
		foreach (QuestLine line in StoryDataInterface.GetAllQuestLines())
		{
			if (SectorMapHelper.IsQuestLineInSystem(line, system))
			{
				SectorMapHelper.CheckQuestForContent(line, ref result);
			}
		}
		return result;
	}

	// Token: 0x060035FC RID: 13820 RVA: 0x00130624 File Offset: 0x0012E824
	public static SectorMapContentDescriptor GetContentInWorld(FusionWorld world)
	{
		SectorMapContentDescriptor result = new SectorMapContentDescriptor();
		foreach (QuestLine line in StoryDataInterface.GetAllQuestLines())
		{
			if (SectorMapHelper.IsQuestLineInWorld(line, world))
			{
				SectorMapHelper.CheckQuestForContent(line, ref result);
			}
		}
		return result;
	}

	// Token: 0x060035FD RID: 13821 RVA: 0x001306A0 File Offset: 0x0012E8A0
	public static void GetContentInWorld(FusionWorld world, out SectorMapContentDescriptor worldContent, out SectorMapContentDescriptor socialSpaceContent)
	{
		worldContent = new SectorMapContentDescriptor();
		socialSpaceContent = new SectorMapContentDescriptor();
		foreach (QuestLine line in StoryDataInterface.GetAllQuestLines())
		{
			if (SectorMapHelper.IsQuestGiverWorld(line, world))
			{
				SectorMapHelper.CheckQuestForContent(line, ref worldContent);
			}
			else if (SectorMapHelper.IsQuestLineInSocialSpaces(line, world))
			{
				SectorMapHelper.CheckQuestForContent(line, ref socialSpaceContent);
			}
		}
	}

	// Token: 0x060035FE RID: 13822 RVA: 0x00130738 File Offset: 0x0012E938
	public static SectorMapContentDescriptor GetContentInSocialSpace(FusionSocialSpace socialSpace)
	{
		SectorMapContentDescriptor result = new SectorMapContentDescriptor();
		foreach (QuestLine line in StoryDataInterface.GetAllQuestLines())
		{
			if (SectorMapHelper.IsQuestLineInSocialSpace(line, socialSpace))
			{
				SectorMapHelper.CheckQuestForContent(line, ref result);
			}
		}
		return result;
	}

	// Token: 0x060035FF RID: 13823 RVA: 0x001307B4 File Offset: 0x0012E9B4
	public static void CheckQuestForContent(QuestLine line, ref SectorMapContentDescriptor content)
	{
		if (!StoryLogQuery.IsQuestLineCompletable(line))
		{
			return;
		}
		if (!SectorMapHelper.IsQuestLineMappable(line))
		{
			return;
		}
		if (!StoryPrereqs.AreQuestLinePrereqsMet(line))
		{
			return;
		}
		content.FillFromQuestLine(line);
	}

	// Token: 0x06003600 RID: 13824 RVA: 0x001307F0 File Offset: 0x0012E9F0
	public static bool IsQuestLineMappable(QuestLine line)
	{
		TaskBase nextDisplayableTaskFromQuestLine = StoryPrereqs.GetNextDisplayableTaskFromQuestLine(line);
		return nextDisplayableTaskFromQuestLine != null && (nextDisplayableTaskFromQuestLine.Objective.type == QuestObjective.eType.CompleteDungeon || nextDisplayableTaskFromQuestLine.Objective.type == QuestObjective.eType.EnterDungeon || nextDisplayableTaskFromQuestLine.Objective.type == QuestObjective.eType.TalkTo);
	}

	// Token: 0x06003601 RID: 13825 RVA: 0x00130840 File Offset: 0x0012EA40
	public static bool IsQuestLineInSystem(QuestLine line, FusionStarSystem currentSystem)
	{
		if (line.QuestGiver.Type == QuestGiver.eType.World && SectorMapHelper._manager.SectorRoot.WorldsById.ContainsKey(line.QuestGiver.WorldID) && SectorMapHelper._manager.SectorRoot.WorldsById[line.QuestGiver.WorldID].Parent.Id == currentSystem.Id)
		{
			return true;
		}
		bool questLineIsInSystem = false;
		line.ForEachSpawnPackage(delegate(QuestLine.SocialSpaceSpawnPackage package)
		{
			if (!questLineIsInSystem && package != null)
			{
				TaskBase nextDisplayableTaskFromQuestLine = StoryPrereqs.GetNextDisplayableTaskFromQuestLine(line);
				FusionSocialSpace fusionSocialSpace = null;
				SectorMapHelper._manager.SectorRoot.SocialSpacesByRegionId.TryGetValue(package.socialSpace, out fusionSocialSpace);
				if (nextDisplayableTaskFromQuestLine != null && fusionSocialSpace != null && fusionSocialSpace.Parent.Parent.Id == currentSystem.Id && SectorMapHelper.IsQuestGiverInSocialSpawnPackage(nextDisplayableTaskFromQuestLine, package))
				{
					questLineIsInSystem = true;
				}
			}
		}, true);
		return questLineIsInSystem;
	}

	// Token: 0x06003602 RID: 13826 RVA: 0x0013090C File Offset: 0x0012EB0C
	public static bool IsQuestLineInWorld(QuestLine line, FusionWorld currentWorld)
	{
		return SectorMapHelper.IsQuestGiverWorld(line, currentWorld) || SectorMapHelper.IsQuestLineInSocialSpaces(line, currentWorld);
	}

	// Token: 0x06003603 RID: 13827 RVA: 0x00130924 File Offset: 0x0012EB24
	public static bool IsQuestGiverWorld(QuestLine line, FusionWorld currentWorld)
	{
		TaskBase nextDisplayableTaskFromQuestLine = StoryPrereqs.GetNextDisplayableTaskFromQuestLine(line);
		return nextDisplayableTaskFromQuestLine != null && (nextDisplayableTaskFromQuestLine.Objective.type == QuestObjective.eType.CompleteDungeon && line.QuestGiver.Type == QuestGiver.eType.World && currentWorld.Id == line.QuestGiver.WorldID);
	}

	// Token: 0x06003604 RID: 13828 RVA: 0x00130980 File Offset: 0x0012EB80
	public static bool IsQuestLineInSocialSpaces(QuestLine line, FusionWorld currentWorld)
	{
		if (line == null || currentWorld == null)
		{
			return false;
		}
		TaskBase task = StoryPrereqs.GetNextDisplayableTaskFromQuestLine(line);
		if (task == null || line == null)
		{
			return false;
		}
		bool questLineIsInSocialSpaces = false;
		line.ForEachSpawnPackage(delegate(QuestLine.SocialSpaceSpawnPackage package)
		{
			if (!questLineIsInSocialSpaces && package != null)
			{
				FusionSocialSpace fusionSocialSpace = null;
				SectorMapHelper._manager.SectorRoot.SocialSpacesByRegionId.TryGetValue(package.socialSpace, out fusionSocialSpace);
				if (fusionSocialSpace != null && package != null && fusionSocialSpace.Parent.Id == currentWorld.Id && SectorMapHelper.IsQuestGiverInSocialSpawnPackage(task, package))
				{
					questLineIsInSocialSpaces = true;
				}
			}
		}, true);
		return questLineIsInSocialSpaces;
	}

	// Token: 0x06003605 RID: 13829 RVA: 0x001309F8 File Offset: 0x0012EBF8
	public static bool IsQuestLineInSocialSpace(QuestLine line, FusionSocialSpace socialSpace)
	{
		if (line == null || socialSpace == null)
		{
			return false;
		}
		TaskBase task = StoryPrereqs.GetNextDisplayableTaskFromQuestLine(line);
		if (task == null || line == null)
		{
			return false;
		}
		bool questLineIsInSocialSpace = false;
		line.ForEachSpawnPackage(delegate(QuestLine.SocialSpaceSpawnPackage package)
		{
			if (!questLineIsInSocialSpace && package != null)
			{
				FusionSocialSpace fusionSocialSpace = null;
				SectorMapHelper._manager.SectorRoot.SocialSpacesByRegionId.TryGetValue(package.socialSpace, out fusionSocialSpace);
				if (fusionSocialSpace != null && fusionSocialSpace.Id == socialSpace.Id && SectorMapHelper.IsQuestGiverInSocialSpawnPackage(task, package))
				{
					questLineIsInSocialSpace = true;
				}
			}
		}, true);
		return questLineIsInSocialSpace;
	}

	// Token: 0x06003606 RID: 13830 RVA: 0x00130A70 File Offset: 0x0012EC70
	private static bool IsQuestGiverInSocialSpawnPackage(TaskBase task, QuestLine.SocialSpaceSpawnPackage package)
	{
		QuestGiver questGiver = task.Line.QuestGiver;
		if (task.Objective != null && task.Objective.type == QuestObjective.eType.TalkTo)
		{
			questGiver = task.Objective.QuestGiver;
		}
		return null != questGiver && questGiver.Type != QuestGiver.eType.Unkown && package.WillSpawn(questGiver.CharacterName);
	}

	// Token: 0x06003607 RID: 13831 RVA: 0x00130ADC File Offset: 0x0012ECDC
	public static FusionSectorBattleInstance GetOngoingBattle()
	{
		if (SectorMapHelper.GetSectorRoot() == null)
		{
			return null;
		}
		FusionSectorBattleInstance fusionSectorBattleInstance = null;
		foreach (FusionStarSystem fusionStarSystem in SectorMapHelper.GetSectorRoot().StarSystemsById.Values)
		{
			foreach (FusionSectorBattleInstance fusionSectorBattleInstance2 in fusionStarSystem.SectorBattleInstances)
			{
				if (fusionSectorBattleInstance2.Status == eFusionSectorBattleInstanceStatus.Live || fusionSectorBattleInstance2.Status == eFusionSectorBattleInstanceStatus.Resolution)
				{
					fusionSectorBattleInstance = fusionSectorBattleInstance2;
					break;
				}
				if (fusionSectorBattleInstance2.Status == eFusionSectorBattleInstanceStatus.Preparation)
				{
					fusionSectorBattleInstance = fusionSectorBattleInstance2;
				}
			}
			if (fusionSectorBattleInstance != null && fusionSectorBattleInstance.Status == eFusionSectorBattleInstanceStatus.Live)
			{
				break;
			}
		}
		return fusionSectorBattleInstance;
	}

	// Token: 0x06003608 RID: 13832 RVA: 0x00130BE8 File Offset: 0x0012EDE8
	public static bool IsAnyBattleFillingReadiness()
	{
		if (SectorMapHelper.GetSectorRoot() == null)
		{
			return false;
		}
		foreach (FusionStarSystem fusionStarSystem in SectorMapHelper.GetSectorRoot().StarSystemsById.Values)
		{
			foreach (FusionSectorBattleInstance fusionSectorBattleInstance in fusionStarSystem.SectorBattleInstances)
			{
				if (fusionSectorBattleInstance.Status == eFusionSectorBattleInstanceStatus.FillingReadiness)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06003609 RID: 13833 RVA: 0x00130CC4 File Offset: 0x0012EEC4
	public static bool DoesAnyBattleMatchPredicate(System.Predicate<FusionSectorBattleInstance> predicate)
	{
		if (SectorMapHelper.GetSectorRoot() == null)
		{
			return false;
		}
		foreach (FusionStarSystem fusionStarSystem in SectorMapHelper.GetSectorRoot().StarSystemsById.Values)
		{
			foreach (FusionSectorBattleInstance obj in fusionStarSystem.SectorBattleInstances)
			{
				if (predicate(obj))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600360A RID: 13834 RVA: 0x00130DA0 File Offset: 0x0012EFA0
	public static FusionSectorBattleCartelRankReward GetCartelInfluenceInSystem(FusionStarSystem system)
	{
		FusionSectorBattleManager manager = SectorMapHelper.Manager;
		if (manager != null)
		{
			FusionSectorBattleCartelRankReward fusionSectorBattleCartelRankReward = null;
			manager.CartelInfluence.TryGetValue(system.Id, out fusionSectorBattleCartelRankReward);
			if (fusionSectorBattleCartelRankReward != null)
			{
				return fusionSectorBattleCartelRankReward;
			}
		}
		return null;
	}

	// Token: 0x0600360B RID: 13835 RVA: 0x00130DD8 File Offset: 0x0012EFD8
	public static FusionSectorBattleCartelRankReward GetCartelInfluenceForCurrentDungeon()
	{
		GameStateDungeon gameState = GameStateManager.Instance.GetGameState<GameStateDungeon>();
		if (gameState != null)
		{
			TaskBase currentTask = gameState.GetCurrentTask();
			if (currentTask != null)
			{
				FusionStarSystem fusionStarSystem = null;
				SectorMapHelper.GetSectorRoot().StarSystemsById.TryGetValue(currentTask.StarSystemId, out fusionStarSystem);
				if (fusionStarSystem != null)
				{
					return SectorMapHelper.GetCartelInfluenceInSystem(fusionStarSystem);
				}
			}
		}
		return null;
	}

	// Token: 0x0600360C RID: 13836 RVA: 0x00130E2C File Offset: 0x0012F02C
	public static void CheckForToasts()
	{
		FusionSectorBattleInstance ongoingBattle = SectorMapHelper.GetOngoingBattle();
		if (ongoingBattle != null && SectorMapHelper._lastOngoingBattle == null)
		{
			if (ongoingBattle.Status == eFusionSectorBattleInstanceStatus.Preparation)
			{
				SectorMapHelper.ShowToast(SectorMapHelper.eSectorBattleToast.BattleImminent, ongoingBattle);
			}
		}
		else if (ongoingBattle != null && SectorMapHelper._lastOngoingBattle != null)
		{
			if (SectorMapHelper._lastOngoingBattle.Status != ongoingBattle.Status)
			{
				eFusionSectorBattleInstanceStatus status = ongoingBattle.Status;
				if (status != eFusionSectorBattleInstanceStatus.Live)
				{
					if (status == eFusionSectorBattleInstanceStatus.Resolution)
					{
						SectorMapHelper.ShowToast(SectorMapHelper.eSectorBattleToast.BattleEnded, ongoingBattle);
					}
				}
				else
				{
					SectorMapHelper.ShowToast(SectorMapHelper.eSectorBattleToast.BattleBegun, ongoingBattle);
					if (SectorMapHelper.Manager.Participant != null && SectorMapHelper.Manager.Participant.BattlePlansConverted > 0)
					{
						UIModalModel.ShowNotification("ID_UI_PRIMARY_FACTION_UNLOCKED_TITLE", string.Format(GlobalStringData.GetLocalizedString("ID_UI_PRIMARY_FACTION_UNLOCKED_BODY", true), SectorMapHelper.Manager.Participant.BattlePlansConverted), 3f, true, false);
					}
				}
			}
			else if (ongoingBattle.Status == eFusionSectorBattleInstanceStatus.Live && ongoingBattle.EndsAt - 3600 > Time.Now && SectorMapHelper._lastOngoingBattle.EndsAt - 3600 < Time.Now)
			{
				SectorMapHelper.ShowToast(SectorMapHelper.eSectorBattleToast.BattleEndingSoon, ongoingBattle);
			}
		}
		SectorMapHelper._lastOngoingBattle = ongoingBattle;
	}

	// Token: 0x0600360D RID: 13837 RVA: 0x00130F68 File Offset: 0x0012F168
	private static void ShowToast(SectorMapHelper.eSectorBattleToast toast, FusionSectorBattleInstance battle)
	{
		if (SectorMapHelper.GetSectorRoot() == null)
		{
			return;
		}
		string localizedString = GlobalStringData.GetLocalizedString(string.Concat(new string[]
		{
			"ID_UI_SECTORBATTLETOAST_",
			toast.ToString().ToUpper(),
			"_",
			battle.Type.ToString().ToUpper(),
			"_TITLE"
		}), true);
		string text = GlobalStringData.GetLocalizedString(string.Concat(new string[]
		{
			"ID_UI_SECTORBATTLETOAST_",
			toast.ToString().ToUpper(),
			"_",
			battle.Type.ToString().ToUpper(),
			"_BODY"
		}), true);
		string arg = string.Empty;
		switch (toast)
		{
		case SectorMapHelper.eSectorBattleToast.BattleImminent:
			arg = UICountdown.GetCountdownString(battle.LivedAt, string.Empty);
			break;
		case SectorMapHelper.eSectorBattleToast.BattleEndingSoon:
			arg = UICountdown.GetCountdownString(battle.LivedAt + battle.Duration, string.Empty);
			break;
		}
		FusionStarSystem fusionStarSystem = SectorMapHelper.GetSectorRoot().StarSystemsById[battle.StarSystemId];
		text = string.Format(text, fusionStarSystem.DisplayName, arg);
		UIModalModel.ShowNotification(localizedString, text, 6f, false, false);
	}

	// Token: 0x0600360E RID: 13838 RVA: 0x001310B4 File Offset: 0x0012F2B4
	public static void ShowGoToSocialSpaceModal(FusionSocialSpace socialSpace)
	{
		string textTitle = string.Format(GlobalStringData.GetLocalizedString("ID_UI_TRAVELTO_TITLE", true), socialSpace.DisplayName);
		string textBody = string.Format(GlobalStringData.GetLocalizedString("ID_UI_TRAVELTO_BODY", true), socialSpace.DisplayName);
		SocialSpaceTravelModalModel modalModel = new SocialSpaceTravelModalModel(socialSpace);
		modalModel.hasTextTitleBeenPreLocalized = true;
		modalModel.textTitle = textTitle;
		modalModel.hasTextBodyBeenPreLocalized = true;
		modalModel.textBody = textBody;
		modalModel.action = delegate(eModalButtons button)
		{
			if (button == eModalButtons.Accept)
			{
				SectorMapHelper.GoToSocialSpace(socialSpace);
			}
			modalModel.CloseModalWindow();
		};
		modalModel.CreateAndShow();
	}

	// Token: 0x0600360F RID: 13839 RVA: 0x0013116C File Offset: 0x0012F36C
	public static void GoToSocialSpace(FusionSocialSpace socialSpace)
	{
		OverworldRegionModel model = OverworldRegionCatalog.Instance.GetModel(socialSpace.RegionId);
		SectorMapHelper.FireMapBIEvent(FusionTelemetry.eTutorialEvent.TapSocialSpace);
		SectorMapHelper.MarkSectorMapTutorialCompleted();
		if (SectorMapHelper.GetCurrentSocialSpace() == socialSpace)
		{
			UIWindowingSystem.Instance.CloseAllWindows(true);
		}
		else
		{
			GameStateManager.ToOverworld(false, model, -1, null, null);
		}
	}

	// Token: 0x06003610 RID: 13840 RVA: 0x001311C4 File Offset: 0x0012F3C4
	public static void RegisterForToastEvents()
	{
		SectorMapHelper.Manager.OnSectorBattleDataUpdated += SectorMapHelper.CheckForToasts;
		SectorMapHelper._lastOngoingBattle = SectorMapHelper.GetOngoingBattle();
	}

	// Token: 0x06003611 RID: 13841 RVA: 0x001311F4 File Offset: 0x0012F3F4
	public static void UnregisterForToastEvents()
	{
		SectorMapHelper.Manager.OnSectorBattleDataUpdated -= SectorMapHelper.CheckForToasts;
	}

	// Token: 0x06003612 RID: 13842 RVA: 0x0013120C File Offset: 0x0012F40C
	public static int GetCurrentBattlePlans()
	{
		return SectorMapHelper.Manager.Participant.BattlePlans;
	}

	// Token: 0x06003613 RID: 13843 RVA: 0x00131220 File Offset: 0x0012F420
	public static FusionSectorRoot GetSectorRoot()
	{
		return SectorMapHelper.Manager.SectorRoot;
	}

	// Token: 0x06003614 RID: 13844 RVA: 0x0013122C File Offset: 0x0012F42C
	public static void CheckForReadinessOrVPs(List<RedeemerItem> prizes)
	{
		foreach (RedeemerItem redeemerItem in prizes)
		{
			PrizeData.PrizeType prizeType = PrizeData.TypeFromString(redeemerItem.Type, redeemerItem.Data);
			if (prizeType == PrizeData.PrizeType.SectorBattleReadiness)
			{
				SectorMapHelper.MarkReadinessEarned(redeemerItem.Data);
			}
			else if (prizeType == PrizeData.PrizeType.SectorBattleVictoryPoints)
			{
				SectorMapHelper.MarkVictoryPointsEarned(redeemerItem.Quantity);
			}
		}
	}

	// Token: 0x06003615 RID: 13845 RVA: 0x001312C4 File Offset: 0x0012F4C4
	public static void MarkReadinessEarned(string id)
	{
		SectorMapHelper._systemReadinessEarned[id] = true;
	}

	// Token: 0x06003616 RID: 13846 RVA: 0x001312D4 File Offset: 0x0012F4D4
	public static void MarkVictoryPointsEarned(int victoryPoints)
	{
		SectorMapHelper._victoryPointsEarned = victoryPoints;
	}

	// Token: 0x06003617 RID: 13847 RVA: 0x001312DC File Offset: 0x0012F4DC
	public static bool HasEarnedReadiness(string id)
	{
		bool result = false;
		SectorMapHelper._systemReadinessEarned.TryGetValue(id, out result);
		return result;
	}

	// Token: 0x06003618 RID: 13848 RVA: 0x001312FC File Offset: 0x0012F4FC
	public static int GetEarnedVictoryPoints()
	{
		return SectorMapHelper._victoryPointsEarned;
	}

	// Token: 0x06003619 RID: 13849 RVA: 0x00131304 File Offset: 0x0012F504
	public static void MarkReadinessAnimPlayed(string id)
	{
		SectorMapHelper._systemReadinessEarned[id] = false;
	}

	// Token: 0x0600361A RID: 13850 RVA: 0x00131314 File Offset: 0x0012F514
	public static void MarkVictoryPointsAnimPlayed()
	{
		SectorMapHelper._victoryPointsEarned = 0;
	}

	// Token: 0x0600361B RID: 13851 RVA: 0x0013131C File Offset: 0x0012F51C
	public static FusionSectorBattleParticipant GetParticipant()
	{
		return SectorMapHelper.Manager.Participant;
	}

	// Token: 0x0600361C RID: 13852 RVA: 0x00131328 File Offset: 0x0012F528
	public static int GetBattlePlansConverted()
	{
		FusionGlobalSettingsManager manager = Hub.Instance.GetManager<FusionGlobalSettingsManager>();
		if (manager != null && manager.Settings.SectorBattleReadinessToBattlePlanConversionRate != 0)
		{
			return SectorMapHelper.GetParticipant().ReadinessEarned / manager.Settings.SectorBattleReadinessToBattlePlanConversionRate;
		}
		return 0;
	}

	// Token: 0x0600361D RID: 13853 RVA: 0x00131370 File Offset: 0x0012F570
	public static void FireMapBIEvent(FusionTelemetry.eTutorialEvent evt)
	{
		FlagsModel sectorMapTutorialFlag = GlobalUIData.Instance.sectorMapTutorialFlag;
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		if (sectorMapTutorialFlag != null && currentCharacter != null && !currentCharacter.FlagsRecord.FlagCheck(sectorMapTutorialFlag.GetId()))
		{
			FusionTelemetry.PostPrologueEvent(evt);
		}
	}

	// Token: 0x0600361E RID: 13854 RVA: 0x001313C4 File Offset: 0x0012F5C4
	public static void MarkSectorMapTutorialCompleted()
	{
		FlagsModel sectorMapTutorialFlag = GlobalUIData.Instance.sectorMapTutorialFlag;
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		if (sectorMapTutorialFlag != null && currentCharacter != null && !currentCharacter.FlagsRecord.FlagCheck(sectorMapTutorialFlag.GetId()))
		{
			currentCharacter.FlagsRecord.FlagSet(sectorMapTutorialFlag.GetId(), true);
		}
	}

	// Token: 0x04003EBD RID: 16061
	private static FusionSectorBattleManager _manager;

	// Token: 0x04003EBE RID: 16062
	private static FusionSectorBattleInstance _lastOngoingBattle;

	// Token: 0x04003EBF RID: 16063
	private static Dictionary<string, bool> _systemReadinessEarned = new Dictionary<string, bool>();

	// Token: 0x04003EC0 RID: 16064
	private static int _victoryPointsEarned;

	// Token: 0x02000738 RID: 1848
	private enum eSectorBattleToast
	{
		// Token: 0x04003EC2 RID: 16066
		BattleImminent,
		// Token: 0x04003EC3 RID: 16067
		BattleBegun,
		// Token: 0x04003EC4 RID: 16068
		BattleEnded,
		// Token: 0x04003EC5 RID: 16069
		BattleEndingSoon
	}
}
