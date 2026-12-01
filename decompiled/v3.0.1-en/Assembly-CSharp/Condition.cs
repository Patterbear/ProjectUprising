using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000382 RID: 898
[System.Serializable]
public class Condition
{
	// Token: 0x06001F97 RID: 8087 RVA: 0x000CB0F4 File Offset: 0x000C92F4
	public void SetEventConditionSatisfied()
	{
		if (this.conditionType == eLoadingCondition.EventOccurence)
		{
			this.timeOfEventConditionSatisfied = UnityEngine.Time.frameCount;
		}
	}

	// Token: 0x06001F98 RID: 8088 RVA: 0x000CB110 File Offset: 0x000C9310
	public bool EvaluateCondition()
	{
		return this.not ^ this.EvaluateConditionInternal();
	}

	// Token: 0x06001F99 RID: 8089 RVA: 0x000CB120 File Offset: 0x000C9320
	private bool EvaluateConditionInternal()
	{
		switch (this.conditionType)
		{
		case eLoadingCondition.GameState:
			return ConditionTests.EvaluateConditionGameState(this.sceneType);
		case eLoadingCondition.ZoneSet:
			return ConditionTests.EvaluateConditionZoneSet(this.zoneSet);
		case eLoadingCondition.QuestComplete:
			return ConditionTests.EvaluateConditionQuestComplete(this.questGUID, this.objectiveID);
		case eLoadingCondition.QuestCurrent:
			return ConditionTests.EvaluateConditionQuestCurrent(this.questGUID, this.objectiveID);
		case eLoadingCondition.Dungeon:
			return ConditionTests.EvaluateConditionDungeon(this.dungeonID);
		case eLoadingCondition.ScreenRatio:
			return ConditionTests.EvaluateConditionScreenRatio(this.comparison);
		case eLoadingCondition.CharacterClass:
			return ConditionTests.EvaluateConditionCharacterClass(this.charClass);
		case eLoadingCondition.SpiritRealmDungeon:
			return ConditionTests.EvaluateConditionSpiritRealmDungeon();
		case eLoadingCondition.DungeonElement:
			return ConditionTests.EvaluateConditionDungeonElement(this.element);
		case eLoadingCondition.CharacterLevel:
			return ConditionTests.EvaluateConditionCharacterLevel(this.comparison);
		case eLoadingCondition.DungeonCompleted:
			return ConditionTests.EvaluateConditionDungeonCompleted(this.dungeonID);
		case eLoadingCondition.HasSpirit:
			return ConditionTests.EvaluateConditionHasSpirit(this.spiritID);
		case eLoadingCondition.Tickets:
			return ConditionTests.EvaluateConditionTickets(this.comparison);
		case eLoadingCondition.Friends:
			return ConditionTests.EvaluateConditionFriends(this.comparison);
		case eLoadingCondition.Conversation:
			return ConditionTests.EvaluateConditionConversation(this.conversationPlayCondition, this.conversationID);
		case eLoadingCondition.EventOccurence:
			return this.HasEventTriggerJustOccured();
		case eLoadingCondition.FactionLevel:
			return ConditionTests.EvaluateConditionFactionLevel();
		case eLoadingCondition.StoryQuestLineComplete:
			return ConditionTests.EvaluateConditionStoryQuestLineComplete(this.storyQuestLineId);
		case eLoadingCondition.StoryTaskComplete:
			return ConditionTests.EvaluateConditionStoryTaskComplete(this.storyTaskId);
		case eLoadingCondition.HasGear:
			return ConditionTests.EvaluateConditionHasGear(this.ID);
		case eLoadingCondition.CanEvo:
			return ConditionTests.EvaluateConditionCanEvo(this.ID);
		case eLoadingCondition.CanPowerUp:
			return ConditionTests.EvaluateConditionCanPowerUp(this.ID, this.spiritID);
		case eLoadingCondition.AudioSocialRegion:
			return ConditionTests.EvaluateConditionAudioSocialRegion(this.audioSocialRegion);
		case eLoadingCondition.IsItemEquipped:
			return ConditionTests.EvaluateConditionItemEquipped(this.ID);
		case eLoadingCondition.PartySize:
			return ConditionTests.EvaluateConditionPartySize(this.comparison);
		case eLoadingCondition.IsFlagCompleted:
			return ConditionTests.EvaluateConditionFlagCompleted(this.ID);
		case eLoadingCondition.CharactersInDungeonCount:
			return ConditionTests.EvaluateConditionCharactersInDungeonCount(this.comparison);
		case eLoadingCondition.StoryActNumber:
			return ConditionTests.EvaluateConditionStoryActNumber(this.comparison);
		case eLoadingCondition.PrimaryFaction:
			return ConditionTests.EvaluateConditionPreferredFaction(this.faction);
		case eLoadingCondition.DungeonLevel:
			return ConditionTests.EvaluateDungeonLevel(this.comparison);
		case eLoadingCondition.StoryTaskActive:
			return ConditionTests.EvaluateConditionStoryTaskActive(this.storyTaskId);
		case eLoadingCondition.StoryQuestLineActive:
			return ConditionTests.EvaluateConditionStoryQuestLineActive(this.storyQuestLineId);
		case eLoadingCondition.HasAbility:
			return ConditionTests.EvaluateHasAbility(this.abilityID);
		}
		return true;
	}

	// Token: 0x06001F9A RID: 8090 RVA: 0x000CB35C File Offset: 0x000C955C
	private bool HasEventTriggerJustOccured()
	{
		return this.timeOfEventConditionSatisfied != -1 && Mathf.Max(new int[]
		{
			UnityEngine.Time.frameCount - this.timeOfEventConditionSatisfied
		}) <= 1;
	}

	// Token: 0x06001F9B RID: 8091 RVA: 0x000CB390 File Offset: 0x000C9590
	public OrderedHashtable GetAsServerData()
	{
		OrderedHashtable orderedHashtable = new OrderedHashtable();
		orderedHashtable["conditionType"] = this.conditionType.ToString();
		orderedHashtable["comparisonType"] = this.comparison.comparisonType.ToString();
		orderedHashtable["not"] = this.not;
		eLoadingCondition eLoadingCondition = this.conditionType;
		if (eLoadingCondition != eLoadingCondition.PrimaryFaction)
		{
			orderedHashtable["value1"] = this.comparison.value;
			orderedHashtable["value2"] = this.comparison.value2;
		}
		else
		{
			orderedHashtable["value1"] = this.faction.ToServerString();
		}
		return orderedHashtable;
	}

	// Token: 0x06001F9C RID: 8092 RVA: 0x000CB460 File Offset: 0x000C9660
	public override string ToString()
	{
		eLoadingCondition eLoadingCondition = this.conditionType;
		string text;
		if (eLoadingCondition != eLoadingCondition.PrimaryFaction)
		{
			text = string.Format("{0}{1}", this.comparison.value, (this.comparison.comparisonType != ValueComparison.eComparisonType.Between) ? string.Empty : (" and " + this.comparison.value2));
		}
		else
		{
			text = this.faction.ToServerString();
		}
		return string.Format("[{0} is{1} {2} {3}]", new object[]
		{
			this.conditionType.ToString(),
			(!this.not) ? string.Empty : " not",
			this.comparison.comparisonType.ToString(),
			text
		});
	}

	// Token: 0x06001F9D RID: 8093 RVA: 0x000CB54C File Offset: 0x000C974C
	public static Condition CreateFrom(Hashtable serverData)
	{
		string text = Dot.String("name", serverData, null);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		string text2 = Dot.String("value", serverData, null);
		string text3 = Dot.String("value2", serverData, null);
		Condition condition = new Condition();
		condition.comparison = new ValueComparison();
		if (!string.IsNullOrEmpty(text2))
		{
			float.TryParse(text2, out condition.comparison.value);
		}
		if (!string.IsNullOrEmpty(text3))
		{
			float.TryParse(text3, out condition.comparison.value2);
		}
		string text4 = text;
		switch (text4)
		{
		case "dungeon_level_at":
			condition.conditionType = eLoadingCondition.DungeonLevel;
			condition.comparison.comparisonType = ValueComparison.eComparisonType.EqualTo;
			break;
		case "dungeon_level_below":
			condition.conditionType = eLoadingCondition.DungeonLevel;
			condition.comparison.comparisonType = ValueComparison.eComparisonType.LesserThan;
			break;
		case "dungeon_level_at_or_below":
			condition.conditionType = eLoadingCondition.DungeonLevel;
			condition.comparison.comparisonType = ValueComparison.eComparisonType.LesserThanOrEqualTo;
			break;
		case "dungeon_level_above":
			condition.conditionType = eLoadingCondition.DungeonLevel;
			condition.comparison.comparisonType = ValueComparison.eComparisonType.HigherThan;
			break;
		case "dungeon_level_at_or_above":
			condition.conditionType = eLoadingCondition.DungeonLevel;
			condition.comparison.comparisonType = ValueComparison.eComparisonType.HigherThanOrEqualTo;
			break;
		case "dungeon_level_between":
			condition.conditionType = eLoadingCondition.DungeonLevel;
			condition.comparison.comparisonType = ValueComparison.eComparisonType.Between;
			break;
		case "character_at_level":
			condition.conditionType = eLoadingCondition.CharacterLevel;
			condition.comparison.comparisonType = ValueComparison.eComparisonType.EqualTo;
			break;
		case "character_below_level":
			condition.conditionType = eLoadingCondition.CharacterLevel;
			condition.comparison.comparisonType = ValueComparison.eComparisonType.LesserThan;
			break;
		case "character_at_or_below_level":
			condition.conditionType = eLoadingCondition.CharacterLevel;
			condition.comparison.comparisonType = ValueComparison.eComparisonType.LesserThanOrEqualTo;
			break;
		case "character_above_level":
			condition.conditionType = eLoadingCondition.CharacterLevel;
			condition.comparison.comparisonType = ValueComparison.eComparisonType.HigherThan;
			break;
		case "character_at_or_above_level":
			condition.conditionType = eLoadingCondition.CharacterLevel;
			condition.comparison.comparisonType = ValueComparison.eComparisonType.HigherThanOrEqualTo;
			break;
		case "character_level_between":
			condition.conditionType = eLoadingCondition.CharacterLevel;
			condition.comparison.comparisonType = ValueComparison.eComparisonType.Between;
			break;
		case "act_at":
			condition.conditionType = eLoadingCondition.StoryActNumber;
			condition.comparison.comparisonType = ValueComparison.eComparisonType.EqualTo;
			break;
		case "act_below":
			condition.conditionType = eLoadingCondition.StoryActNumber;
			condition.comparison.comparisonType = ValueComparison.eComparisonType.LesserThan;
			break;
		case "act_at_or_below":
			condition.conditionType = eLoadingCondition.StoryActNumber;
			condition.comparison.comparisonType = ValueComparison.eComparisonType.LesserThanOrEqualTo;
			break;
		case "act_above":
			condition.conditionType = eLoadingCondition.StoryActNumber;
			condition.comparison.comparisonType = ValueComparison.eComparisonType.HigherThan;
			break;
		case "act_at_or_above":
			condition.conditionType = eLoadingCondition.StoryActNumber;
			condition.comparison.comparisonType = ValueComparison.eComparisonType.HigherThanOrEqualTo;
			break;
		case "act_between":
			condition.conditionType = eLoadingCondition.StoryActNumber;
			condition.comparison.comparisonType = ValueComparison.eComparisonType.Between;
			break;
		case "primary_faction_is":
			condition.conditionType = eLoadingCondition.PrimaryFaction;
			SWATSpecificFactionExtensions.TryParseFaction(text2, out condition.faction);
			break;
		}
		return condition;
	}

	// Token: 0x04001845 RID: 6213
	private const int ConditionHasNeverBeenSatisfied = -1;

	// Token: 0x04001846 RID: 6214
	public bool not;

	// Token: 0x04001847 RID: 6215
	public eLoadingCondition conditionType;

	// Token: 0x04001848 RID: 6216
	public eSceneType sceneType;

	// Token: 0x04001849 RID: 6217
	public eZoneSet zoneSet;

	// Token: 0x0400184A RID: 6218
	public eAudioSocialRegion audioSocialRegion;

	// Token: 0x0400184B RID: 6219
	public eClass charClass;

	// Token: 0x0400184C RID: 6220
	public eFaction faction;

	// Token: 0x0400184D RID: 6221
	public int characterID;

	// Token: 0x0400184E RID: 6222
	public string questGUID;

	// Token: 0x0400184F RID: 6223
	public int objectiveID = -1;

	// Token: 0x04001850 RID: 6224
	public int abilityID;

	// Token: 0x04001851 RID: 6225
	public int dungeonID;

	// Token: 0x04001852 RID: 6226
	public ValueComparison comparison;

	// Token: 0x04001853 RID: 6227
	public int spiritID;

	// Token: 0x04001854 RID: 6228
	public string storyQuestLineId;

	// Token: 0x04001855 RID: 6229
	public string storyTaskId;

	// Token: 0x04001856 RID: 6230
	public eDamageType element;

	// Token: 0x04001857 RID: 6231
	public int ID;

	// Token: 0x04001858 RID: 6232
	public int conversationID;

	// Token: 0x04001859 RID: 6233
	public Condition.eConversationPlayCondition conversationPlayCondition;

	// Token: 0x0400185A RID: 6234
	public Condition.eConditionEventTypeFired conditionEventTypeFired;

	// Token: 0x0400185B RID: 6235
	public string gameEventFired;

	// Token: 0x0400185C RID: 6236
	public int zone;

	// Token: 0x0400185D RID: 6237
	private int timeOfEventConditionSatisfied = -1;

	// Token: 0x02000383 RID: 899
	public enum eConversationPlayCondition
	{
		// Token: 0x04001860 RID: 6240
		played,
		// Token: 0x04001861 RID: 6241
		playedToday
	}

	// Token: 0x02000384 RID: 900
	public enum eConditionEventTypeFired
	{
		// Token: 0x04001863 RID: 6243
		dungeonZoneEnter,
		// Token: 0x04001864 RID: 6244
		dungeonZoneMonstersDead
	}
}
