using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;

// Token: 0x0200038B RID: 907
public class ServerConditionTests
{
	// Token: 0x06001FF4 RID: 8180 RVA: 0x000CD0F4 File Offset: 0x000CB2F4
	private ServerConditionTests()
	{
		this.RegisterForGameCallbacks();
	}

	// Token: 0x17000483 RID: 1155
	// (get) Token: 0x06001FF6 RID: 8182 RVA: 0x000CD108 File Offset: 0x000CB308
	public static ServerConditionTests Instance
	{
		get
		{
			return ServerConditionTests.Create();
		}
	}

	// Token: 0x17000484 RID: 1156
	// (get) Token: 0x06001FF7 RID: 8183 RVA: 0x000CD110 File Offset: 0x000CB310
	public FusionUserData Data
	{
		get
		{
			return this._data;
		}
	}

	// Token: 0x06001FF8 RID: 8184 RVA: 0x000CD118 File Offset: 0x000CB318
	public static ServerConditionTests Create()
	{
		if (ServerConditionTests._instance == null)
		{
			ServerConditionTests._instance = new ServerConditionTests();
		}
		return ServerConditionTests._instance;
	}

	// Token: 0x06001FF9 RID: 8185 RVA: 0x000CD134 File Offset: 0x000CB334
	public void OnLevelStart(LevelStartEvent e)
	{
		Hub.Instance.GetManager<FusionUserManager>().FetchUserData(new EB.Action<eResponseCode, FusionUserData>(this.UpdateUserData));
	}

	// Token: 0x06001FFA RID: 8186 RVA: 0x000CD154 File Offset: 0x000CB354
	public static bool ArePrereqsMet(List<EB.Sparx.Condition> userConditions, List<EB.Sparx.Condition> characterConditions, List<EB.Sparx.Condition> dateConditions, List<EB.Sparx.Condition> sectorBattleConditions = null, List<EB.Sparx.Condition> starSystemConditions = null)
	{
		return ServerConditionTests.ArePrereqsMet(userConditions, eConditionType.User) && ServerConditionTests.ArePrereqsMet(characterConditions, eConditionType.Character) && ServerConditionTests.ArePrereqsMet(dateConditions, eConditionType.Date) && (sectorBattleConditions == null || ServerConditionTests.ArePrereqsMet(sectorBattleConditions, eConditionType.SectorBattle)) && (starSystemConditions == null || ServerConditionTests.ArePrereqsMet(starSystemConditions, eConditionType.StarSystem));
	}

	// Token: 0x06001FFB RID: 8187 RVA: 0x000CD1AC File Offset: 0x000CB3AC
	public static bool AreCharacterConditionsMet(List<EB.Sparx.Condition> characterConditions)
	{
		return ServerConditionTests.ArePrereqsMet(characterConditions, eConditionType.Character);
	}

	// Token: 0x06001FFC RID: 8188 RVA: 0x000CD1B8 File Offset: 0x000CB3B8
	public static bool ArePrereqsMet(ConditionSet prereqs)
	{
		return ServerConditionTests.ArePrereqsMet(prereqs.UserConditions, prereqs.CharacterConditions, prereqs.DateConditions, prereqs.SectorBattleConditions, prereqs.StarSystemConditions);
	}

	// Token: 0x17000485 RID: 1157
	// (get) Token: 0x06001FFD RID: 8189 RVA: 0x000CD1E8 File Offset: 0x000CB3E8
	private static HashSet<string> CheckedConditions
	{
		get
		{
			if (ServerConditionTests._checkedConditions == null)
			{
				ServerConditionTests._checkedConditions = new HashSet<string>();
			}
			return ServerConditionTests._checkedConditions;
		}
	}

	// Token: 0x17000486 RID: 1158
	// (get) Token: 0x06001FFE RID: 8190 RVA: 0x000CD204 File Offset: 0x000CB404
	private static ValueComparison Comparison
	{
		get
		{
			if (ServerConditionTests._comparison == null)
			{
				ServerConditionTests._comparison = new ValueComparison();
			}
			return ServerConditionTests._comparison;
		}
	}

	// Token: 0x06001FFF RID: 8191 RVA: 0x000CD220 File Offset: 0x000CB420
	private static bool ArePrereqsMet(List<EB.Sparx.Condition> conditions, eConditionType conditionType)
	{
		ServerConditionTests.CheckedConditions.Clear();
		return ServerConditionTests.AreOrTestConditionsMet(conditions, ServerConditionTests.CheckedConditions, conditionType) && ServerConditionTests.AreAndTestConditionsMet(conditions, ServerConditionTests.CheckedConditions, conditionType);
	}

	// Token: 0x06002000 RID: 8192 RVA: 0x000CD258 File Offset: 0x000CB458
	private static bool AreOrTestConditionsMet(List<EB.Sparx.Condition> conditions, HashSet<string> alreadyChecked, eConditionType conditionType)
	{
		return ServerConditionTests.AreConditionsMet(true, conditions, ServerConditionTests.CheckedConditions, conditionType);
	}

	// Token: 0x06002001 RID: 8193 RVA: 0x000CD268 File Offset: 0x000CB468
	private static bool AreAndTestConditionsMet(List<EB.Sparx.Condition> conditions, HashSet<string> alreadyChecked, eConditionType conditionType)
	{
		return ServerConditionTests.AreConditionsMet(false, conditions, ServerConditionTests.CheckedConditions, conditionType);
	}

	// Token: 0x06002002 RID: 8194 RVA: 0x000CD278 File Offset: 0x000CB478
	private static bool AreConditionsMet(bool orCondition, List<EB.Sparx.Condition> conditions, HashSet<string> alreadyChecked, eConditionType conditionType)
	{
		if (conditions == null)
		{
			return true;
		}
		bool flag = false;
		for (int i = conditions.Count - 1; i >= 0; i--)
		{
			EB.Sparx.Condition condition = conditions[i];
			if (orCondition == condition.Or)
			{
				if (alreadyChecked.Add(condition.CondString))
				{
					bool flag2 = false;
					flag = true;
					switch (conditionType)
					{
					case eConditionType.User:
						flag2 = ServerConditionTests.IsUserConditionMet(condition);
						break;
					case eConditionType.Character:
						flag2 = ServerConditionTests.IsCharacterConditionMet(condition);
						break;
					case eConditionType.Date:
						flag2 = ServerConditionTests.IsDateConditionMet(condition);
						break;
					case eConditionType.SectorBattle:
						flag2 = ServerConditionTests.IsSectorBattleConditionMet(condition);
						break;
					case eConditionType.StarSystem:
						flag2 = ServerConditionTests.IsStarSystemConditionMet(condition);
						break;
					}
					if (orCondition && flag2)
					{
						return true;
					}
					if (!orCondition && !flag2)
					{
						return false;
					}
				}
			}
		}
		return !flag || !orCondition;
	}

	// Token: 0x06002003 RID: 8195 RVA: 0x000CD36C File Offset: 0x000CB56C
	public static bool IsConditionMet(EB.Sparx.Condition condition, eConditionType conditionType)
	{
		switch (conditionType)
		{
		case eConditionType.User:
			return ServerConditionTests.IsUserConditionMet(condition);
		case eConditionType.Character:
			return ServerConditionTests.IsCharacterConditionMet(condition);
		case eConditionType.Date:
			return ServerConditionTests.IsDateConditionMet(condition);
		case eConditionType.SectorBattle:
			return ServerConditionTests.IsSectorBattleConditionMet(condition);
		case eConditionType.StarSystem:
			return ServerConditionTests.IsStarSystemConditionMet(condition);
		default:
			return false;
		}
	}

	// Token: 0x06002004 RID: 8196 RVA: 0x000CD3C0 File Offset: 0x000CB5C0
	private static bool IsUserConditionMet(EB.Sparx.Condition sparxCondition)
	{
		string name = sparxCondition.Name;
		switch (name)
		{
		case "has_spent":
			ServerConditionTests.Comparison.value = (float)Convert.ToInt32(sparxCondition.Value);
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.HigherThanOrEqualTo;
			return ConditionTests.EvaluateConditionHasSpent(ServerConditionTests.Comparison);
		case "hasnt_spent":
			ServerConditionTests.Comparison.value = 0f;
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.LesserThanOrEqualTo;
			return ConditionTests.EvaluateConditionHasSpent(ServerConditionTests.Comparison);
		case "has_reached_level":
			ServerConditionTests.Comparison.value = (float)Convert.ToInt32(sparxCondition.Value);
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.HigherThanOrEqualTo;
			return ConditionTests.EvaluateConditionCharacterLevel(ServerConditionTests._comparison);
		case "first_days":
			ServerConditionTests.Comparison.value = (float)Convert.ToInt32(sparxCondition.Value);
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.LesserThan;
			return ConditionTests.EvaluateConditionDaysSinceInstallation(ServerConditionTests.Comparison);
		case "locale":
			return ConditionTests.EvaluateConditionLocale(sparxCondition.Value);
		case "version":
			return ConditionTests.EvaluateConditionVersion(sparxCondition.Value);
		case "fb_id":
			return ConditionTests.EvaluateConditionHasFBID();
		case "not_fb_id":
			return !ConditionTests.EvaluateConditionHasFBID();
		case "specific_user":
			return ConditionTests.EvaluateConditionIsUser(Convert.ToInt32(sparxCondition.Value));
		case "split":
		{
			char[] separator = new char[]
			{
				'/'
			};
			string[] array = sparxCondition.Value.Split(separator);
			return ConditionTests.EvaluateConditionSplit(array[0], array[1]);
		}
		case "purchased_payout":
			ServerConditionTests.Comparison.value = (float)Convert.ToInt32(sparxCondition.Value2);
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.HigherThanOrEqualTo;
			return ConditionTests.EvaluateConditionPurchasedPayout(sparxCondition.Value, ServerConditionTests._comparison);
		case "not_purchased_payout":
			ServerConditionTests.Comparison.value = (float)Convert.ToInt32(sparxCondition.Value2);
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.LesserThan;
			return ConditionTests.EvaluateConditionPurchasedPayout(sparxCondition.Value, ServerConditionTests._comparison);
		case "userlist":
		{
			char[] separator2 = new char[]
			{
				',',
				' ',
				'\n'
			};
			string[] userIds = sparxCondition.Value2.Split(separator2);
			return ConditionTests.EvaluateConditionIsUser(userIds);
		}
		case "platform":
			return ConditionTests.EvaluateConditionIsPlatform(sparxCondition.Value);
		}
		return false;
	}

	// Token: 0x06002005 RID: 8197 RVA: 0x000CD6AC File Offset: 0x000CB8AC
	private static bool IsCharacterConditionMet(EB.Sparx.Condition sparxCondition)
	{
		string name = sparxCondition.Name;
		switch (name)
		{
		case "character_at_or_above_level":
			ServerConditionTests.Comparison.value = (float)Convert.ToInt32(sparxCondition.Value);
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.HigherThanOrEqualTo;
			return ConditionTests.EvaluateConditionCharacterLevel(ServerConditionTests._comparison);
		case "character_at_level":
			ServerConditionTests.Comparison.value = (float)Convert.ToInt32(sparxCondition.Value);
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.EqualTo;
			return ConditionTests.EvaluateConditionCharacterLevel(ServerConditionTests._comparison);
		case "character_above_level":
			ServerConditionTests.Comparison.value = (float)Convert.ToInt32(sparxCondition.Value);
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.HigherThan;
			return ConditionTests.EvaluateConditionCharacterLevel(ServerConditionTests._comparison);
		case "character_at_or_below_level":
			ServerConditionTests.Comparison.value = (float)Convert.ToInt32(sparxCondition.Value);
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.LesserThanOrEqualTo;
			return ConditionTests.EvaluateConditionCharacterLevel(ServerConditionTests._comparison);
		case "character_below_level":
			ServerConditionTests.Comparison.value = (float)Convert.ToInt32(sparxCondition.Value);
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.LesserThan;
			return ConditionTests.EvaluateConditionCharacterLevel(ServerConditionTests._comparison);
		case "character_level_between":
			ServerConditionTests.Comparison.value = (float)Convert.ToInt32(sparxCondition.Value);
			ServerConditionTests.Comparison.value2 = (float)Convert.ToInt32(sparxCondition.Value2);
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.Between;
			return ConditionTests.EvaluateConditionCharacterLevel(ServerConditionTests._comparison);
		case "fte_quest_objective_active":
			return ConditionTests.EvaluateConditionQuestObjectiveCurrent(Convert.ToInt32(sparxCondition.Value));
		case "character_class":
			return ConditionTests.EvaluateConditionCharacterClass((eClass)Convert.ToInt32(sparxCondition.Value));
		case "fte_quest_completed":
			return ConditionTests.EvaluateConditionQuestComplete(GameUtils.SafeCastInt32<string>(sparxCondition.Value, -1));
		case "fte_quest_incompleted":
			return !ConditionTests.EvaluateConditionQuestComplete(Convert.ToInt32(sparxCondition.Value));
		case "has_spirit":
			return ConditionTests.EvaluateConditionHasSpirit(Convert.ToInt32(sparxCondition.Value));
		case "quest_line_completed":
			return ConditionTests.EvaluateConditionStoryQuestLineComplete(sparxCondition.Value);
		case "quest_line_incompleted":
			return !ConditionTests.EvaluateConditionStoryQuestLineComplete(sparxCondition.Value);
		case "quest_task_completed":
			return ConditionTests.EvaluateConditionStoryTaskComplete(sparxCondition.Value2);
		case "quest_task_incompleted":
			return !ConditionTests.EvaluateConditionStoryTaskComplete(sparxCondition.Value2);
		case "quest_line_in_log":
			return ConditionTests.EvaluateConditionIsStoryQuestLineInLog(sparxCondition.Value);
		case "dialogue_sequence_read":
			return ConditionTests.EvaluateConditionConversation(global::Condition.eConversationPlayCondition.played, Convert.ToInt32(sparxCondition.Value));
		case "character_at_or_above_meta_power":
			ServerConditionTests.Comparison.value = (float)Convert.ToInt32(sparxCondition.Value);
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.HigherThanOrEqualTo;
			return ConditionTests.EvaluateConditionMetaPower(ServerConditionTests._comparison);
		case "character_at_or_below_meta_power":
			ServerConditionTests.Comparison.value = (float)Convert.ToInt32(sparxCondition.Value);
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.LesserThanOrEqualTo;
			return ConditionTests.EvaluateConditionMetaPower(ServerConditionTests._comparison);
		case "quest_line_within_proc_duration":
			return ConditionTests.EvaluateConditionLineWithinProcDuration(sparxCondition.Value.ToString(), Convert.ToInt32(sparxCondition.Value2));
		case "primary_faction_is":
			return ConditionTests.EvaluateConditionPrimaryFaction(sparxCondition.Value);
		case "primary_faction_is_none":
			return ConditionTests.EvaluateConditionPrimaryFactionIsNone();
		case "opportunity_is_active":
			return ConditionTests.EvaluateConditionOpportunityActive(sparxCondition.Value);
		case "act_above":
			ServerConditionTests.Comparison.value = (float)Convert.ToInt32(sparxCondition.Value);
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.HigherThan;
			return ConditionTests.EvaluateConditionCharacterAct(ServerConditionTests._comparison);
		case "act_below":
			ServerConditionTests.Comparison.value = (float)Convert.ToInt32(sparxCondition.Value);
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.LesserThan;
			return ConditionTests.EvaluateConditionCharacterAct(ServerConditionTests._comparison);
		case "act_at":
			ServerConditionTests.Comparison.value = (float)Convert.ToInt32(sparxCondition.Value);
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.EqualTo;
			return ConditionTests.EvaluateConditionCharacterAct(ServerConditionTests._comparison);
		case "act_at_or_above":
			ServerConditionTests.Comparison.value = (float)Convert.ToInt32(sparxCondition.Value);
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.HigherThanOrEqualTo;
			return ConditionTests.EvaluateConditionCharacterAct(ServerConditionTests._comparison);
		case "act_at_or_below":
			ServerConditionTests.Comparison.value = (float)Convert.ToInt32(sparxCondition.Value);
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.LesserThanOrEqualTo;
			return ConditionTests.EvaluateConditionCharacterAct(ServerConditionTests._comparison);
		case "act_between":
			ServerConditionTests.Comparison.value = (float)Convert.ToInt32(sparxCondition.Value);
			ServerConditionTests.Comparison.value2 = (float)Convert.ToInt32(sparxCondition.Value2);
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.Between;
			return ConditionTests.EvaluateConditionCharacterAct(ServerConditionTests.Comparison);
		case "dungeon_level_above":
			ServerConditionTests.Comparison.value = (float)Convert.ToInt32(sparxCondition.Value);
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.HigherThan;
			return ConditionTests.EvaluateDungeonLevel(ServerConditionTests.Comparison);
		case "dungeon_level_at":
			ServerConditionTests.Comparison.value = (float)Convert.ToInt32(sparxCondition.Value);
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.EqualTo;
			return ConditionTests.EvaluateDungeonLevel(ServerConditionTests.Comparison);
		case "dungeon_level_at_or_above":
			ServerConditionTests.Comparison.value = (float)Convert.ToInt32(sparxCondition.Value);
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.HigherThanOrEqualTo;
			return ConditionTests.EvaluateDungeonLevel(ServerConditionTests.Comparison);
		case "dungeon_level_at_or_below":
			ServerConditionTests.Comparison.value = (float)Convert.ToInt32(sparxCondition.Value);
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.LesserThanOrEqualTo;
			return ConditionTests.EvaluateDungeonLevel(ServerConditionTests.Comparison);
		case "dungeon_level_below":
			ServerConditionTests.Comparison.value = (float)Convert.ToInt32(sparxCondition.Value);
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.LesserThan;
			return ConditionTests.EvaluateDungeonLevel(ServerConditionTests.Comparison);
		case "dungeon_level_between":
			ServerConditionTests.Comparison.value = (float)Convert.ToInt32(sparxCondition.Value);
			ServerConditionTests.Comparison.value2 = (float)Convert.ToInt32(sparxCondition.Value2);
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.Between;
			return ConditionTests.EvaluateDungeonLevel(ServerConditionTests.Comparison);
		case "spiritrealm_track_eligible":
			return ConditionTests.EvaluateConditionSpiritRealmTrackEligible(sparxCondition.Value);
		}
		return false;
	}

	// Token: 0x06002006 RID: 8198 RVA: 0x000CDDFC File Offset: 0x000CBFFC
	private static bool IsDateConditionMet(EB.Sparx.Condition sparxCondition)
	{
		string name = sparxCondition.Name;
		switch (name)
		{
		case "start":
			ServerConditionTests.Comparison.value = (float)Time.ToPosixTime(DateTime.Parse(sparxCondition.Value));
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.HigherThanOrEqualTo;
			return ConditionTests.EvaluateConditionDateTime(ServerConditionTests._comparison);
		case "end":
			ServerConditionTests.Comparison.value = (float)Time.ToPosixTime(DateTime.Parse(sparxCondition.Value));
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.LesserThanOrEqualTo;
			return ConditionTests.EvaluateConditionDateTime(ServerConditionTests._comparison);
		case "reoccur":
		{
			char[] separator = new char[]
			{
				';'
			};
			string[] array = sparxCondition.Value2.Split(separator);
			return ConditionTests.EvaluateConditionTimeReoccur(array[0], array[1], array[2], array[3]);
		}
		}
		return false;
	}

	// Token: 0x06002007 RID: 8199 RVA: 0x000CDF0C File Offset: 0x000CC10C
	private static bool IsSectorBattleConditionMet(EB.Sparx.Condition sparxCondition)
	{
		string name = sparxCondition.Name;
		switch (name)
		{
		case "sector_battle_is_active":
		{
			FusionSectorBattleInstance ongoingBattle = SectorMapHelper.GetOngoingBattle();
			return ongoingBattle != null && ongoingBattle.Status == eFusionSectorBattleInstanceStatus.Live && ongoingBattle.SectorBattleId == sparxCondition.Value;
		}
		case "any_battle_filling_readiness":
			return SectorMapHelper.DoesAnyBattleMatchPredicate((FusionSectorBattleInstance battle) => battle.Status == eFusionSectorBattleInstanceStatus.FillingReadiness);
		case "any_battle_preparing":
			return SectorMapHelper.DoesAnyBattleMatchPredicate((FusionSectorBattleInstance battle) => battle.Status == eFusionSectorBattleInstanceStatus.Preparation);
		case "any_battle_resolving":
			return SectorMapHelper.DoesAnyBattleMatchPredicate((FusionSectorBattleInstance battle) => battle.Status == eFusionSectorBattleInstanceStatus.Resolution);
		}
		return false;
	}

	// Token: 0x06002008 RID: 8200 RVA: 0x000CE034 File Offset: 0x000CC234
	private static bool IsStarSystemConditionMet(EB.Sparx.Condition sparxCondition)
	{
		FusionSectorRoot sectorRoot = SectorMapHelper.GetSectorRoot();
		if (sectorRoot == null)
		{
			return false;
		}
		FusionStarSystem fusionStarSystem = sectorRoot.StarSystemsById[sparxCondition.Value];
		if (sparxCondition.Name == "freedom_rating_between")
		{
			ServerConditionTests.MakeBetweenComparison(sparxCondition.Value2);
			return ServerConditionTests.Comparison.Evaluate(fusionStarSystem.FreedomRating);
		}
		ServerConditionTests.Comparison.value = (float)GameUtils.SafeCastInt32<string>(sparxCondition.Value2, -1);
		string name = sparxCondition.Name;
		switch (name)
		{
		case "freedom_rating_at":
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.EqualTo;
			return ServerConditionTests.Comparison.Evaluate(fusionStarSystem.FreedomRating);
		case "freedom_rating_below":
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.LesserThan;
			return ServerConditionTests.Comparison.Evaluate(fusionStarSystem.FreedomRating);
		case "freedom_rating_above":
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.HigherThan;
			return ServerConditionTests.Comparison.Evaluate(fusionStarSystem.FreedomRating);
		case "freedom_rating_at_or_above":
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.HigherThanOrEqualTo;
			return ServerConditionTests.Comparison.Evaluate(fusionStarSystem.FreedomRating);
		case "freedom_rating_at_or_below":
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.LesserThanOrEqualTo;
			return ServerConditionTests.Comparison.Evaluate(fusionStarSystem.FreedomRating);
		}
		return false;
	}

	// Token: 0x06002009 RID: 8201 RVA: 0x000CE1D4 File Offset: 0x000CC3D4
	private static void MakeBetweenComparison(string range)
	{
		string[] array = range.Split(new char[]
		{
			'-'
		});
		if (array.Length > 1)
		{
			ServerConditionTests.Comparison.value = (float)GameUtils.SafeCastInt32<string>(array[0], -1);
			ServerConditionTests.Comparison.value2 = (float)GameUtils.SafeCastInt32<string>(array[1], -1);
			ServerConditionTests.Comparison.comparisonType = ValueComparison.eComparisonType.Between;
		}
	}

	// Token: 0x0600200A RID: 8202 RVA: 0x000CE230 File Offset: 0x000CC430
	private void UpdateUserData(eResponseCode responseCode, FusionUserData userData)
	{
		this._data = userData;
	}

	// Token: 0x0600200B RID: 8203 RVA: 0x000CE23C File Offset: 0x000CC43C
	private void RegisterForGameCallbacks()
	{
		EventManager.instance.AddListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart), 0);
	}

	// Token: 0x04001873 RID: 6259
	private FusionUserData _data;

	// Token: 0x04001874 RID: 6260
	private static ServerConditionTests _instance;

	// Token: 0x04001875 RID: 6261
	private static HashSet<string> _checkedConditions;

	// Token: 0x04001876 RID: 6262
	private static ValueComparison _comparison;
}
