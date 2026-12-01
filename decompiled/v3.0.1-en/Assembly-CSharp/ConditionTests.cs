using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000389 RID: 905
public static class ConditionTests
{
	// Token: 0x17000482 RID: 1154
	// (get) Token: 0x06001FB3 RID: 8115 RVA: 0x000CBE24 File Offset: 0x000CA024
	// (set) Token: 0x06001FB4 RID: 8116 RVA: 0x000CBE2C File Offset: 0x000CA02C
	public static DungeonModel Dungeon { get; set; }

	// Token: 0x06001FB5 RID: 8117 RVA: 0x000CBE34 File Offset: 0x000CA034
	public static bool EvaluateConditionGameState(eSceneType type)
	{
		return GameStateManager.Instance == null || (GameStateManager.Instance.State == eGameState.Overworld && (type & eSceneType.Overworld) != (eSceneType)0) || (GameStateManager.Instance.State == eGameState.Town && (type & eSceneType.Town) != (eSceneType)0) || (GameStateManager.Instance.State == eGameState.Dungeon && (type & eSceneType.Dungeon) != (eSceneType)0) || (GameStateManager.Instance.State == eGameState.CharacterSelector && (type & eSceneType.CharacterSelector) != (eSceneType)0) || (GameStateManager.Instance.State == eGameState.NameSelector && (type & eSceneType.NameSelector) != (eSceneType)0) || (GameStateManager.Instance.State == eGameState.SpiritRealm && (type & eSceneType.SpiritRealm) != (eSceneType)0) || (GameStateManager.Instance.State == eGameState.GachaMachine && (type & eSceneType.GachaMachine) != (eSceneType)0);
	}

	// Token: 0x06001FB6 RID: 8118 RVA: 0x000CBF0C File Offset: 0x000CA10C
	public static bool EvaluateConditionZoneSet(eZoneSet zoneSet)
	{
		return (GameStateManager.Instance.State == eGameState.Dungeon || GameStateManager.Instance.State == eGameState.Town) && GameStateManager.Instance.GetCurrentZoneSets() != null && GameStateManager.Instance.GetCurrentZoneSets().Contains(zoneSet);
	}

	// Token: 0x06001FB7 RID: 8119 RVA: 0x000CBF5C File Offset: 0x000CA15C
	public static bool EvaluateConditionAudioSocialRegion(eAudioSocialRegion audioSocialRegion)
	{
		if (GameStateManager.Instance.State == eGameState.Overworld)
		{
			GameStateOverworld gameState = GameStateManager.Instance.GetGameState<GameStateOverworld>();
			if (gameState != null && gameState.Region != null)
			{
				bool flag = string.Compare(AudioEnvironmentHelper.GetRegionName(audioSocialRegion), gameState.Region.internalName) == 0;
				FusionAudio.LogDebugInfo(string.Format("ConditionTests Evaluate: AudioSocialRegion is {0} = {1}  (GameStateOverworld.Region.internalName={2})", audioSocialRegion.ToString(), flag, gameState.Region.internalName));
				return flag;
			}
		}
		return false;
	}

	// Token: 0x06001FB8 RID: 8120 RVA: 0x000CBFE4 File Offset: 0x000CA1E4
	public static bool EvaluateConditionQuestComplete(string questGUID, int objectiveIndex)
	{
		return QuestLog.IsQuestComplete(questGUID) || (objectiveIndex != -1 && QuestLog.IsQuestObjectiveComplete(questGUID, objectiveIndex));
	}

	// Token: 0x06001FB9 RID: 8121 RVA: 0x000CC008 File Offset: 0x000CA208
	public static bool EvaluateConditionQuestComplete(int questGUID)
	{
		return QuestLog.IsQuestComplete(questGUID);
	}

	// Token: 0x06001FBA RID: 8122 RVA: 0x000CC010 File Offset: 0x000CA210
	public static bool EvaluateConditionQuestCurrent(string questGUID, int objectiveIndex)
	{
		CharacterRecordEntryQuests.QuestRecord currentQuestRecord = QuestLog.GetCurrentQuestRecord();
		return currentQuestRecord != null && currentQuestRecord.IsQuest(questGUID) && (objectiveIndex == -1 || currentQuestRecord.CurrentObjectiveIndex == objectiveIndex);
	}

	// Token: 0x06001FBB RID: 8123 RVA: 0x000CC04C File Offset: 0x000CA24C
	public static bool EvaluateConditionQuestObjectiveCurrent(int objectiveGUID)
	{
		return QuestLog.IsCurrentObjective(objectiveGUID);
	}

	// Token: 0x06001FBC RID: 8124 RVA: 0x000CC054 File Offset: 0x000CA254
	public static bool EvaluateConditionDungeon(int dungeonID)
	{
		if (GameStateManager.Instance.State != eGameState.Dungeon)
		{
			return false;
		}
		DungeonModel currentDungeon = GameStateManager.Instance.GetCurrentDungeon();
		return dungeonID == 0 || dungeonID == currentDungeon.id;
	}

	// Token: 0x06001FBD RID: 8125 RVA: 0x000CC090 File Offset: 0x000CA290
	public static bool EvaluateConditionSpiritRealmTrackEligible(string trackId)
	{
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		return currentCharacter != null && currentCharacter.SparxCharacterData.SpiritRealmData.IsEligibleForTrack(trackId);
	}

	// Token: 0x06001FBE RID: 8126 RVA: 0x000CC0C4 File Offset: 0x000CA2C4
	public static bool EvaluateConditionSpiritRealmDungeon()
	{
		if (GameStateManager.Instance.State != eGameState.Dungeon)
		{
			return false;
		}
		DungeonModel currentDungeon = GameStateManager.Instance.GetCurrentDungeon();
		return !(currentDungeon == null) && currentDungeon.isSpiritRealm;
	}

	// Token: 0x06001FBF RID: 8127 RVA: 0x000CC104 File Offset: 0x000CA304
	public static bool EvaluateConditionDungeonElement(eDamageType e)
	{
		if (GameStateManager.Instance.State != eGameState.Dungeon)
		{
			return false;
		}
		DungeonModel currentDungeon = GameStateManager.Instance.GetCurrentDungeon();
		return !(currentDungeon == null) && currentDungeon.element == e;
	}

	// Token: 0x06001FC0 RID: 8128 RVA: 0x000CC148 File Offset: 0x000CA348
	public static bool EvaluateConditionScreenRatio(ValueComparison comparison)
	{
		return comparison.Evaluate((float)Screen.width / (float)Screen.height);
	}

	// Token: 0x06001FC1 RID: 8129 RVA: 0x000CC160 File Offset: 0x000CA360
	private static int GetCharacterLevel()
	{
		int result = 0;
		if (CharacterManager.Instance.CurrentCharacter != null)
		{
			result = CharacterManager.Instance.CurrentCharacter.GeneralRecord.level;
		}
		else
		{
			CharacterRecord characterRecordPreview = CharacterManager.Instance.GetCharacterRecordPreview(CharacterManager.Instance.LatestCharacterId);
			if (characterRecordPreview != null)
			{
				result = CharacterManager.Instance.GetCharacterRecordPreview(CharacterManager.Instance.LatestCharacterId).GeneralRecord.level;
			}
		}
		return result;
	}

	// Token: 0x06001FC2 RID: 8130 RVA: 0x000CC1D4 File Offset: 0x000CA3D4
	public static bool EvaluateConditionCharacterLevel(ValueComparison comparison)
	{
		int characterLevel = ConditionTests.GetCharacterLevel();
		return comparison.Evaluate(characterLevel);
	}

	// Token: 0x06001FC3 RID: 8131 RVA: 0x000CC1F0 File Offset: 0x000CA3F0
	public static bool EvaluateConditionDateTime(ValueComparison comparison)
	{
		return comparison.Evaluate(EB.Time.Now);
	}

	// Token: 0x06001FC4 RID: 8132 RVA: 0x000CC200 File Offset: 0x000CA400
	public static bool EvaluateConditionCharacterClass(eClass charClass)
	{
		eClass eClass = eClass.Player;
		if (CharacterManager.Instance.CurrentCharacter != null)
		{
			eClass = CharacterManager.Instance.CurrentCharacter.GeneralRecord.characterClass;
		}
		else
		{
			CharacterRecord characterRecordPreview = CharacterManager.Instance.GetCharacterRecordPreview(CharacterManager.Instance.LatestCharacterId);
			if (characterRecordPreview != null)
			{
				eClass = CharacterManager.Instance.GetCharacterRecordPreview(CharacterManager.Instance.LatestCharacterId).GeneralRecord.characterClass;
			}
		}
		return charClass == eClass;
	}

	// Token: 0x06001FC5 RID: 8133 RVA: 0x000CC278 File Offset: 0x000CA478
	public static bool EvaluateConditionDungeonCompleted(int dungeonID)
	{
		DungeonModel model = DungeonCatalog.Instance.GetModel(dungeonID);
		return !(model == null) && model.IsCompleted;
	}

	// Token: 0x06001FC6 RID: 8134 RVA: 0x000CC2A8 File Offset: 0x000CA4A8
	public static bool EvaluateConditionFriends(ValueComparison comparison)
	{
		return comparison.Evaluate(TrackedProxyPlayerManager.Instance.CalculateNumFriends());
	}

	// Token: 0x06001FC7 RID: 8135 RVA: 0x000CC2BC File Offset: 0x000CA4BC
	public static bool EvaluateConditionHasSpirit(int spiritID)
	{
		CharacterRecord currentRecord = GameUtils.GetCurrentRecord();
		return currentRecord != null && currentRecord.SpiritsRecord.spirits.Find((SpiritInstance testSpirit) => testSpirit.Model.GetId() == spiritID) != null;
	}

	// Token: 0x06001FC8 RID: 8136 RVA: 0x000CC308 File Offset: 0x000CA508
	public static bool EvaluateConditionHasGear(int gearID)
	{
		return ConditionTests.FindGear(gearID, false) != null;
	}

	// Token: 0x06001FC9 RID: 8137 RVA: 0x000CC318 File Offset: 0x000CA518
	public static bool EvaluateConditionItemEquipped(int itemID)
	{
		CharacterRecord currentRecord = GameUtils.GetCurrentRecord();
		return currentRecord != null && currentRecord.EquipmentRecord.IsItemInAnyGearSet(itemID);
	}

	// Token: 0x06001FCA RID: 8138 RVA: 0x000CC340 File Offset: 0x000CA540
	public static bool EvaluateConditionStoryActNumber(ValueComparison comparison)
	{
		int currentValue = 0;
		if (CharacterManager.Instance.CurrentCharacter != null)
		{
			currentValue = CharacterManager.Instance.CurrentCharacter.GeneralRecord.act;
		}
		return comparison.Evaluate(currentValue);
	}

	// Token: 0x06001FCB RID: 8139 RVA: 0x000CC37C File Offset: 0x000CA57C
	public static bool EvaluateConditionPreferredFaction(eFaction faction)
	{
		eFaction eFaction = eFaction.Neutral;
		CharacterRecord currentRecord = GameUtils.GetCurrentRecord();
		if (currentRecord != null)
		{
			eFaction = currentRecord.ReputationRecord.PrimaryFaction;
		}
		return eFaction == faction;
	}

	// Token: 0x06001FCC RID: 8140 RVA: 0x000CC3A8 File Offset: 0x000CA5A8
	public static bool EvaluateDungeonLevel(ValueComparison comparison)
	{
		DungeonModel dungeonModel = (!(ConditionTests.Dungeon != null)) ? DungeonSetupManager.Instance.Dungeon : ConditionTests.Dungeon;
		int dungeonLevelForPartyWithTask = dungeonModel.GetDungeonLevelForPartyWithTask(DungeonSetupManager.Instance.Task);
		return comparison.Evaluate(dungeonLevelForPartyWithTask);
	}

	// Token: 0x06001FCD RID: 8141 RVA: 0x000CC3F4 File Offset: 0x000CA5F4
	public static bool EvaluateHasAbility(int abilityID)
	{
		CharacterRecord characterRecord = CharacterManager.Instance.CurrentCharacter ?? CharacterManager.Instance.GetCharacterRecordPreview(CharacterManager.Instance.LatestCharacterId);
		if (characterRecord == null)
		{
			return false;
		}
		AbilityModel dataModel = ModelLoader.Instance.GetDataModel<AbilityModel>(abilityID);
		return dataModel != null && characterRecord.AbilitiesRecord.GetAbilityForModel(dataModel) != null;
	}

	// Token: 0x06001FCE RID: 8142 RVA: 0x000CC45C File Offset: 0x000CA65C
	public static bool EvaluateConditionCanEvo(int ID)
	{
		GearModel dataModel = ModelLoader.Instance.GetDataModel<GearModel>(ID);
		GearInstance gearInstance = ConditionTests.FindGear(ID, true);
		if (gearInstance == null)
		{
			return false;
		}
		CharacterRecord characterRecord = CharacterManager.Instance.CurrentCharacter ?? CharacterManager.Instance.GetCharacterRecordPreview(CharacterManager.Instance.LatestCharacterId);
		if (characterRecord == null)
		{
			return false;
		}
		int num = 0;
		GearModel lhs = null;
		List<GearModel> list = new List<GearModel>();
		bool flag = false;
		if (dataModel is SpiritModel)
		{
			SpiritModel spiritModel = dataModel as SpiritModel;
			num = spiritModel.CostToEvolve();
			lhs = spiritModel.evolutionResult;
			list.AddRange(spiritModel.evolutionIngredients);
			list.AddRange(spiritModel.itemIngredients);
		}
		else if (dataModel is ItemModel)
		{
			ItemModel itemModel = dataModel as ItemModel;
			num = itemModel.CostToEvolve();
			lhs = itemModel.evolutionResult;
			list.AddRange(itemModel.evolutionIngredients);
			flag = true;
		}
		if (lhs == null)
		{
			return false;
		}
		ValueComparison comparison = new ValueComparison
		{
			comparisonType = ValueComparison.eComparisonType.HigherThanOrEqualTo,
			value = (float)num
		};
		if (!ConditionTests.EvaluateConditionGold(comparison))
		{
			return false;
		}
		List<GearInstance> list2 = new List<GearInstance>();
		if (!flag)
		{
			list2.AddRange(characterRecord.SpiritsRecord.spirits);
		}
		list2.AddRange(characterRecord.EquipmentRecord.items);
		list2.Remove(gearInstance);
		return list2.Contains(list);
	}

	// Token: 0x06001FCF RID: 8143 RVA: 0x000CC5BC File Offset: 0x000CA7BC
	public static bool EvaluateConditionCanPowerUp(int poweredUpID, int feedID)
	{
		GearInstance gearInstance = ConditionTests.FindGear(poweredUpID, false);
		if (gearInstance == null)
		{
			return false;
		}
		GearInstance gearInstance2 = ConditionTests.FindGear(feedID, false);
		if (gearInstance2 == null)
		{
			return false;
		}
		int num = 0;
		if (gearInstance is ItemInstance)
		{
			num = (gearInstance as ItemInstance).CostToPowerUp(new List<ItemInstance>
			{
				gearInstance2 as ItemInstance
			});
		}
		else if (gearInstance is SpiritInstance)
		{
			num = (gearInstance as SpiritInstance).CostToPowerUp(1);
		}
		ValueComparison comparison = new ValueComparison
		{
			comparisonType = ValueComparison.eComparisonType.HigherThanOrEqualTo,
			value = (float)num
		};
		return ConditionTests.EvaluateConditionGold(comparison);
	}

	// Token: 0x06001FD0 RID: 8144 RVA: 0x000CC658 File Offset: 0x000CA858
	public static bool EvaluateConditionGold(ValueComparison comparison)
	{
		long num = 0L;
		if (CharacterManager.Instance.CurrentCharacter != null)
		{
			num = CharacterManager.Instance.CurrentCharacter.SparxCharacterData.Gold;
		}
		else
		{
			CharacterRecord characterRecordPreview = CharacterManager.Instance.GetCharacterRecordPreview(CharacterManager.Instance.LatestCharacterId);
			if (characterRecordPreview != null)
			{
				num = characterRecordPreview.SparxCharacterData.Gold;
			}
		}
		return comparison.Evaluate((float)num);
	}

	// Token: 0x06001FD1 RID: 8145 RVA: 0x000CC6C0 File Offset: 0x000CA8C0
	public static bool EvaluateConditionTickets(ValueComparison comparison)
	{
		return comparison.Evaluate(ProfileManager.Instance.SocialCurrency);
	}

	// Token: 0x06001FD2 RID: 8146 RVA: 0x000CC6D4 File Offset: 0x000CA8D4
	public static bool EvaluateConditionConversation(global::Condition.eConversationPlayCondition conversationPlayCondition, int conversationID)
	{
		if (CharacterManager.Instance.CurrentCharacter != null)
		{
			if (conversationPlayCondition == global::Condition.eConversationPlayCondition.played)
			{
				return CharacterManager.Instance.CurrentCharacter.ConversationsRecord.HasConversationPlayed(conversationID);
			}
			if (conversationPlayCondition == global::Condition.eConversationPlayCondition.playedToday)
			{
				return CharacterManager.Instance.CurrentCharacter.ConversationsRecord.HasConversationPlayedToday(conversationID);
			}
		}
		return false;
	}

	// Token: 0x06001FD3 RID: 8147 RVA: 0x000CC734 File Offset: 0x000CA934
	public static bool EvaluateConditionFactionLevel()
	{
		return false;
	}

	// Token: 0x06001FD4 RID: 8148 RVA: 0x000CC738 File Offset: 0x000CA938
	public static bool EvaluateConditionLocale(string locale)
	{
		return string.Equals(EB.Version.GetLocale(), locale);
	}

	// Token: 0x06001FD5 RID: 8149 RVA: 0x000CC748 File Offset: 0x000CA948
	public static bool EvaluateConditionVersion(string version)
	{
		return string.Equals(ServerConditionTests.Instance.Data.Version, version);
	}

	// Token: 0x06001FD6 RID: 8150 RVA: 0x000CC760 File Offset: 0x000CA960
	public static bool EvaluateConditionHasFBID()
	{
		return !string.IsNullOrEmpty(ServerConditionTests.Instance.Data.Fbid);
	}

	// Token: 0x06001FD7 RID: 8151 RVA: 0x000CC784 File Offset: 0x000CA984
	public static bool EvaluateConditionSplit(string key, string requiredValue)
	{
		return ServerConditionTests.Instance.Data.Exp != null && ServerConditionTests.Instance.Data.Exp.ContainsKey(key) && object.Equals(ServerConditionTests.Instance.Data.Exp[key], requiredValue);
	}

	// Token: 0x06001FD8 RID: 8152 RVA: 0x000CC7DC File Offset: 0x000CA9DC
	public static bool EvaluateConditionMetaPower(ValueComparison comparison)
	{
		GameObject gameObject = global::PlayerManager.LocalPlayerGameObject();
		if (null != gameObject)
		{
			StatsComponent component = gameObject.GetComponent<StatsComponent>();
			if (null != component)
			{
				return comparison.Evaluate(component.GetCurrentMetaPower(eDamageType.None, 1));
			}
		}
		return false;
	}

	// Token: 0x06001FD9 RID: 8153 RVA: 0x000CC820 File Offset: 0x000CAA20
	public static bool EvaluateConditionCharacterAct(ValueComparison comparison)
	{
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		return currentCharacter != null && comparison.Evaluate(currentCharacter.GeneralRecord.act);
	}

	// Token: 0x06001FDA RID: 8154 RVA: 0x000CC854 File Offset: 0x000CAA54
	public static bool EvaluateConditionLineWithinProcDuration(string lineId, int duration)
	{
		QuestLine questLine = StoryDataInterface.FindQuestLine(lineId);
		return questLine != null && EB.Time.Now - StoryLogQuery.GetProcStartTimeForLine(questLine) < duration;
	}

	// Token: 0x06001FDB RID: 8155 RVA: 0x000CC88C File Offset: 0x000CAA8C
	public static bool EvaluateConditionPrimaryFaction(string factionName)
	{
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		return currentCharacter != null && currentCharacter.ReputationRecord.PrimaryFaction.ToServerString() == factionName;
	}

	// Token: 0x06001FDC RID: 8156 RVA: 0x000CC8C4 File Offset: 0x000CAAC4
	public static bool EvaluateConditionPrimaryFactionIsNone()
	{
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		return currentCharacter == null || currentCharacter.ReputationRecord.PrimaryFaction == eFaction.Neutral;
	}

	// Token: 0x06001FDD RID: 8157 RVA: 0x000CC8F4 File Offset: 0x000CAAF4
	public static bool EvaluateConditionOpportunityActive(string id)
	{
		ActiveFusionOpportunity activeOpportunity = OpportunityController.Instance.GetActiveOpportunity(id);
		return activeOpportunity != null && activeOpportunity.HasAccepted;
	}

	// Token: 0x06001FDE RID: 8158 RVA: 0x000CC924 File Offset: 0x000CAB24
	public static bool EvaluateConditionHasSpent(ValueComparison comparison)
	{
		return comparison.Evaluate(ServerConditionTests.Instance.Data.Revenue);
	}

	// Token: 0x06001FDF RID: 8159 RVA: 0x000CC93C File Offset: 0x000CAB3C
	public static bool EvaluateConditionDaysSinceInstallation(ValueComparison comparison)
	{
		DateTime d = EB.Time.FromPosixTime(ServerConditionTests.Instance.Data.TimeJoin);
		int days = (EB.Time.FromPosixTime(EB.Time.Now) - d).Days;
		return comparison.Evaluate(days);
	}

	// Token: 0x06001FE0 RID: 8160 RVA: 0x000CC980 File Offset: 0x000CAB80
	public static bool EvaluateConditionPurchasedPayout(string payoutKey, ValueComparison comparison)
	{
		return ServerConditionTests.Instance.Data.PaymentPayouts != null && ServerConditionTests.Instance.Data.PaymentPayouts.Contains(payoutKey) && comparison.Evaluate((int)ServerConditionTests.Instance.Data.PaymentPayouts[payoutKey]);
	}

	// Token: 0x06001FE1 RID: 8161 RVA: 0x000CC9E0 File Offset: 0x000CABE0
	public static bool EvaluateConditionStoryQuestLineActive(string Id)
	{
		return CharacterManager.Instance.CurrentCharacter != null && StoryLogQuery.IsQuestLineInLog(Id) && !StoryLogQuery.HasQuestLineEverBeenCompleted(Id);
	}

	// Token: 0x06001FE2 RID: 8162 RVA: 0x000CCA14 File Offset: 0x000CAC14
	public static bool EvaluateConditionStoryQuestLineComplete(string Id)
	{
		return CharacterManager.Instance.CurrentCharacter != null && StoryLogQuery.HasQuestLineEverBeenCompleted(Id);
	}

	// Token: 0x06001FE3 RID: 8163 RVA: 0x000CCA30 File Offset: 0x000CAC30
	public static bool EvaluateConditionStoryTaskActive(string Id)
	{
		return CharacterManager.Instance.CurrentCharacter != null && StoryLogQuery.IsTaskInProgress(Id);
	}

	// Token: 0x06001FE4 RID: 8164 RVA: 0x000CCA4C File Offset: 0x000CAC4C
	public static bool EvaluateConditionStoryTaskComplete(string Id)
	{
		return CharacterManager.Instance.CurrentCharacter != null && StoryLogQuery.HasTaskBeenCompleted(Id);
	}

	// Token: 0x06001FE5 RID: 8165 RVA: 0x000CCA68 File Offset: 0x000CAC68
	public static bool EvaluateConditionIsStoryQuestLineInLog(string Id)
	{
		return CharacterManager.Instance.CurrentCharacter != null && StoryLogQuery.IsQuestLineInLog(Id);
	}

	// Token: 0x06001FE6 RID: 8166 RVA: 0x000CCA84 File Offset: 0x000CAC84
	public static bool EvaluateConditionIsUser(int userId)
	{
		return Hub.Instance.LoginManager.LocalUser.Id.Value == (long)userId;
	}

	// Token: 0x06001FE7 RID: 8167 RVA: 0x000CCAB0 File Offset: 0x000CACB0
	public static bool EvaluateConditionIsUser(string[] userIds)
	{
		for (int i = 0; i < userIds.Length; i++)
		{
			if (ConditionTests.EvaluateConditionIsUser(Convert.ToInt32(userIds[i])))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001FE8 RID: 8168 RVA: 0x000CCAE8 File Offset: 0x000CACE8
	public static bool EvaluateConditionIsPlatform(string platform)
	{
		if (platform != null)
		{
			if (ConditionTests.<>f__switch$map8 == null)
			{
				ConditionTests.<>f__switch$map8 = new Dictionary<string, int>(2)
				{
					{
						"iphone",
						0
					},
					{
						"android",
						1
					}
				};
			}
			int num;
			if (ConditionTests.<>f__switch$map8.TryGetValue(platform, out num))
			{
				if (num == 0)
				{
					return Application.platform == RuntimePlatform.IPhonePlayer;
				}
				if (num == 1)
				{
					return Application.platform == RuntimePlatform.Android;
				}
			}
		}
		return false;
	}

	// Token: 0x06001FE9 RID: 8169 RVA: 0x000CCB68 File Offset: 0x000CAD68
	public static bool EvaluateConditionPartySize(ValueComparison comparison)
	{
		return comparison.Evaluate(PartyHandler.Instance.PartySize);
	}

	// Token: 0x06001FEA RID: 8170 RVA: 0x000CCB7C File Offset: 0x000CAD7C
	public static bool EvaluateConditionCharactersInDungeonCount(ValueComparison comparison)
	{
		return comparison.Evaluate(MultiplayerSession.NumberOfPlayersInGame);
	}

	// Token: 0x06001FEB RID: 8171 RVA: 0x000CCB8C File Offset: 0x000CAD8C
	public static bool EvaluateConditionFlagCompleted(int ID)
	{
		return GameUtils.GetCurrentRecord() != null && GameUtils.GetCurrentRecord().FlagsRecord != null && GameUtils.GetCurrentRecord().FlagsRecord.FlagCheck(ID);
	}

	// Token: 0x06001FEC RID: 8172 RVA: 0x000CCBC4 File Offset: 0x000CADC4
	public static void GetRecurringStartAndEndTimes(string startString, string endString, string durationString, string cooldownString, out int startTime, out int endTime)
	{
		startTime = int.MaxValue;
		endTime = int.MaxValue;
		if (string.IsNullOrEmpty(startString) || string.IsNullOrEmpty(durationString) || string.IsNullOrEmpty(cooldownString))
		{
			return;
		}
		DateTime dateTime = DateTime.Parse(startString);
		DateTime t = string.IsNullOrEmpty(endString) ? EB.Time.FromPosixTime(EB.Time.Now + 1) : DateTime.Parse(endString);
		int num = Convert.ToInt32(durationString);
		int num2 = Convert.ToInt32(cooldownString);
		DateTime dateTime2 = EB.Time.FromPosixTime(EB.Time.Now);
		if (dateTime2 > t)
		{
			return;
		}
		if (dateTime2 < dateTime)
		{
			startTime = EB.Time.ToPosixTime(dateTime);
			endTime = startTime + num;
		}
		else
		{
			int num3 = num + num2;
			double totalSeconds = (dateTime2 - dateTime).TotalSeconds;
			int num4 = (int)totalSeconds / num3;
			if (dateTime2 > dateTime.AddSeconds((double)(num4 * num3 + num)))
			{
				num4++;
			}
			DateTime time = dateTime.AddSeconds((double)(num4 * num3));
			DateTime time2 = time.AddSeconds((double)num);
			startTime = EB.Time.ToPosixTime(time);
			endTime = EB.Time.ToPosixTime(time2);
		}
	}

	// Token: 0x06001FED RID: 8173 RVA: 0x000CCCE8 File Offset: 0x000CAEE8
	public static bool EvaluateConditionTimeReoccur(string startString, string endString, string durationString, string cooldownString)
	{
		if (string.IsNullOrEmpty(startString) || string.IsNullOrEmpty(durationString) || string.IsNullOrEmpty(cooldownString))
		{
			return false;
		}
		DateTime start = DateTime.Parse(startString);
		DateTime end = string.IsNullOrEmpty(endString) ? EB.Time.FromPosixTime(EB.Time.Now + 1) : DateTime.Parse(endString);
		int intervalDurationSeconds = Convert.ToInt32(durationString);
		int intervalCoolDownSeconds = Convert.ToInt32(cooldownString);
		return ConditionTests.EvaluateConditionTimeReoccur(start, end, intervalDurationSeconds, intervalCoolDownSeconds);
	}

	// Token: 0x06001FEE RID: 8174 RVA: 0x000CCD5C File Offset: 0x000CAF5C
	private static bool EvaluateConditionTimeReoccur(DateTime start, DateTime end, int intervalDurationSeconds, int intervalCoolDownSeconds)
	{
		if (intervalDurationSeconds <= 0 || intervalCoolDownSeconds < 0)
		{
			return false;
		}
		DateTime dateTime = EB.Time.FromPosixTime(EB.Time.Now);
		if (dateTime < start || dateTime >= end)
		{
			return false;
		}
		int num = intervalDurationSeconds + intervalCoolDownSeconds;
		double totalSeconds = (dateTime - start).TotalSeconds;
		int num2 = (int)totalSeconds / num;
		DateTime t = start.AddSeconds((double)(num2 * num));
		DateTime t2 = t.AddSeconds((double)intervalDurationSeconds);
		return dateTime >= t && dateTime < t2;
	}

	// Token: 0x06001FEF RID: 8175 RVA: 0x000CCDE8 File Offset: 0x000CAFE8
	public static bool GetStartAndEndTime(List<EB.Sparx.Condition> conditions, out int startTime, out int endTime)
	{
		startTime = int.MaxValue;
		endTime = int.MaxValue;
		foreach (EB.Sparx.Condition condition in conditions)
		{
			if (condition.Name == "start")
			{
				startTime = EB.Time.ToPosixTime(DateTime.Parse(condition.Value));
			}
			else if (condition.Name == "end")
			{
				endTime = EB.Time.ToPosixTime(DateTime.Parse(condition.Value));
			}
			else if (condition.Name == "reoccur")
			{
				char[] separator = new char[]
				{
					';'
				};
				string[] array = condition.Value2.Split(separator);
				ConditionTests.GetRecurringStartAndEndTimes(array[0], array[1], array[2], array[3], out startTime, out endTime);
			}
		}
		return startTime < int.MaxValue && endTime < int.MaxValue;
	}

	// Token: 0x06001FF0 RID: 8176 RVA: 0x000CCF04 File Offset: 0x000CB104
	private static GearInstance FindGear(int gearID, bool isMaxLevel = false)
	{
		CharacterRecord characterRecord = CharacterManager.Instance.CurrentCharacter ?? CharacterManager.Instance.GetCharacterRecordPreview(CharacterManager.Instance.LatestCharacterId);
		if (characterRecord == null)
		{
			return null;
		}
		GearModel dataModel = ModelLoader.Instance.GetDataModel<GearModel>(gearID);
		if (dataModel is SpiritModel)
		{
			return characterRecord.SpiritsRecord.spirits.Find((SpiritInstance gear) => gear.GearModel.GetId() == gearID && (!isMaxLevel || ConditionTests.IsGearInstanceMaxLevel(gear)));
		}
		if (dataModel is ItemModel)
		{
			return characterRecord.EquipmentRecord.items.Find((ItemInstance gear) => gear.GearModel.GetId() == gearID && (!isMaxLevel || ConditionTests.IsGearInstanceMaxLevel(gear)));
		}
		return null;
	}

	// Token: 0x06001FF1 RID: 8177 RVA: 0x000CCFB8 File Offset: 0x000CB1B8
	private static bool IsGearInstanceMaxLevel(GearInstance inst)
	{
		if (inst is ItemInstance)
		{
			ItemInstance itemInstance = inst as ItemInstance;
			return itemInstance.PowerUpLevel >= itemInstance.Model.maxPowerUpLevel;
		}
		if (inst is SpiritInstance)
		{
			SpiritInstance spiritInstance = inst as SpiritInstance;
			return spiritInstance.Level >= spiritInstance.Model.maxLevel;
		}
		return false;
	}

	// Token: 0x06001FF2 RID: 8178 RVA: 0x000CD018 File Offset: 0x000CB218
	private static bool Contains(this List<GearInstance> list, List<GearModel> contained)
	{
		ConditionTests.<Contains>c__AnonStorey1E0 <Contains>c__AnonStorey1E = new ConditionTests.<Contains>c__AnonStorey1E0();
		<Contains>c__AnonStorey1E.contained = contained;
		<Contains>c__AnonStorey1E.foundInstances = new GearInstance[<Contains>c__AnonStorey1E.contained.Count];
		int i;
		for (i = 0; i < <Contains>c__AnonStorey1E.foundInstances.Length; i++)
		{
			GearInstance gearInstance = list.Find((GearInstance test) => test.GearModel.GetId() == <Contains>c__AnonStorey1E.contained[i].GetId() && Array.IndexOf<GearInstance>(<Contains>c__AnonStorey1E.foundInstances, test) < 0);
			if (gearInstance == null)
			{
				return false;
			}
			<Contains>c__AnonStorey1E.foundInstances[i] = gearInstance;
		}
		return true;
	}

	// Token: 0x06001FF3 RID: 8179 RVA: 0x000CD0AC File Offset: 0x000CB2AC
	public static void AddRange<T, S>(this List<T> list, List<S> newList) where S : T
	{
		if (list == null || newList == null)
		{
			return;
		}
		for (int i = 0; i < newList.Count; i++)
		{
			list.Add((T)((object)newList[i]));
		}
	}
}
