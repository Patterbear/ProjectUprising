using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020005EE RID: 1518
public class CharacterRecordEntryProgressFlags : ICharacterRecordEntry
{
	// Token: 0x170006F3 RID: 1779
	// (get) Token: 0x06003030 RID: 12336 RVA: 0x00114890 File Offset: 0x00112A90
	public OverworldRegionModel OverworldRegion
	{
		get
		{
			return OverworldRegionCatalog.Instance.GetModel(this.overworldRegionID);
		}
	}

	// Token: 0x170006F4 RID: 1780
	// (get) Token: 0x06003031 RID: 12337 RVA: 0x001148A4 File Offset: 0x00112AA4
	// (set) Token: 0x06003032 RID: 12338 RVA: 0x001148AC File Offset: 0x00112AAC
	public bool IsFirstCreated { get; set; }

	// Token: 0x170006F5 RID: 1781
	// (get) Token: 0x06003033 RID: 12339 RVA: 0x001148B8 File Offset: 0x00112AB8
	public bool IsDirty
	{
		get
		{
			int hashCode = JSON.Stringify(CharacterRecord.GetRecordHashtable(this)).GetHashCode();
			return hashCode != this._lastRecordHash;
		}
	}

	// Token: 0x06003034 RID: 12340 RVA: 0x001148E4 File Offset: 0x00112AE4
	public void Initialize()
	{
		this.abilityUsedFlags = new Dictionary<int, bool>();
		eSlotNumber[] array = (eSlotNumber[])Enum.GetValues(typeof(eSlotNumber));
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != eSlotNumber.Mobility && array[i] != eSlotNumber.None)
			{
				this.abilityUsedFlags[(int)array[i]] = false;
			}
		}
		this.hasShownTiers = new Dictionary<int, bool>();
		for (int j = 1; j < GameConstants.TierMax; j++)
		{
			this.hasShownTiers[j] = false;
		}
		this.abilitySlotsOpenedFlags = new bool[Enum.GetNames(typeof(eSlotNumber)).Length];
		for (int k = 0; k < this.abilitySlotsOpenedFlags.Length; k++)
		{
			this.abilitySlotsOpenedFlags[k] = false;
		}
		this.abilitySlotsFilledFlags = new bool[Enum.GetNames(typeof(eSlotNumber)).Length];
		for (int l = 0; l < this.abilitySlotsFilledFlags.Length; l++)
		{
			this.abilitySlotsFilledFlags[l] = false;
		}
		this.abilitySlotsOpenedFlags[2] = true;
		this.unlockedDungeonIDList = new List<int>();
		this.staticPOIsDiscovered = new Dictionary<int, ArrayList>();
		this.waypointsDiscovered = new Dictionary<int, ArrayList>();
		this.waypointsUsed = new Dictionary<int, ArrayList>();
		this.seenSpiritRealmLines = new Dictionary<string, int>();
		this.seenQuestGreetings = new HashSet<string>();
		this.newQuests = new HashSet<string>();
		this.seenInfluenceBuffs = new HashSet<string>();
		this.seenPrimaryFactions = new HashSet<eFaction>();
		this.hardCurrencySpent = 0;
		this._previousLoginTime = 0;
	}

	// Token: 0x06003035 RID: 12341 RVA: 0x00114A70 File Offset: 0x00112C70
	public void ChangeOverworldRegion(OverworldRegionModel newOverworldRegion)
	{
		this.overworldRegionID = ((!(null != newOverworldRegion)) ? -1 : newOverworldRegion.GetId());
	}

	// Token: 0x06003036 RID: 12342 RVA: 0x00114A90 File Offset: 0x00112C90
	public void PrepareData()
	{
		if (!this.hasCompletedFTE && GlobalUIData.Instance.IsFirstLevelFinished())
		{
			this.hasCompletedFTE = true;
			this.fteCompletionTimestamp = EB.Time.Now;
		}
	}

	// Token: 0x06003037 RID: 12343 RVA: 0x00114ACC File Offset: 0x00112CCC
	public void SaveUniqueData(Hashtable record)
	{
		record["adminFlags"] = this.adminFlags;
		record["abilityUsedFlags"] = new Hashtable(this.abilityUsedFlags);
		record["hasShownTiers"] = new Hashtable(this.hasShownTiers);
		record["hardCurrencySpent"] = this.hardCurrencySpent;
		record["abilitySlotsOpenedFlags"] = new ArrayList(this.abilitySlotsOpenedFlags);
		record["abilitySlotsFilledFlags"] = new ArrayList(this.abilitySlotsOpenedFlags);
		record["unlockedDungeonIDList"] = new ArrayList(this.unlockedDungeonIDList);
		record["overworldRegion"] = this.overworldRegionID;
		record["staticPOIsDiscovered"] = new Hashtable(this.staticPOIsDiscovered);
		record["waypointsDiscovered"] = new Hashtable(this.waypointsDiscovered);
		record["waypointsUsed"] = new Hashtable(this.waypointsUsed);
		record["seenSpiritRealmLines"] = new Hashtable(this.seenSpiritRealmLines);
		record["seenGreetings"] = new Hashtable
		{
			{
				"quests",
				new ArrayList(this.seenQuestGreetings.ToArray<string>())
			}
		};
		record["newQuests"] = new ArrayList(this.newQuests.ToArray<string>());
		record["previousLoginTime"] = this._previousLoginTime;
		record["currentLoginTime"] = this._currentLoginTime;
		record["hasCheckedRank"] = this.hasCheckedRank;
		record["factionRankTimestamps"] = this.lastMonthFactionRankUpdateTimestamp;
		record["factionRankTimestampsDay"] = this.lastDayFactionRankUpdateTimestamp;
		record["areDailyRanksProcessed"] = this.areDailyRanksProcessed;
		record["areMonthlyRanksProcessed"] = this.areMonthlyRanksProcessed;
		record["hasCompletedFTE"] = this.hasCompletedFTE;
		record["fteCompletionTimestamp"] = this.fteCompletionTimestamp;
		record["seenInfluenceBuffs"] = new ArrayList(this.seenInfluenceBuffs.ToArray<string>());
		record["seenPrimaryFactions"] = new ArrayList(this.seenPrimaryFactions.ToArray<eFaction>());
		record["lastSectorBattleWhereReadinessConverted"] = this.lastSectorBattleWhereReadinessConverted;
	}

	// Token: 0x06003038 RID: 12344 RVA: 0x00114D34 File Offset: 0x00112F34
	public void LoadAbilityData(Hashtable record)
	{
		Hashtable hashtable = Dot.Object("abilityUsedFlags", record, new Hashtable());
		foreach (object obj in hashtable)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
			int key = 0;
			if (Serialization.Deserialize<int>(dictionaryEntry.Key, ref key))
			{
				this.abilityUsedFlags[key] = Dot.Bool(dictionaryEntry.Key.ToString(), hashtable, false);
			}
		}
		ArrayList arrayList = Dot.Array("abilitySlotsOpenedFlags", record, new ArrayList());
		for (int i = 0; i < arrayList.Count; i++)
		{
			this.abilitySlotsOpenedFlags[i] = (bool)arrayList[i];
		}
		ArrayList arrayList2 = Dot.Array("abilitySlotsFilledFlags", record, new ArrayList());
		for (int j = 0; j < arrayList2.Count; j++)
		{
			this.abilitySlotsFilledFlags[j] = (bool)arrayList2[j];
		}
	}

	// Token: 0x06003039 RID: 12345 RVA: 0x00114E6C File Offset: 0x0011306C
	public void LoadOverworldData(Hashtable record)
	{
		Hashtable hashtable = Dot.Object("hasShownTiers", record, new Hashtable());
		foreach (object obj in hashtable)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
			int key = 0;
			if (Serialization.Deserialize<int>(dictionaryEntry.Key, ref key))
			{
				this.hasShownTiers[key] = Dot.Bool(dictionaryEntry.Key.ToString(), hashtable, false);
			}
		}
		ArrayList arrayList = Dot.Array("unlockedDungeonIDList", record, new ArrayList());
		for (int i = 0; i < arrayList.Count; i++)
		{
			int item = 0;
			if (Serialization.Deserialize<int>(arrayList[i], ref item) && !this.unlockedDungeonIDList.Contains(item))
			{
				this.unlockedDungeonIDList.Add(item);
			}
		}
		this.overworldRegionID = Dot.Integer("overworldRegion", record, -1);
		Hashtable hashtable2 = Dot.Object("staticPOIsDiscovered", record, new Hashtable());
		foreach (object obj2 in hashtable2)
		{
			DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
			int key2 = 0;
			if (Serialization.Deserialize<int>(dictionaryEntry2.Key, ref key2))
			{
				this.staticPOIsDiscovered[key2] = new ArrayList();
				ArrayList arrayList2 = Dot.Array(dictionaryEntry2.Key as string, hashtable2, new ArrayList());
				foreach (object value in arrayList2)
				{
					this.staticPOIsDiscovered[key2].Add(Convert.ToInt32(value));
				}
			}
		}
		Hashtable hashtable3 = Dot.Object("waypointsDiscovered", record, new Hashtable());
		foreach (object obj3 in hashtable3)
		{
			DictionaryEntry dictionaryEntry3 = (DictionaryEntry)obj3;
			int key3 = 0;
			if (Serialization.Deserialize<int>(dictionaryEntry3.Key, ref key3))
			{
				this.waypointsDiscovered[key3] = new ArrayList();
				ArrayList arrayList3 = Dot.Array(dictionaryEntry3.Key as string, hashtable3, new ArrayList());
				foreach (object value2 in arrayList3)
				{
					this.waypointsDiscovered[key3].Add(Convert.ToInt32(value2));
				}
			}
		}
		Hashtable hashtable4 = Dot.Object("waypointsUsed", record, new Hashtable());
		foreach (object obj4 in hashtable4)
		{
			DictionaryEntry dictionaryEntry4 = (DictionaryEntry)obj4;
			int key4 = 0;
			if (Serialization.Deserialize<int>(dictionaryEntry4.Key, ref key4))
			{
				this.waypointsUsed[key4] = new ArrayList();
				ArrayList arrayList4 = Dot.Array(dictionaryEntry4.Key as string, hashtable4, new ArrayList());
				foreach (object value3 in arrayList4)
				{
					this.waypointsUsed[key4].Add(Convert.ToInt32(value3));
				}
			}
		}
	}

	// Token: 0x0600303A RID: 12346 RVA: 0x001152FC File Offset: 0x001134FC
	public void LoadStoryManagerData(Hashtable record)
	{
		Hashtable hashtable = Dot.Object("seenSpiritRealmLines", record, new Hashtable());
		foreach (object obj in hashtable)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
			string empty = string.Empty;
			if (Serialization.Deserialize<string>(dictionaryEntry.Key, ref empty))
			{
				this.seenSpiritRealmLines[empty] = Dot.Integer(dictionaryEntry.Key as string, hashtable, 0);
			}
		}
		ArrayList arrayList = Dot.Array("seenGreetings.quests", record, new ArrayList());
		foreach (object obj2 in arrayList)
		{
			string text = obj2 as string;
			if (!string.IsNullOrEmpty(text))
			{
				this.seenQuestGreetings.Add(text);
			}
		}
		ArrayList arrayList2 = Dot.Array("newQuests", record, new ArrayList());
		foreach (object obj3 in arrayList2)
		{
			string text2 = obj3 as string;
			if (!string.IsNullOrEmpty(text2))
			{
				this.newQuests.Add(text2);
			}
		}
		ArrayList arrayList3 = Dot.Array("seenPrimaryFactions", record, new ArrayList());
		foreach (object value in arrayList3)
		{
			this.seenPrimaryFactions.Add((eFaction)Convert.ToInt32(value));
		}
	}

	// Token: 0x0600303B RID: 12347 RVA: 0x0011553C File Offset: 0x0011373C
	public void LoadMonthlyData(Hashtable record)
	{
		this.hasCheckedRank = Dot.Bool("hasCheckedRank", record, false);
		this.areDailyRanksProcessed = Dot.Bool("areDailyRanksProcessed", record, false);
		this.areMonthlyRanksProcessed = Dot.Bool("areMonthlyRanksProcessed", record, false);
		this._previousLoginTime = Dot.Integer("previousLoginTime", record, 0);
		this._currentLoginTime = Dot.Integer("currentLoginTime", record, 0);
		this.lastMonthFactionRankUpdateTimestamp = Dot.Integer("factionRankTimestamps", record, 0);
		this.lastDayFactionRankUpdateTimestamp = Dot.Integer("factionRankTimestampsDay", record, 0);
		if (Hub.Instance.LoginManager.LocalUser != null && this._currentLoginTime != Hub.Instance.LoginManager.LocalUser.LoginDate)
		{
			this._previousLoginTime = this._currentLoginTime;
			this._currentLoginTime = Hub.Instance.LoginManager.LocalUser.LoginDate;
			DateTime current = EB.Time.FromPosixTime(this._currentLoginTime).ToLocalTime();
			DateTime previous = EB.Time.FromPosixTime(this._previousLoginTime).ToLocalTime();
			if (this.IsNewMonth(current, previous))
			{
				this.hasCheckedRank = false;
				this.areMonthlyRanksProcessed = !this.IsNewMonth(current, EB.Time.FromPosixTime(this.lastMonthFactionRankUpdateTimestamp));
			}
			if (this.IsNewDay(current, previous))
			{
				this.areDailyRanksProcessed = !this.IsNewDay(current, EB.Time.FromPosixTime(this.lastDayFactionRankUpdateTimestamp));
			}
		}
		this.hasCompletedFTE = Dot.Bool("hasCompletedFTE", record, false);
		this.fteCompletionTimestamp = Dot.Integer("fteCompletionTimestamp", record, 0);
	}

	// Token: 0x0600303C RID: 12348 RVA: 0x001156C4 File Offset: 0x001138C4
	public void LoadSectorBattleData(Hashtable record)
	{
		this.seenInfluenceBuffs = new HashSet<string>();
		ArrayList arrayList = Dot.Array("seenInfluenceBuffs", record, new ArrayList());
		foreach (object obj in arrayList)
		{
			string item = (string)obj;
			this.seenInfluenceBuffs.Add(item);
		}
		this.lastSectorBattleWhereReadinessConverted = Dot.String("lastSectorBattleWhereReadinessConverted", record, string.Empty);
	}

	// Token: 0x0600303D RID: 12349 RVA: 0x00115768 File Offset: 0x00113968
	public void LoadMiscData(Hashtable record)
	{
		this.adminFlags = Dot.Object("adminFlags", record, new Hashtable());
		this.hardCurrencySpent = Dot.Integer("hardCurrencySpent", record, 0);
	}

	// Token: 0x0600303E RID: 12350 RVA: 0x001157A0 File Offset: 0x001139A0
	public void LoadUniqueData(Hashtable record)
	{
		this.LoadAbilityData(record);
		this.LoadOverworldData(record);
		this.LoadStoryManagerData(record);
		this.LoadMonthlyData(record);
		this.LoadSectorBattleData(record);
		this.LoadMiscData(record);
		this._lastRecordHash = JSON.Stringify(CharacterRecord.GetRecordHashtable(this)).GetHashCode();
	}

	// Token: 0x0600303F RID: 12351 RVA: 0x001157F0 File Offset: 0x001139F0
	private bool IsNewMonth(DateTime current, DateTime previous)
	{
		return current.Year > previous.Year || (current.Year == previous.Year && current.Month > previous.Month);
	}

	// Token: 0x06003040 RID: 12352 RVA: 0x0011583C File Offset: 0x00113A3C
	private bool IsNewDay(DateTime current, DateTime previous)
	{
		return current.Year > previous.Year || (current.Year == previous.Year && current.Month > previous.Month) || (current.Year == previous.Year && current.Month == previous.Month && current.Day > previous.Day);
	}

	// Token: 0x06003041 RID: 12353 RVA: 0x001158C0 File Offset: 0x00113AC0
	public void DiscoverStaticPOI(int regionID, int dungeonGroupID)
	{
		if (!this.staticPOIsDiscovered.ContainsKey(regionID))
		{
			this.staticPOIsDiscovered[regionID] = new ArrayList();
		}
		if (!this.staticPOIsDiscovered[regionID].Contains(dungeonGroupID))
		{
			this.staticPOIsDiscovered[regionID].Add(dungeonGroupID);
			DebugSystem.Log(string.Concat(new object[]
			{
				"Discovered static POI for dungeon group ",
				dungeonGroupID,
				" in region ",
				regionID
			}), LogType.Log);
		}
	}

	// Token: 0x06003042 RID: 12354 RVA: 0x00115958 File Offset: 0x00113B58
	public bool StaticPOIIsDiscovered(int regionID, int dungeonGroupID)
	{
		return this.staticPOIsDiscovered.ContainsKey(regionID) && this.staticPOIsDiscovered[regionID].Contains(dungeonGroupID);
	}

	// Token: 0x06003043 RID: 12355 RVA: 0x00115988 File Offset: 0x00113B88
	public void DiscoverWaypoint(int regionID, int waypointID)
	{
		if (!this.waypointsDiscovered.ContainsKey(regionID))
		{
			this.waypointsDiscovered[regionID] = new ArrayList();
		}
		if (!this.waypointsDiscovered[regionID].Contains(waypointID))
		{
			this.waypointsDiscovered[regionID].Add(waypointID);
			DebugSystem.Log(string.Concat(new object[]
			{
				"Discovered waypoint ",
				waypointID,
				" in region ",
				regionID
			}), LogType.Log);
		}
	}

	// Token: 0x06003044 RID: 12356 RVA: 0x00115A20 File Offset: 0x00113C20
	public void UseWaypoint(int regionID, int waypointID)
	{
		if (!this.waypointsUsed.ContainsKey(regionID))
		{
			this.waypointsUsed[regionID] = new ArrayList();
		}
		if (!this.waypointsUsed[regionID].Contains(waypointID))
		{
			this.waypointsUsed[regionID].Add(waypointID);
		}
	}

	// Token: 0x06003045 RID: 12357 RVA: 0x00115A84 File Offset: 0x00113C84
	public bool WaypointIsDiscovered(int regionID, int waypointID)
	{
		return this.waypointsDiscovered.ContainsKey(regionID) && this.waypointsDiscovered[regionID].Contains(waypointID);
	}

	// Token: 0x06003046 RID: 12358 RVA: 0x00115AB4 File Offset: 0x00113CB4
	public bool WaypointIsUsed(int regionID, int waypointID)
	{
		return this.waypointsUsed.ContainsKey(regionID) && this.waypointsUsed[regionID].Contains(waypointID);
	}

	// Token: 0x06003047 RID: 12359 RVA: 0x00115AE4 File Offset: 0x00113CE4
	public bool OverworldRegionIsDiscovered(OverworldRegionModel regionModel)
	{
		foreach (MapWaypointModel mapWaypointModel in regionModel.mapWaypoints)
		{
			if (this.WaypointIsDiscovered(regionModel.GetId(), mapWaypointModel.waypointID))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x040038E8 RID: 14568
	private const string KeyOverworldRegion = "overworldRegion";

	// Token: 0x040038E9 RID: 14569
	public Dictionary<int, bool> abilityUsedFlags;

	// Token: 0x040038EA RID: 14570
	public Dictionary<int, bool> hasShownTiers;

	// Token: 0x040038EB RID: 14571
	public List<int> unlockedDungeonIDList;

	// Token: 0x040038EC RID: 14572
	public int hardCurrencySpent;

	// Token: 0x040038ED RID: 14573
	public bool[] abilitySlotsOpenedFlags;

	// Token: 0x040038EE RID: 14574
	public bool[] abilitySlotsFilledFlags;

	// Token: 0x040038EF RID: 14575
	public bool debugUnlockAllDungeons;

	// Token: 0x040038F0 RID: 14576
	public Dictionary<int, ArrayList> staticPOIsDiscovered;

	// Token: 0x040038F1 RID: 14577
	public Dictionary<int, ArrayList> waypointsDiscovered;

	// Token: 0x040038F2 RID: 14578
	public Dictionary<int, ArrayList> waypointsUsed;

	// Token: 0x040038F3 RID: 14579
	public Dictionary<string, int> seenSpiritRealmLines;

	// Token: 0x040038F4 RID: 14580
	public HashSet<string> newQuests;

	// Token: 0x040038F5 RID: 14581
	public HashSet<string> seenQuestGreetings;

	// Token: 0x040038F6 RID: 14582
	public HashSet<string> seenInfluenceBuffs;

	// Token: 0x040038F7 RID: 14583
	public string lastSectorBattleWhereReadinessConverted;

	// Token: 0x040038F8 RID: 14584
	public HashSet<eFaction> seenPrimaryFactions;

	// Token: 0x040038F9 RID: 14585
	public Hashtable adminFlags;

	// Token: 0x040038FA RID: 14586
	public int overworldRegionID = -1;

	// Token: 0x040038FB RID: 14587
	private int _previousLoginTime;

	// Token: 0x040038FC RID: 14588
	private int _currentLoginTime;

	// Token: 0x040038FD RID: 14589
	public bool hasCheckedRank;

	// Token: 0x040038FE RID: 14590
	public bool areMonthlyRanksProcessed;

	// Token: 0x040038FF RID: 14591
	public bool areDailyRanksProcessed;

	// Token: 0x04003900 RID: 14592
	public int lastMonthFactionRankUpdateTimestamp;

	// Token: 0x04003901 RID: 14593
	public int lastDayFactionRankUpdateTimestamp;

	// Token: 0x04003902 RID: 14594
	public bool hasCompletedFTE;

	// Token: 0x04003903 RID: 14595
	public int fteCompletionTimestamp;

	// Token: 0x04003904 RID: 14596
	private int _lastRecordHash;
}
