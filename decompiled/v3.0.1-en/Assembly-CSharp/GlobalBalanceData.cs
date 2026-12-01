using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200043C RID: 1084
[System.Serializable]
public class GlobalBalanceData : ScriptableObject
{
	// Token: 0x170004F6 RID: 1270
	// (get) Token: 0x0600230D RID: 8973 RVA: 0x000D67DC File Offset: 0x000D49DC
	public int MaxXP
	{
		get
		{
			return this.levelXPCap[this.levelXPCap.Count - 1];
		}
	}

	// Token: 0x170004F7 RID: 1271
	// (get) Token: 0x0600230E RID: 8974 RVA: 0x000D67F8 File Offset: 0x000D49F8
	public int XPCap
	{
		get
		{
			return this.levelXPCap[MiscInventoryComponent.MaxLevel - 1];
		}
	}

	// Token: 0x170004F8 RID: 1272
	// (get) Token: 0x0600230F RID: 8975 RVA: 0x000D680C File Offset: 0x000D4A0C
	public static GlobalBalanceData Instance
	{
		get
		{
			if (GlobalBalanceData._instance == null)
			{
				GlobalBalanceData._instance = FusionLoader.Load<GlobalBalanceData>("Bundles/DataModels/GlobalBalanceData", eFileExtension.ASSET);
			}
			return GlobalBalanceData._instance;
		}
	}

	// Token: 0x06002310 RID: 8976 RVA: 0x000D6834 File Offset: 0x000D4A34
	public bool IsStatRating(eStatType stat)
	{
		if (stat < (eStatType)this.statDefaultValues.Count)
		{
			return this.statsAreRatings[(int)stat];
		}
		UnityEngine.Debug.LogError("Can't find stat " + stat + ". Resaving GlobalBalanceData from the editor may fix this");
		return false;
	}

	// Token: 0x06002311 RID: 8977 RVA: 0x000D687C File Offset: 0x000D4A7C
	public float GetStatDefaultValue(eStatType stat)
	{
		if (stat < (eStatType)this.statDefaultValues.Count)
		{
			return this.statDefaultValues[(int)stat];
		}
		UnityEngine.Debug.LogError("Can't find stat " + stat + ". Resaving GlobalBalanceData from the editor may fix this");
		return 0f;
	}

	// Token: 0x06002312 RID: 8978 RVA: 0x000D68C8 File Offset: 0x000D4AC8
	public float GetStatRatingConstant(eStatType stat)
	{
		if (stat < (eStatType)this.statDefaultValues.Count)
		{
			return this.statRatingConstants[(int)stat];
		}
		UnityEngine.Debug.LogError("Can't find stat " + stat + ". Resaving GlobalBalanceData from the editor may fix this");
		return 0f;
	}

	// Token: 0x06002313 RID: 8979 RVA: 0x000D6914 File Offset: 0x000D4B14
	public float GetStatRatingMultiplier(eStatType stat)
	{
		if (stat < (eStatType)this.statDefaultValues.Count)
		{
			return this.statRatingMultipliers[(int)stat];
		}
		UnityEngine.Debug.LogError("Can't find stat " + stat + ". Resaving GlobalBalanceData from the editor may fix this");
		return 0f;
	}

	// Token: 0x06002314 RID: 8980 RVA: 0x000D6960 File Offset: 0x000D4B60
	public eStatCategory GetStatCategory(eStatType stat)
	{
		if (stat < (eStatType)this.statCategories.Count)
		{
			return this.statCategories[(int)stat];
		}
		UnityEngine.Debug.LogError("Can't find stat " + stat + ". Resaving GlobalBalanceData from the editor may fix this");
		return eStatCategory.Invalid;
	}

	// Token: 0x06002315 RID: 8981 RVA: 0x000D69A8 File Offset: 0x000D4BA8
	public float GetNumPlayersMonsterDamageMultiplier()
	{
		int num = PlayerManager.sPlayerControllers.Count;
		num = Math.Max(Math.Min(num, 4), 1);
		return this.monsterDamageScaling[num - 1] / 100f;
	}

	// Token: 0x06002316 RID: 8982 RVA: 0x000D69E0 File Offset: 0x000D4BE0
	public float GetNumPlayersPlayerDamageMultiplier()
	{
		int num = PlayerManager.sPlayerControllers.Count;
		num = Math.Max(Math.Min(num, 4), 1);
		return this.playerDamageScaling[num - 1] / 100f;
	}

	// Token: 0x06002317 RID: 8983 RVA: 0x000D6A18 File Offset: 0x000D4C18
	public float GetDifficultyMonsterDamageMultiplier()
	{
		DungeonModel currentDungeon = GameStateManager.Instance.GetCurrentDungeon();
		if (currentDungeon != null)
		{
			eDungeonDifficulty difficulty = currentDungeon.difficulty;
			return this.difficultyMonsterDamageScaling[(int)difficulty] / 100f;
		}
		return 1f;
	}

	// Token: 0x06002318 RID: 8984 RVA: 0x000D6A58 File Offset: 0x000D4C58
	public float GetDifficultyPlayerDamageMultiplier()
	{
		DungeonModel currentDungeon = GameStateManager.Instance.GetCurrentDungeon();
		if (currentDungeon != null)
		{
			eDungeonDifficulty difficulty = currentDungeon.difficulty;
			return this.difficultyPlayerDamageScaling[(int)difficulty] / 100f;
		}
		return 1f;
	}

	// Token: 0x06002319 RID: 8985 RVA: 0x000D6A98 File Offset: 0x000D4C98
	public float GetSelfSelectionRadius()
	{
		eGameState state = GameStateManager.Instance.State;
		if (state == eGameState.Overworld)
		{
			return 0f;
		}
		return this.selfSelectRadius;
	}

	// Token: 0x04002F20 RID: 12064
	[ServerData]
	public int regenInterval;

	// Token: 0x04002F21 RID: 12065
	[Parameter("Stamina Refill Cost (HC)", "Store")]
	[ServerData]
	public int staminaRefillCost;

	// Token: 0x04002F22 RID: 12066
	[ServerData]
	[Parameter("Spirit Slot Cost (HC)", "Store")]
	public int spiritSlotCost;

	// Token: 0x04002F23 RID: 12067
	[ServerData]
	[Parameter("Spirit Slots Per Purchase", "Store")]
	public int spiritSlotsPerPurchase;

	// Token: 0x04002F24 RID: 12068
	[Parameter("Melee Retarget Range", "Combat")]
	public int meleeRetargetRange;

	// Token: 0x04002F25 RID: 12069
	[Parameter("Ranged Retarget Range", "Combat")]
	public int rangedRetargetRange;

	// Token: 0x04002F26 RID: 12070
	[Parameter("(%)Health Orb Restore", "Combat")]
	public float healthOrbRestore = 20f;

	// Token: 0x04002F27 RID: 12071
	[Parameter("(%)Mana Orb Restore", "Combat")]
	public float manaOrbRestore = 20f;

	// Token: 0x04002F28 RID: 12072
	[Parameter("Elemental Strong Multiplier", "Combat")]
	public float elementalStrongMultiplier = 1.5f;

	// Token: 0x04002F29 RID: 12073
	[Parameter("Elemental Weak Multiplier", "Combat")]
	public float elementalWeakMultiplier = 0.5f;

	// Token: 0x04002F2A RID: 12074
	[Parameter("Maj Def Element Protection", "Combat")]
	public float majorArmorElementProtection = 10f;

	// Token: 0x04002F2B RID: 12075
	[Parameter("Min Def Element Protection", "Combat")]
	public float minorArmorElementProtection = 2.5f;

	// Token: 0x04002F2C RID: 12076
	[Parameter("Leash Range", "Combat")]
	public float leashRange = 90f;

	// Token: 0x04002F2D RID: 12077
	[Parameter("LOS Vertical Offset", "Combat")]
	public float verticalLOSOffset = 1f;

	// Token: 0x04002F2E RID: 12078
	[Parameter("Auto-Difficulty MP Multiplier", "Difficulty")]
	public float autoDifficultyMPMultiplier = 1.25f;

	// Token: 0x04002F2F RID: 12079
	[ServerData]
	[Parameter("Dungeon MP Multiplier", "Difficulty")]
	public float dungeonMPMultiplier = 10f;

	// Token: 0x04002F30 RID: 12080
	[Parameter("Self Select Radius", "Input")]
	public float selfSelectRadius = 2.5f;

	// Token: 0x04002F31 RID: 12081
	[Parameter("Drag Distance", "Input")]
	public float dragDistance = 2.5f;

	// Token: 0x04002F32 RID: 12082
	[Parameter("Max Double Tap Distance", "Input")]
	public float maxDoubleTapDistance = 50f;

	// Token: 0x04002F33 RID: 12083
	[Parameter("Max Time For Drag Gesture", "Input")]
	public float maxTimeForDragGesture = 1f;

	// Token: 0x04002F34 RID: 12084
	[Parameter("Finger Radius", "Input")]
	public float fingerRadius = 1f;

	// Token: 0x04002F35 RID: 12085
	[Parameter("Off Nav Mesh Tol", "Input")]
	public float offNavMeshClickDistanceTolerance = 2f;

	// Token: 0x04002F36 RID: 12086
	[Parameter("Size Scaling Speed", "Movement")]
	public float sizeScalingSpeed = 1f;

	// Token: 0x04002F37 RID: 12087
	public float[] monsterDamageScaling = new float[4];

	// Token: 0x04002F38 RID: 12088
	public float[] playerDamageScaling = new float[4];

	// Token: 0x04002F39 RID: 12089
	public float[] metapowerScaling = new float[4];

	// Token: 0x04002F3A RID: 12090
	[ServerData]
	[Parameter("Difficulty Monster Damage Scaling", "Difficulty")]
	public float[] difficultyMonsterDamageScaling = new float[5];

	// Token: 0x04002F3B RID: 12091
	[ServerData]
	[Parameter("Difficulty Player Damage Scaling", "Difficulty")]
	public float[] difficultyPlayerDamageScaling = new float[5];

	// Token: 0x04002F3C RID: 12092
	public List<int> levelXPCap;

	// Token: 0x04002F3D RID: 12093
	public List<int> levelStaminaValues;

	// Token: 0x04002F3E RID: 12094
	public List<int> levelAffinityValues;

	// Token: 0x04002F3F RID: 12095
	public bool xpExpanded;

	// Token: 0x04002F40 RID: 12096
	public List<int> spiritSlotLevelUnlocks = new List<int>();

	// Token: 0x04002F41 RID: 12097
	[Parameter("% Destructibles w/Gold", "Loot")]
	[ServerData]
	public int percentDestructiblesWithGold = 25;

	// Token: 0x04002F42 RID: 12098
	[ServerData]
	[Parameter("% Total Gold in Destructibles", "Loot")]
	public int percentOfGoldInDestructibles = 10;

	// Token: 0x04002F43 RID: 12099
	[ServerData]
	[Parameter("Monsters to Gold Piles Ratio", "Loot")]
	public int monstersToGoldPilesProportion = 2;

	// Token: 0x04002F44 RID: 12100
	[Parameter("Gold Variance (%)", "Loot")]
	[ServerData]
	public int goldVariance = 10;

	// Token: 0x04002F45 RID: 12101
	[ServerData]
	[Parameter("Minion Loot Weight", "Loot")]
	public int minionLootWeight = 1;

	// Token: 0x04002F46 RID: 12102
	[Parameter("Standard Loot Weight", "Loot")]
	[ServerData]
	public int standardLootWeight = 5;

	// Token: 0x04002F47 RID: 12103
	[ServerData]
	[Parameter("Champion Loot Weight", "Loot")]
	public int championLootWeight = 10;

	// Token: 0x04002F48 RID: 12104
	[ServerData]
	[Parameter("Minion Gold Weight", "Loot")]
	public int minionGoldWeight = 1;

	// Token: 0x04002F49 RID: 12105
	[ServerData]
	[Parameter("Standard Gold Weight", "Loot")]
	public int standardGoldWeight = 2;

	// Token: 0x04002F4A RID: 12106
	[ServerData]
	[Parameter("Champion Gold Weight", "Loot")]
	public int championGoldWeight = 4;

	// Token: 0x04002F4B RID: 12107
	[Parameter("Gear Confirm Dialog Radius", "Loot")]
	public float gearConfirmationDialogRadius = 50f;

	// Token: 0x04002F4C RID: 12108
	[ServerData]
	[Parameter("Same Element Fuse Bonus", "Spirits")]
	public float sameElementFuseBonus = 1.5f;

	// Token: 0x04002F4D RID: 12109
	[Parameter("Max Best Possible Loot Items Shown", "Loot")]
	public int maxBestPossibleLootItemsShown = 16;

	// Token: 0x04002F4E RID: 12110
	[ServerData]
	[Parameter("List of Ratings", "Ratings")]
	public List<bool> statsAreRatings = new List<bool>();

	// Token: 0x04002F4F RID: 12111
	[ServerData]
	[Parameter("Rating Default Values", "Ratings")]
	public List<float> statDefaultValues = new List<float>();

	// Token: 0x04002F50 RID: 12112
	[ServerData]
	[Parameter("Rating Constants", "Ratings")]
	public List<float> statRatingConstants = new List<float>();

	// Token: 0x04002F51 RID: 12113
	[Parameter("Rating Multipliers", "Ratings")]
	[ServerData]
	public List<float> statRatingMultipliers = new List<float>();

	// Token: 0x04002F52 RID: 12114
	public List<eStatCategory> statCategories = new List<eStatCategory>();

	// Token: 0x04002F53 RID: 12115
	public static GlobalBalanceData _instance;
}
