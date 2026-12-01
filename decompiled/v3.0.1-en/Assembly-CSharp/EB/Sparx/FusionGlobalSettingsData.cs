using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200080E RID: 2062
	public class FusionGlobalSettingsData
	{
		// Token: 0x06003B96 RID: 15254 RVA: 0x0014B8B0 File Offset: 0x00149AB0
		public FusionGlobalSettingsData(Hashtable data)
		{
			this.FactionReputation = new FusionGlobalSettingsFactionReputationData(Dot.Object("factionReputation", data, new Hashtable()));
			this.ArmoryTierCap = Dot.Integer("armory.armoryGeneral.tierCap", data, 1);
			this.addInventorySlotsCost = Dot.Integer("economic.economicAdjustment.inventorySlotCost", data, 60);
			this.numberOfSlotsPerPurchase = Dot.Integer("economic.economicAdjustment.numberOfSlotsPerPurchase", data, 30);
			this.reviveCost = Dot.Integer("economic.economicAdjustment.reviveCost", data, 60);
			this.dungeonScalers = this.ParseScaleValues("dungeon.dungeonScalingValues", data);
			this.SectorBattleReadinessToBattlePlanConversionRate = Dot.Integer("general.sectorBattle.readinessToBattlePlanRate", data, -1);
			this.SectorBattleLiveGracePeriod = Dot.Integer("general.sectorBattle.sectorBattleLiveGracePeriod", data, 0);
			this.GachaPullBroadcastChance = Dot.Single("relicmMachines.gachaSettings.gachaPullBroadcastChance", data, -1f);
			this.OpportunityQueueRefreshDuration = Dot.Integer("missions.opportunityQueueRefreshDuration", data, 6);
			this.MissionSetQueueSize = Dot.Integer("missions.missionsetqueuesize", data, 20);
			this.MaximumQueueSize = Dot.Integer("missions.maxqueuesize", data, 4);
			this.SubscriptionDailyAmount = Dot.Integer("general.longTermSmugglingContract.dailyAmount", data, 0);
			this.SubscriptionDurationInDays = Dot.Integer("general.longTermSmugglingContract.durationInDays", data, 0);
			this.LevelCap = Dot.Integer("playerLevelCap.levelCaps.levelcap", data, 0);
			this.NameChangeCost = Dot.Integer("economic.economicAdjustment.accountNameChangeCost", data, 0);
			this.SkipNameSelectionAndroid = (0 != Dot.Integer("general.featureFlags.skipNameSelectionAndroid", data, 0));
			this.SkipNameSelectioniOS = (0 != Dot.Integer("general.featureFlags.skipNameSelectioniOS", data, 0));
			this.DateConditionTimestampOverride = Dot.Integer("general.conditions.dateConditions.timestampOverride", data, 0);
		}

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x06003B97 RID: 15255 RVA: 0x0014BA38 File Offset: 0x00149C38
		// (set) Token: 0x06003B98 RID: 15256 RVA: 0x0014BA40 File Offset: 0x00149C40
		public FusionGlobalSettingsFactionReputationData FactionReputation { get; private set; }

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x06003B99 RID: 15257 RVA: 0x0014BA4C File Offset: 0x00149C4C
		// (set) Token: 0x06003B9A RID: 15258 RVA: 0x0014BA54 File Offset: 0x00149C54
		public int ArmoryTierCap { get; private set; }

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x06003B9B RID: 15259 RVA: 0x0014BA60 File Offset: 0x00149C60
		// (set) Token: 0x06003B9C RID: 15260 RVA: 0x0014BA68 File Offset: 0x00149C68
		public int addInventorySlotsCost { get; private set; }

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x06003B9D RID: 15261 RVA: 0x0014BA74 File Offset: 0x00149C74
		// (set) Token: 0x06003B9E RID: 15262 RVA: 0x0014BA7C File Offset: 0x00149C7C
		public int numberOfSlotsPerPurchase { get; private set; }

		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x06003B9F RID: 15263 RVA: 0x0014BA88 File Offset: 0x00149C88
		// (set) Token: 0x06003BA0 RID: 15264 RVA: 0x0014BA90 File Offset: 0x00149C90
		public int reviveCost { get; private set; }

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x06003BA1 RID: 15265 RVA: 0x0014BA9C File Offset: 0x00149C9C
		// (set) Token: 0x06003BA2 RID: 15266 RVA: 0x0014BAA4 File Offset: 0x00149CA4
		public Dictionary<int, FusionGlobalSettingsData.DungeonScalars> dungeonScalers { get; private set; }

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x06003BA3 RID: 15267 RVA: 0x0014BAB0 File Offset: 0x00149CB0
		// (set) Token: 0x06003BA4 RID: 15268 RVA: 0x0014BAB8 File Offset: 0x00149CB8
		public int SectorBattleReadinessToBattlePlanConversionRate { get; private set; }

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x06003BA5 RID: 15269 RVA: 0x0014BAC4 File Offset: 0x00149CC4
		// (set) Token: 0x06003BA6 RID: 15270 RVA: 0x0014BACC File Offset: 0x00149CCC
		public int SectorBattleLiveGracePeriod { get; private set; }

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x06003BA7 RID: 15271 RVA: 0x0014BAD8 File Offset: 0x00149CD8
		// (set) Token: 0x06003BA8 RID: 15272 RVA: 0x0014BAE0 File Offset: 0x00149CE0
		public float GachaPullBroadcastChance { get; private set; }

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x06003BA9 RID: 15273 RVA: 0x0014BAEC File Offset: 0x00149CEC
		// (set) Token: 0x06003BAA RID: 15274 RVA: 0x0014BAF4 File Offset: 0x00149CF4
		public int OpportunityQueueRefreshDuration { get; private set; }

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x06003BAB RID: 15275 RVA: 0x0014BB00 File Offset: 0x00149D00
		// (set) Token: 0x06003BAC RID: 15276 RVA: 0x0014BB08 File Offset: 0x00149D08
		public int MissionSetQueueSize { get; private set; }

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x06003BAD RID: 15277 RVA: 0x0014BB14 File Offset: 0x00149D14
		// (set) Token: 0x06003BAE RID: 15278 RVA: 0x0014BB1C File Offset: 0x00149D1C
		public int MaximumQueueSize { get; private set; }

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x06003BAF RID: 15279 RVA: 0x0014BB28 File Offset: 0x00149D28
		// (set) Token: 0x06003BB0 RID: 15280 RVA: 0x0014BB30 File Offset: 0x00149D30
		public int NameChangeCost { get; private set; }

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x06003BB1 RID: 15281 RVA: 0x0014BB3C File Offset: 0x00149D3C
		// (set) Token: 0x06003BB2 RID: 15282 RVA: 0x0014BB44 File Offset: 0x00149D44
		public int SubscriptionDailyAmount { get; private set; }

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x06003BB3 RID: 15283 RVA: 0x0014BB50 File Offset: 0x00149D50
		// (set) Token: 0x06003BB4 RID: 15284 RVA: 0x0014BB58 File Offset: 0x00149D58
		public int SubscriptionDurationInDays { get; private set; }

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x06003BB5 RID: 15285 RVA: 0x0014BB64 File Offset: 0x00149D64
		// (set) Token: 0x06003BB6 RID: 15286 RVA: 0x0014BB6C File Offset: 0x00149D6C
		public int LevelCap { get; private set; }

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x06003BB7 RID: 15287 RVA: 0x0014BB78 File Offset: 0x00149D78
		// (set) Token: 0x06003BB8 RID: 15288 RVA: 0x0014BB80 File Offset: 0x00149D80
		public bool SkipNameSelectionAndroid { get; private set; }

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x06003BB9 RID: 15289 RVA: 0x0014BB8C File Offset: 0x00149D8C
		// (set) Token: 0x06003BBA RID: 15290 RVA: 0x0014BB94 File Offset: 0x00149D94
		public bool SkipNameSelectioniOS { get; private set; }

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x06003BBB RID: 15291 RVA: 0x0014BBA0 File Offset: 0x00149DA0
		// (set) Token: 0x06003BBC RID: 15292 RVA: 0x0014BBA8 File Offset: 0x00149DA8
		public int DateConditionTimestampOverride { get; private set; }

		// Token: 0x06003BBD RID: 15293 RVA: 0x0014BBB4 File Offset: 0x00149DB4
		public void Dump()
		{
			this.FactionReputation.Dump();
		}

		// Token: 0x06003BBE RID: 15294 RVA: 0x0014BBC4 File Offset: 0x00149DC4
		private Dictionary<int, FusionGlobalSettingsData.DungeonScalars> ParseScaleValues(string tableName, Hashtable data)
		{
			Dictionary<int, FusionGlobalSettingsData.DungeonScalars> dictionary = new Dictionary<int, FusionGlobalSettingsData.DungeonScalars>();
			Hashtable hashtable = Dot.Object(tableName, data, new Hashtable());
			foreach (object obj in hashtable)
			{
				string text = ((DictionaryEntry)obj).Key.ToString();
				int key = 0;
				int.TryParse(text, out key);
				Hashtable obj2 = Dot.Object(text, hashtable, new Hashtable());
				float metapower = (float)Dot.Double("metapowerScale", obj2, 0f);
				float damage = (float)Dot.Double("damageScale", obj2, 0f);
				float health = (float)Dot.Double("healthScale", obj2, 0f);
				dictionary[key] = new FusionGlobalSettingsData.DungeonScalars(metapower, damage, health);
			}
			return dictionary;
		}

		// Token: 0x0200080F RID: 2063
		public class DungeonScalars
		{
			// Token: 0x06003BBF RID: 15295 RVA: 0x0014BCB8 File Offset: 0x00149EB8
			public DungeonScalars(float metapower, float damage, float health)
			{
				this.metapowerScale = metapower;
				this.damageScale = damage;
				this.healthScale = health;
			}

			// Token: 0x1700082A RID: 2090
			// (get) Token: 0x06003BC0 RID: 15296 RVA: 0x0014BCE0 File Offset: 0x00149EE0
			// (set) Token: 0x06003BC1 RID: 15297 RVA: 0x0014BCE8 File Offset: 0x00149EE8
			public float metapowerScale { get; private set; }

			// Token: 0x1700082B RID: 2091
			// (get) Token: 0x06003BC2 RID: 15298 RVA: 0x0014BCF4 File Offset: 0x00149EF4
			// (set) Token: 0x06003BC3 RID: 15299 RVA: 0x0014BCFC File Offset: 0x00149EFC
			public float damageScale { get; private set; }

			// Token: 0x1700082C RID: 2092
			// (get) Token: 0x06003BC4 RID: 15300 RVA: 0x0014BD08 File Offset: 0x00149F08
			// (set) Token: 0x06003BC5 RID: 15301 RVA: 0x0014BD10 File Offset: 0x00149F10
			public float healthScale { get; private set; }
		}
	}
}
