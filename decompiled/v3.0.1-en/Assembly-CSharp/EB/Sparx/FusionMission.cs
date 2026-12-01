using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000821 RID: 2081
	public class FusionMission
	{
		// Token: 0x06003C14 RID: 15380 RVA: 0x0014CD90 File Offset: 0x0014AF90
		public FusionMission(string id, string opportunityGuid, string opportunityId, eMissionStatus status, int expiredAt, int completedAt, ArrayList spirits, Hashtable missionData = null)
		{
			this.Id = id;
			this.OpportunityGuid = opportunityGuid;
			this.OpportunityId = opportunityId;
			this.Status = status;
			this.ExpiredAt = expiredAt;
			this.CompletedAt = completedAt;
			this.MissionId = Dot.String("id", missionData, string.Empty);
			string text = Dot.String("queue", missionData, string.Empty);
			if (Enum.IsDefined(typeof(eMissionSubQueue), text))
			{
				this.SubQueue = (eMissionSubQueue)((int)Enum.Parse(typeof(eMissionSubQueue), text));
			}
			this.Queue = this.ParseMissionQueue(text);
			this.Set = this.GetMissionSet(this.Queue);
			string text2 = Dot.String("faction", missionData, string.Empty);
			eFaction faction = eFaction.Neutral;
			SWATSpecificFactionExtensions.TryParseFaction(text2, out faction);
			this.Faction = faction;
			this.Tier = Dot.Integer("tier", missionData, 1);
			this.Rare = Dot.Bool("rare", missionData, false);
			this.Dangerous = Dot.Bool("dangerous", missionData, false);
			this.TotalKillChances = Dot.Integer("totalKillChances", missionData, (!this.Dangerous) ? 0 : 1);
			this.OverrideImage = Dot.String("overrideImage", missionData, string.Empty);
			this.DisplayName = Dot.Loc("displayName", missionData, string.Empty);
			this.Description = Dot.Loc("description", missionData, string.Empty);
			this.MinCharLevel = Dot.Integer("minCharLevel", missionData, 0);
			this.MaxCharLevel = Dot.Integer("maxCharLevel", missionData, 0);
			this.SelectionWeight = Dot.Integer("selectionWeight", missionData, 0);
			this.TargetLevel = Dot.Integer("targetLevel", missionData, 0);
			this.TargetRarity = Dot.Integer("targetRarity", missionData, 0);
			this.TargetPower = Dot.Integer("targetPower", missionData, 0);
			string type = Dot.String("type", missionData, string.Empty);
			this.Type = this.ParseMissionType(type);
			this.Duration = Dot.Integer("duration", missionData, 0);
			this.Expiration = Dot.Integer("expiration", missionData, 0);
			this.NumberSpiritsRequired = Dot.Integer("numberSpiritsRequired", missionData, 0);
			this.ElementWeaknesses = new List<eElement>();
			this.TypeWeaknesses = new List<SpiritModel.eType>();
			this.GenderWeaknesses = new List<SpiritModel.eGender>();
			this.BackgroundWeaknesses = new List<SpiritModel.eBackground>();
			this.Rewards = new List<RedeemerItem>();
			this.Costs = new List<RedeemerItem>();
			this.SpiritUIDs = new List<int>();
			ArrayList arrayList = Dot.Array("elementWeaknesses", missionData, new ArrayList());
			for (int i = 0; i < arrayList.Count; i++)
			{
				this.ElementWeaknesses.Add((eElement)Convert.ToInt32(arrayList[i]));
			}
			ArrayList arrayList2 = Dot.Array("typeWeaknesses", missionData, new ArrayList());
			for (int j = 0; j < arrayList2.Count; j++)
			{
				this.TypeWeaknesses.Add((SpiritModel.eType)Convert.ToInt32(arrayList2[j]));
			}
			ArrayList arrayList3 = Dot.Array("genderWeaknesses", missionData, new ArrayList());
			for (int k = 0; k < arrayList3.Count; k++)
			{
				this.GenderWeaknesses.Add((SpiritModel.eGender)Convert.ToInt32(arrayList3[k]));
			}
			ArrayList arrayList4 = Dot.Array("backgroundWeaknesses", missionData, new ArrayList());
			for (int l = 0; l < arrayList4.Count; l++)
			{
				this.BackgroundWeaknesses.Add((SpiritModel.eBackground)Convert.ToInt32(arrayList4[l]));
			}
			this.DefaultXP = Dot.Integer("defaultXp", missionData, 0);
			this.BonusXP = Dot.Integer("bonusXp", missionData, 0);
			ArrayList arrayList5 = Dot.Array("rewards", missionData, new ArrayList());
			for (int m = 0; m < arrayList5.Count; m++)
			{
				this.Rewards.Add(new RedeemerItem(arrayList5[m] as Hashtable));
			}
			ArrayList arrayList6 = Dot.Array("costs", missionData, new ArrayList());
			for (int n = 0; n < arrayList6.Count; n++)
			{
				this.Costs.Add(new RedeemerItem(arrayList6[n] as Hashtable));
			}
			for (int num = 0; num < spirits.Count; num++)
			{
				this.SpiritUIDs.Add(Convert.ToInt32(spirits[num]));
			}
		}

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x06003C15 RID: 15381 RVA: 0x0014D23C File Offset: 0x0014B43C
		// (set) Token: 0x06003C16 RID: 15382 RVA: 0x0014D244 File Offset: 0x0014B444
		public string Id { get; private set; }

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x06003C17 RID: 15383 RVA: 0x0014D250 File Offset: 0x0014B450
		// (set) Token: 0x06003C18 RID: 15384 RVA: 0x0014D258 File Offset: 0x0014B458
		public string OpportunityGuid { get; private set; }

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x06003C19 RID: 15385 RVA: 0x0014D264 File Offset: 0x0014B464
		// (set) Token: 0x06003C1A RID: 15386 RVA: 0x0014D26C File Offset: 0x0014B46C
		public string OpportunityId { get; private set; }

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x06003C1B RID: 15387 RVA: 0x0014D278 File Offset: 0x0014B478
		// (set) Token: 0x06003C1C RID: 15388 RVA: 0x0014D280 File Offset: 0x0014B480
		public eMissionStatus Status { get; private set; }

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x06003C1D RID: 15389 RVA: 0x0014D28C File Offset: 0x0014B48C
		// (set) Token: 0x06003C1E RID: 15390 RVA: 0x0014D294 File Offset: 0x0014B494
		public eMissionQueue Queue { get; private set; }

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x06003C1F RID: 15391 RVA: 0x0014D2A0 File Offset: 0x0014B4A0
		// (set) Token: 0x06003C20 RID: 15392 RVA: 0x0014D2A8 File Offset: 0x0014B4A8
		public eMissionSubQueue SubQueue { get; private set; }

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x06003C21 RID: 15393 RVA: 0x0014D2B4 File Offset: 0x0014B4B4
		// (set) Token: 0x06003C22 RID: 15394 RVA: 0x0014D2BC File Offset: 0x0014B4BC
		public eMissionSet Set { get; private set; }

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x06003C23 RID: 15395 RVA: 0x0014D2C8 File Offset: 0x0014B4C8
		// (set) Token: 0x06003C24 RID: 15396 RVA: 0x0014D2D0 File Offset: 0x0014B4D0
		public eFaction Faction { get; private set; }

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x06003C25 RID: 15397 RVA: 0x0014D2DC File Offset: 0x0014B4DC
		// (set) Token: 0x06003C26 RID: 15398 RVA: 0x0014D2E4 File Offset: 0x0014B4E4
		public bool Dangerous { get; private set; }

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x06003C27 RID: 15399 RVA: 0x0014D2F0 File Offset: 0x0014B4F0
		// (set) Token: 0x06003C28 RID: 15400 RVA: 0x0014D2F8 File Offset: 0x0014B4F8
		public bool Rare { get; private set; }

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x06003C29 RID: 15401 RVA: 0x0014D304 File Offset: 0x0014B504
		// (set) Token: 0x06003C2A RID: 15402 RVA: 0x0014D30C File Offset: 0x0014B50C
		public int ExpiredAt { get; private set; }

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x06003C2B RID: 15403 RVA: 0x0014D318 File Offset: 0x0014B518
		// (set) Token: 0x06003C2C RID: 15404 RVA: 0x0014D320 File Offset: 0x0014B520
		public int CompletedAt { get; private set; }

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x06003C2D RID: 15405 RVA: 0x0014D32C File Offset: 0x0014B52C
		// (set) Token: 0x06003C2E RID: 15406 RVA: 0x0014D334 File Offset: 0x0014B534
		public string MissionId { get; private set; }

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x06003C2F RID: 15407 RVA: 0x0014D340 File Offset: 0x0014B540
		// (set) Token: 0x06003C30 RID: 15408 RVA: 0x0014D348 File Offset: 0x0014B548
		public string DisplayName { get; private set; }

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x06003C31 RID: 15409 RVA: 0x0014D354 File Offset: 0x0014B554
		// (set) Token: 0x06003C32 RID: 15410 RVA: 0x0014D35C File Offset: 0x0014B55C
		public string Description { get; private set; }

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x06003C33 RID: 15411 RVA: 0x0014D368 File Offset: 0x0014B568
		// (set) Token: 0x06003C34 RID: 15412 RVA: 0x0014D370 File Offset: 0x0014B570
		public int Tier { get; private set; }

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x06003C35 RID: 15413 RVA: 0x0014D37C File Offset: 0x0014B57C
		// (set) Token: 0x06003C36 RID: 15414 RVA: 0x0014D384 File Offset: 0x0014B584
		public int MinCharLevel { get; private set; }

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x06003C37 RID: 15415 RVA: 0x0014D390 File Offset: 0x0014B590
		// (set) Token: 0x06003C38 RID: 15416 RVA: 0x0014D398 File Offset: 0x0014B598
		public int MaxCharLevel { get; private set; }

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x06003C39 RID: 15417 RVA: 0x0014D3A4 File Offset: 0x0014B5A4
		// (set) Token: 0x06003C3A RID: 15418 RVA: 0x0014D3AC File Offset: 0x0014B5AC
		public int SelectionWeight { get; private set; }

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x06003C3B RID: 15419 RVA: 0x0014D3B8 File Offset: 0x0014B5B8
		// (set) Token: 0x06003C3C RID: 15420 RVA: 0x0014D3C0 File Offset: 0x0014B5C0
		public int TargetLevel { get; private set; }

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x06003C3D RID: 15421 RVA: 0x0014D3CC File Offset: 0x0014B5CC
		// (set) Token: 0x06003C3E RID: 15422 RVA: 0x0014D3D4 File Offset: 0x0014B5D4
		public int TargetRarity { get; private set; }

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x06003C3F RID: 15423 RVA: 0x0014D3E0 File Offset: 0x0014B5E0
		// (set) Token: 0x06003C40 RID: 15424 RVA: 0x0014D3E8 File Offset: 0x0014B5E8
		public int TargetPower { get; private set; }

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x06003C41 RID: 15425 RVA: 0x0014D3F4 File Offset: 0x0014B5F4
		// (set) Token: 0x06003C42 RID: 15426 RVA: 0x0014D3FC File Offset: 0x0014B5FC
		public eMissionType Type { get; private set; }

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x06003C43 RID: 15427 RVA: 0x0014D408 File Offset: 0x0014B608
		// (set) Token: 0x06003C44 RID: 15428 RVA: 0x0014D410 File Offset: 0x0014B610
		public int Duration { get; private set; }

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x06003C45 RID: 15429 RVA: 0x0014D41C File Offset: 0x0014B61C
		// (set) Token: 0x06003C46 RID: 15430 RVA: 0x0014D424 File Offset: 0x0014B624
		public int Expiration { get; private set; }

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x06003C47 RID: 15431 RVA: 0x0014D430 File Offset: 0x0014B630
		// (set) Token: 0x06003C48 RID: 15432 RVA: 0x0014D438 File Offset: 0x0014B638
		public int NumberSpiritsRequired { get; private set; }

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x06003C49 RID: 15433 RVA: 0x0014D444 File Offset: 0x0014B644
		// (set) Token: 0x06003C4A RID: 15434 RVA: 0x0014D44C File Offset: 0x0014B64C
		public List<eElement> ElementWeaknesses { get; private set; }

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x06003C4B RID: 15435 RVA: 0x0014D458 File Offset: 0x0014B658
		// (set) Token: 0x06003C4C RID: 15436 RVA: 0x0014D460 File Offset: 0x0014B660
		public List<SpiritModel.eType> TypeWeaknesses { get; private set; }

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x06003C4D RID: 15437 RVA: 0x0014D46C File Offset: 0x0014B66C
		// (set) Token: 0x06003C4E RID: 15438 RVA: 0x0014D474 File Offset: 0x0014B674
		public List<SpiritModel.eGender> GenderWeaknesses { get; private set; }

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x06003C4F RID: 15439 RVA: 0x0014D480 File Offset: 0x0014B680
		// (set) Token: 0x06003C50 RID: 15440 RVA: 0x0014D488 File Offset: 0x0014B688
		public List<SpiritModel.eBackground> BackgroundWeaknesses { get; private set; }

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x06003C51 RID: 15441 RVA: 0x0014D494 File Offset: 0x0014B694
		// (set) Token: 0x06003C52 RID: 15442 RVA: 0x0014D49C File Offset: 0x0014B69C
		public int DefaultXP { get; private set; }

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x06003C53 RID: 15443 RVA: 0x0014D4A8 File Offset: 0x0014B6A8
		// (set) Token: 0x06003C54 RID: 15444 RVA: 0x0014D4B0 File Offset: 0x0014B6B0
		public int BonusXP { get; private set; }

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x06003C55 RID: 15445 RVA: 0x0014D4BC File Offset: 0x0014B6BC
		// (set) Token: 0x06003C56 RID: 15446 RVA: 0x0014D4C4 File Offset: 0x0014B6C4
		public List<RedeemerItem> Rewards { get; private set; }

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x06003C57 RID: 15447 RVA: 0x0014D4D0 File Offset: 0x0014B6D0
		// (set) Token: 0x06003C58 RID: 15448 RVA: 0x0014D4D8 File Offset: 0x0014B6D8
		public List<RedeemerItem> Costs { get; private set; }

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x06003C59 RID: 15449 RVA: 0x0014D4E4 File Offset: 0x0014B6E4
		// (set) Token: 0x06003C5A RID: 15450 RVA: 0x0014D4EC File Offset: 0x0014B6EC
		public List<int> SpiritUIDs { get; private set; }

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x06003C5B RID: 15451 RVA: 0x0014D4F8 File Offset: 0x0014B6F8
		// (set) Token: 0x06003C5C RID: 15452 RVA: 0x0014D500 File Offset: 0x0014B700
		public int TotalKillChances { get; private set; }

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x06003C5D RID: 15453 RVA: 0x0014D50C File Offset: 0x0014B70C
		// (set) Token: 0x06003C5E RID: 15454 RVA: 0x0014D514 File Offset: 0x0014B714
		public string OverrideImage { get; private set; }

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x06003C5F RID: 15455 RVA: 0x0014D520 File Offset: 0x0014B720
		public string DisplayImage
		{
			get
			{
				return (!string.IsNullOrEmpty(this.OverrideImage)) ? this.OverrideImage : this.Type.GetMissionIcon(this.Faction);
			}
		}

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x06003C60 RID: 15456 RVA: 0x0014D55C File Offset: 0x0014B75C
		public bool IsActive
		{
			get
			{
				return this.Status != eMissionStatus.Added;
			}
		}

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x06003C61 RID: 15457 RVA: 0x0014D56C File Offset: 0x0014B76C
		public bool IsCompleted
		{
			get
			{
				return this.Status == eMissionStatus.Started && this.CompletedAt < Time.Now;
			}
		}

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06003C62 RID: 15458 RVA: 0x0014D58C File Offset: 0x0014B78C
		public bool HasCosts
		{
			get
			{
				return this.Costs != null && this.Costs.Count > 0;
			}
		}

		// Token: 0x06003C63 RID: 15459 RVA: 0x0014D5B8 File Offset: 0x0014B7B8
		private eMissionSet GetMissionSet(eMissionQueue queue)
		{
			switch (queue)
			{
			case eMissionQueue.Normal:
				return eMissionSet.Normal;
			case eMissionQueue.Battle:
				return eMissionSet.Battle;
			case eMissionQueue.Opportunity:
				return eMissionSet.Normal;
			case eMissionQueue.BattleOpportunity:
				return eMissionSet.Battle;
			default:
				return eMissionSet.None;
			}
		}

		// Token: 0x06003C64 RID: 15460 RVA: 0x0014D5F0 File Offset: 0x0014B7F0
		private eMissionQueue ParseMissionQueue(string queue)
		{
			eMissionQueue result = eMissionQueue.Normal;
			switch (queue)
			{
			case "Normal":
				result = eMissionQueue.Normal;
				break;
			case "Battle":
				result = eMissionQueue.Battle;
				break;
			case "Opportunity":
				result = eMissionQueue.Opportunity;
				break;
			case "BattleOpportunity1":
			case "BattleOpportunity2":
			case "BattleOpportunity3":
			case "BattleOpportunity4":
				result = eMissionQueue.BattleOpportunity;
				break;
			}
			return result;
		}

		// Token: 0x06003C65 RID: 15461 RVA: 0x0014D6BC File Offset: 0x0014B8BC
		private eMissionType ParseMissionType(string type)
		{
			eMissionType result = eMissionType.Unknown;
			switch (type)
			{
			case "Power Up XP":
				result = eMissionType.Power_Up_XP;
				break;
			case "Power Up Materials":
				result = eMissionType.Power_Up_Materials;
				break;
			case "Evo Materials":
				result = eMissionType.Evo_Materials;
				break;
			case "Spirit Finder":
				result = eMissionType.Spirit_Finder;
				break;
			case "Gear Finder":
				result = eMissionType.Gear_Finder;
				break;
			case "Gold Finder":
				result = eMissionType.Gold_Finder;
				break;
			case "Consumable Finder":
				result = eMissionType.Consumable_Finder;
				break;
			case "Fire Shard Finder":
				result = eMissionType.FireShard_Finder;
				break;
			case "Water Shard Finder":
				result = eMissionType.WaterShard_Finder;
				break;
			case "Nature Shard Finder":
				result = eMissionType.NatureShard_Finder;
				break;
			case "Void Shard Finder":
				result = eMissionType.VoidShard_Finder;
				break;
			case "Arcane Shard Finder":
				result = eMissionType.ArcaneShard_Finder;
				break;
			case "Shard Finder":
				result = eMissionType.Shard_Finder;
				break;
			case "Cartel Resource Finder":
				result = eMissionType.CartelResource_Finder;
				break;
			case "Battle Run":
				result = eMissionType.BattleRun;
				break;
			case "Reputation Finder":
				result = eMissionType.Reputation_Finder;
				break;
			case "Resistance Progress Finder":
				result = eMissionType.ResistanceProgress_Finder;
				break;
			case "Ship Part Finder":
				result = eMissionType.ShipPart_Finder;
				break;
			}
			return result;
		}
	}
}
