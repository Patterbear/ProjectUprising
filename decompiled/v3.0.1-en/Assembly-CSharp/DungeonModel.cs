using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020005AD RID: 1453
[TestWith("DungeonModelTests")]
[System.Serializable]
public class DungeonModel : BaseDataModel
{
	// Token: 0x170006AF RID: 1711
	// (get) Token: 0x06002EA0 RID: 11936 RVA: 0x0010D628 File Offset: 0x0010B828
	public string DebugFullName
	{
		get
		{
			return this.internalName;
		}
	}

	// Token: 0x170006B0 RID: 1712
	// (get) Token: 0x06002EA1 RID: 11937 RVA: 0x0010D630 File Offset: 0x0010B830
	public string DungeonAvailableTexturePath
	{
		get
		{
			if (this.dungeonAvailableRef != null)
			{
				return this.dungeonAvailableRef.fileName;
			}
			return string.Empty;
		}
	}

	// Token: 0x170006B1 RID: 1713
	// (get) Token: 0x06002EA2 RID: 11938 RVA: 0x0010D650 File Offset: 0x0010B850
	public string DungeonCompletedTexturePath
	{
		get
		{
			if (this.dungeonCompletedRef != null)
			{
				return this.dungeonCompletedRef.fileName;
			}
			return string.Empty;
		}
	}

	// Token: 0x170006B2 RID: 1714
	// (get) Token: 0x06002EA3 RID: 11939 RVA: 0x0010D670 File Offset: 0x0010B870
	public string BackgroundTexturePath
	{
		get
		{
			if (this.backgroundRef != null)
			{
				return this.backgroundRef.fileName;
			}
			return string.Empty;
		}
	}

	// Token: 0x170006B3 RID: 1715
	// (get) Token: 0x06002EA4 RID: 11940 RVA: 0x0010D690 File Offset: 0x0010B890
	public bool IsCompleted
	{
		get
		{
			CharacterRecord characterRecord = CharacterManager.Instance.CurrentCharacter;
			if (characterRecord == null)
			{
				characterRecord = CharacterManager.Instance.GetCharacterRecordPreview(CharacterManager.Instance.LatestCharacterId);
			}
			return characterRecord != null && (characterRecord.ProgressFlagsRecord.debugUnlockAllDungeons || characterRecord.GeneralRecord.completedDungeons.Contains(this.id));
		}
	}

	// Token: 0x170006B4 RID: 1716
	// (get) Token: 0x06002EA5 RID: 11941 RVA: 0x0010D6FC File Offset: 0x0010B8FC
	public bool IsUnlocked
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170006B5 RID: 1717
	// (get) Token: 0x06002EA6 RID: 11942 RVA: 0x0010D700 File Offset: 0x0010B900
	public bool IsQuestDungeon
	{
		get
		{
			return !string.IsNullOrEmpty(this.specificLevel);
		}
	}

	// Token: 0x06002EA7 RID: 11943 RVA: 0x0010D710 File Offset: 0x0010B910
	public override string GetName()
	{
		return this.internalName;
	}

	// Token: 0x06002EA8 RID: 11944 RVA: 0x0010D718 File Offset: 0x0010B918
	public string GetZoneName()
	{
		using (List<eZoneSet>.Enumerator enumerator = this.zoneSets.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				eZoneSet eZoneSet = enumerator.Current;
				return eZoneSet.ToString();
			}
		}
		return "Unknown";
	}

	// Token: 0x06002EA9 RID: 11945 RVA: 0x0010D790 File Offset: 0x0010B990
	public override void SetName(string newName)
	{
		if (this.internalName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.internalName = newName;
	}

	// Token: 0x06002EAA RID: 11946 RVA: 0x0010D7B0 File Offset: 0x0010B9B0
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06002EAB RID: 11947 RVA: 0x0010D7B8 File Offset: 0x0010B9B8
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x06002EAC RID: 11948 RVA: 0x0010D7D4 File Offset: 0x0010B9D4
	public static ArrayList GetMonsterSetsListSelectionsAsArrayList(DungeonModel.eMonsterSetsList setsRequired)
	{
		ArrayList arrayList = new ArrayList();
		foreach (object obj in Enum.GetValues(typeof(DungeonModel.eMonsterSetsList)))
		{
			DungeonModel.eMonsterSetsList eMonsterSetsList = (DungeonModel.eMonsterSetsList)((int)obj);
			if ((setsRequired & eMonsterSetsList) != (DungeonModel.eMonsterSetsList)0)
			{
				arrayList.Add(Convert.ToUInt32(eMonsterSetsList));
			}
		}
		return arrayList;
	}

	// Token: 0x06002EAD RID: 11949 RVA: 0x0010D86C File Offset: 0x0010BA6C
	public int GetCurrentStaminaCost()
	{
		float f = (float)this.staminaCost;
		return (int)Mathf.Floor(f);
	}

	// Token: 0x06002EAE RID: 11950 RVA: 0x0010D888 File Offset: 0x0010BA88
	public int GetDungeonLevelForParty(QuestLine line)
	{
		if (CharacterManager.Instance.CurrentCharacter == null)
		{
			return 1;
		}
		int num = CharacterManager.Instance.CurrentCharacter.GeneralRecord.level;
		if (Hub.Instance.GameManager != null && Hub.Instance.GameManager.Game != null && Hub.Instance.GameManager.Game.HostPlayer != null)
		{
			num = Dot.Integer("level", Hub.Instance.GameManager.Game.HostPlayer.Attributes, num);
		}
		if (line != null)
		{
			return Mathf.Clamp(num, line.DungeonMinLevel, line.DungeonMaxLevel);
		}
		return Mathf.Clamp(num, this.minLevel, this.maxLevel);
	}

	// Token: 0x06002EAF RID: 11951 RVA: 0x0010D950 File Offset: 0x0010BB50
	public int GetDungeonLevelForPartyWithTask(TaskBase task)
	{
		if (task != null)
		{
			return this.GetDungeonLevelForParty(task.Line);
		}
		return this.GetDungeonLevelForParty(null);
	}

	// Token: 0x06002EB0 RID: 11952 RVA: 0x0010D96C File Offset: 0x0010BB6C
	public string GetDungeonLengthKey()
	{
		if (this.length <= 3)
		{
			return "ID_DUNGEONLENGTH_SHORT";
		}
		if (this.length <= 4)
		{
			return "ID_DUNGEONLENGTH_MEDIUM";
		}
		return "ID_DUNGEONLENGTH_LONG";
	}

	// Token: 0x06002EB1 RID: 11953 RVA: 0x0010D998 File Offset: 0x0010BB98
	public float GetDungeonMetaPower(int level, int diff)
	{
		TaskBase taskBase;
		if (GameStateManager.Instance.State == eGameState.Dungeon)
		{
			taskBase = GameStateManager.Instance.GetGameState<GameStateDungeon>().GetCurrentTask();
		}
		else
		{
			taskBase = DungeonSetupManager.Instance.Task;
		}
		if (taskBase != null)
		{
			QuestDifficulty questDifficulty = taskBase.GetDifficulty(new QuestDifficulty.QuestDifficultyType?((QuestDifficulty.QuestDifficultyType)diff));
			if (questDifficulty != null)
			{
				int metapowerOverride = questDifficulty.MetapowerOverride;
				if (metapowerOverride > 0)
				{
					return (float)metapowerOverride;
				}
			}
		}
		float metapowerScale = GameStateManager.Instance.GetDungeonScalars(level).metapowerScale;
		float num = metapowerScale * GlobalBalanceData.Instance.dungeonMPMultiplier * (GlobalBalanceData.Instance.difficultyMonsterDamageScaling[diff] / 100f);
		float num2 = metapowerScale * GlobalBalanceData.Instance.dungeonMPMultiplier / (GlobalBalanceData.Instance.difficultyPlayerDamageScaling[diff] / 100f);
		return num + num2;
	}

	// Token: 0x06002EB2 RID: 11954 RVA: 0x0010DA60 File Offset: 0x0010BC60
	public float GetDungeonDifficultyRatio(int level, StatsComponent stats, int diff, int numPlayers)
	{
		int num = (int)this.GetDungeonMetaPower(level, diff);
		int currentMetaPower = stats.GetCurrentMetaPower(this.element, numPlayers);
		return (float)currentMetaPower / (float)num;
	}

	// Token: 0x06002EB3 RID: 11955 RVA: 0x0010DA8C File Offset: 0x0010BC8C
	public eDungeonCompletionPossibility GetDungeonCompletionPossibility(int level, StatsComponent stats, int diff, int numPlayer)
	{
		float dungeonDifficultyRatio = this.GetDungeonDifficultyRatio(level, stats, diff, numPlayer);
		if (dungeonDifficultyRatio < 1f)
		{
			return eDungeonCompletionPossibility.Impossible;
		}
		if (dungeonDifficultyRatio < 1.5f)
		{
			return eDungeonCompletionPossibility.AveragePossibility;
		}
		return eDungeonCompletionPossibility.GoodPossibility;
	}

	// Token: 0x06002EB4 RID: 11956 RVA: 0x0010DAC0 File Offset: 0x0010BCC0
	public override OrderedHashtable GetServerData()
	{
		OrderedHashtable serverData = base.GetServerData();
		ArrayList arrayList = new ArrayList();
		foreach (eZoneSet eZoneSet in this.zoneSets)
		{
			arrayList.Add((int)eZoneSet);
		}
		ArrayList arrayList2 = new ArrayList();
		foreach (string value in this.layouts)
		{
			arrayList2.Add(value);
		}
		ArrayList arrayList3 = new ArrayList();
		foreach (MonsterPackageModel monsterPackageModel in this.monsterPackages)
		{
			if (!(monsterPackageModel == null))
			{
				arrayList3.Add(monsterPackageModel.GetId());
			}
		}
		serverData["environments"] = arrayList;
		serverData["layouts"] = arrayList2;
		serverData["monsterPackages"] = arrayList3;
		serverData["element"] = this.element.ToElement();
		ArrayList arrayList4 = new ArrayList();
		if (this.questSpecificLootLists != null)
		{
			foreach (DungeonModel.QuestLootListPair questLootListPair in this.questSpecificLootLists)
			{
				if (questLootListPair.IsValid)
				{
					arrayList4.Add(questLootListPair.ToHashtable());
				}
			}
		}
		serverData["questLoot"] = arrayList4;
		if (this.itemLootList == 0)
		{
			throw new Exception("An item loot list on " + this.DebugFullName + " is invalid");
		}
		serverData["itemLootList"] = this.itemLootList;
		if (this.bossItemLootList != 0)
		{
			serverData["bossItemLootList"] = this.bossItemLootList;
			return serverData;
		}
		throw new Exception("A boss item loot list on " + this.DebugFullName + " is invalid");
	}

	// Token: 0x04003727 RID: 14119
	public static string[] AllowedVariables = new string[]
	{
		"Level"
	};

	// Token: 0x04003728 RID: 14120
	[ServerData]
	[Parameter("Internal Name", "Basics")]
	public string internalName = string.Empty;

	// Token: 0x04003729 RID: 14121
	[Parameter("Display Name", "Basics")]
	[Localized(false)]
	public string displayName = string.Empty;

	// Token: 0x0400372A RID: 14122
	[ServerData]
	[Parameter("BI Nickname", "Basics")]
	public string biNickname;

	// Token: 0x0400372B RID: 14123
	[Localized(false)]
	[Parameter("Description", "Basics")]
	public string description;

	// Token: 0x0400372C RID: 14124
	[Parameter("Element", "Basics")]
	public eDamageType element;

	// Token: 0x0400372D RID: 14125
	[Parameter("Lighting", "Basics")]
	public eLightingProfileType lightingProfile = eLightingProfileType.Neutral;

	// Token: 0x0400372E RID: 14126
	[Parameter("Is Tutorial", "Basics")]
	public bool isTutorial;

	// Token: 0x0400372F RID: 14127
	[Parameter("Length", "Basics")]
	public int length = 1;

	// Token: 0x04003730 RID: 14128
	[ServerData]
	[Parameter("Stamina Cost", "Basics")]
	public int staminaCost;

	// Token: 0x04003731 RID: 14129
	[Parameter("Min Level", "Basics")]
	[ServerData]
	public int minLevel = 1;

	// Token: 0x04003732 RID: 14130
	[ServerData]
	[Parameter("Max Level", "Basics")]
	public int maxLevel = 99;

	// Token: 0x04003733 RID: 14131
	[Parameter("Difficulty", "Basics")]
	[ServerData]
	public eDungeonDifficulty difficulty;

	// Token: 0x04003734 RID: 14132
	[Parameter("Max Characters", "Basics")]
	[ServerData]
	public int maxCharacters = 1;

	// Token: 0x04003735 RID: 14133
	[Parameter("Is Safe Zone", "Basics")]
	public bool isSafeZone;

	// Token: 0x04003736 RID: 14134
	[Parameter("Skip Success Window", "Basics")]
	public bool skipSuccessWindow;

	// Token: 0x04003737 RID: 14135
	[Parameter("Is Spirit Realm", "Basics")]
	public bool isSpiritRealm;

	// Token: 0x04003738 RID: 14136
	[Parameter("Skip Spirits Intro", "Basics")]
	public bool skipSpiritsIntro;

	// Token: 0x04003739 RID: 14137
	[Parameter("Tut Complete At End", "Basics")]
	public bool userTutorialStatTrackingCompletionStep;

	// Token: 0x0400373A RID: 14138
	[Parameter("Quest Prereq", "Basics")]
	public QuestPrerequisite questPrereq = new QuestPrerequisite();

	// Token: 0x0400373B RID: 14139
	[Parameter("On Complete Quest Event", "Basics")]
	public string exitQuestVolumeEvent = "QuestTrigger_DungeonComplete";

	// Token: 0x0400373C RID: 14140
	[Parameter("Loading Screen Transition", "Basics")]
	public eTransitionType loadingScreenTransition = eTransitionType.Wipe;

	// Token: 0x0400373D RID: 14141
	[Parameter("Act", "Basics")]
	public eGameAct act;

	// Token: 0x0400373E RID: 14142
	[Parameter("Realm", "Basics")]
	public eRealm realm;

	// Token: 0x0400373F RID: 14143
	[Parameter("Tutorial", "Basics")]
	public bool tutorial;

	// Token: 0x04003740 RID: 14144
	[ServerData]
	[Parameter("Debug Level", "Debug")]
	public string specificLevel;

	// Token: 0x04003741 RID: 14145
	[ServerData]
	[Parameter("Min iLvl Delta", "Level Loot")]
	public int minItemLevelDelta;

	// Token: 0x04003742 RID: 14146
	[Parameter("Max iLvl Delta", "Level Loot")]
	[ServerData]
	public int maxItemLevelDelta;

	// Token: 0x04003743 RID: 14147
	[Parameter("Min Gold", "Level Loot")]
	[ServerData]
	public GenericFormulaValueModel minGoldFormula;

	// Token: 0x04003744 RID: 14148
	[ServerData]
	[Parameter("Max Gold", "Level Loot")]
	public GenericFormulaValueModel maxGoldFormula;

	// Token: 0x04003745 RID: 14149
	[Parameter("Min Items", "Level Loot")]
	[ServerData]
	public int minItems;

	// Token: 0x04003746 RID: 14150
	[ServerData]
	[Parameter("Max Items", "Level Loot")]
	public int maxItems;

	// Token: 0x04003747 RID: 14151
	[ServerData]
	[Parameter("Min Items Formula", "Level Loot")]
	public GenericFormulaValueModel minItemsFormula;

	// Token: 0x04003748 RID: 14152
	[ServerData]
	[Parameter("Max Items Formula", "Level Loot")]
	public GenericFormulaValueModel maxItemsFormula;

	// Token: 0x04003749 RID: 14153
	[Parameter("Min Spirits", "Level Loot")]
	[ServerData]
	public int minSpirits;

	// Token: 0x0400374A RID: 14154
	[ServerData]
	[Parameter("Max Spirits", "Level Loot")]
	public int maxSpirits;

	// Token: 0x0400374B RID: 14155
	[ServerData]
	[Parameter("Min XP", "Level Loot")]
	public GenericFormulaValueModel minXPFormula;

	// Token: 0x0400374C RID: 14156
	[Parameter("Max XP", "Level Loot")]
	[ServerData]
	public GenericFormulaValueModel maxXPFormula;

	// Token: 0x0400374D RID: 14157
	[Parameter("Min Guild XP", "Level Loot")]
	[ServerData]
	public GenericFormulaValueModel minGuildXPFormula;

	// Token: 0x0400374E RID: 14158
	[ServerData]
	[Parameter("Max Guild XP", "Level Loot")]
	public GenericFormulaValueModel maxGuildXPFormula;

	// Token: 0x0400374F RID: 14159
	[DataModel(typeof(LootListModel), "Item Loot List", false)]
	public int itemLootList;

	// Token: 0x04003750 RID: 14160
	[ServerData]
	[Parameter("Min Gold", "Boss Loot")]
	public GenericFormulaValueModel bossMinGoldFormula;

	// Token: 0x04003751 RID: 14161
	[ServerData]
	[Parameter("Max Gold", "Boss Loot")]
	public GenericFormulaValueModel bossMaxGoldFormula;

	// Token: 0x04003752 RID: 14162
	[Parameter("Min Items", "Boss Loot")]
	[ServerData]
	public int bossMinItems;

	// Token: 0x04003753 RID: 14163
	[Parameter("Max Items", "Boss Loot")]
	[ServerData]
	public int bossMaxItems;

	// Token: 0x04003754 RID: 14164
	[ServerData]
	[Parameter("Min Boss Items Formula", "Level Loot")]
	public GenericFormulaValueModel minBossItemsFormula;

	// Token: 0x04003755 RID: 14165
	[ServerData]
	[Parameter("Max Boss Items Formula", "Level Loot")]
	public GenericFormulaValueModel maxBossItemsFormula;

	// Token: 0x04003756 RID: 14166
	[Parameter("Min Spirits", "Boss Loot")]
	[ServerData]
	public int bossMinSpirits;

	// Token: 0x04003757 RID: 14167
	[ServerData]
	[Parameter("Max Spirits", "Boss Loot")]
	public int bossMaxSpirits;

	// Token: 0x04003758 RID: 14168
	[DataModel(typeof(LootListModel), "Boss Item Loot List", false)]
	public int bossItemLootList;

	// Token: 0x04003759 RID: 14169
	[Parameter("Quest Loot Lists", "Quest Loot")]
	[CSV(5)]
	public List<DungeonModel.QuestLootListPair> questSpecificLootLists;

	// Token: 0x0400375A RID: 14170
	[Parameter("Health Orb Multiplier", "Multipliers")]
	public float healthOrbMultiplier = 1f;

	// Token: 0x0400375B RID: 14171
	[Parameter("Mana Orb Multiplier", "Multipliers")]
	public float manaOrbMultiplier = 1f;

	// Token: 0x0400375C RID: 14172
	[CSV(20)]
	public List<string> layouts;

	// Token: 0x0400375D RID: 14173
	[CSV(5)]
	public List<eZoneSet> zoneSets;

	// Token: 0x0400375E RID: 14174
	[CSV(10)]
	public List<MonsterPackageModel> monsterPackages;

	// Token: 0x0400375F RID: 14175
	public ResourcesReference dungeonAvailableRef;

	// Token: 0x04003760 RID: 14176
	public ResourcesReference dungeonCompletedRef;

	// Token: 0x04003761 RID: 14177
	public ResourcesReference backgroundRef;

	// Token: 0x04003762 RID: 14178
	[CSV(5)]
	public List<int> conversationTriggers;

	// Token: 0x04003763 RID: 14179
	public int debugZoneTesterDungeonID;

	// Token: 0x04003764 RID: 14180
	public string debugQuestID;

	// Token: 0x04003765 RID: 14181
	public bool isCustomSkirtMode;

	// Token: 0x04003766 RID: 14182
	public bool useEnvTypeSkirt;

	// Token: 0x04003767 RID: 14183
	[ServerData]
	public int id;

	// Token: 0x020005AE RID: 1454
	[System.Serializable]
	public class QuestLootListPair
	{
		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06002EB6 RID: 11958 RVA: 0x0010DD78 File Offset: 0x0010BF78
		public bool IsValid
		{
			get
			{
				return this.quest != null && this.lootList != null;
			}
		}

		// Token: 0x06002EB7 RID: 11959 RVA: 0x0010DDA8 File Offset: 0x0010BFA8
		public Hashtable ToHashtable()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["questId"] = this.quest.GetId();
			hashtable["lootList"] = this.lootList.GetId();
			return hashtable;
		}

		// Token: 0x04003768 RID: 14184
		public QuestModel quest;

		// Token: 0x04003769 RID: 14185
		public LootListModel lootList;
	}

	// Token: 0x020005AF RID: 1455
	[Flags]
	public enum eMonsterSetsList
	{
		// Token: 0x0400376B RID: 14187
		MonsterSetsA = 1,
		// Token: 0x0400376C RID: 14188
		MonsterSetsB = 2
	}
}
