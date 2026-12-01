using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000810 RID: 2064
	public class FusionGlobalSettingsFactionReputationData
	{
		// Token: 0x06003BC6 RID: 15302 RVA: 0x0014BD1C File Offset: 0x00149F1C
		public FusionGlobalSettingsFactionReputationData(Hashtable data)
		{
			this.LeaderboardSize = Dot.Integer("leaderboardSize", data, 0);
			this.RankRequirements = new List<FusionGlobalSettingsFactionReputationData.RankRequirement>();
			this.PrimaryFactionCharacterConditions = new Dictionary<string, List<Condition>>();
			ArrayList arrayList = Dot.Array("rankRequirement", data, new ArrayList());
			for (int i = 0; i < arrayList.Count; i++)
			{
				this.RankRequirements.Add(new FusionGlobalSettingsFactionReputationData.RankRequirement((Hashtable)arrayList[i]));
			}
			Hashtable hashtable = Dot.Object("primaryFactionUnlocks", data, new Hashtable());
			foreach (object obj in hashtable)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				List<Condition> list = new List<Condition>();
				this.PrimaryFactionCharacterConditions.Add((string)dictionaryEntry.Key, list);
				ArrayList arrayList2 = Dot.Array("characterConditions", dictionaryEntry.Value, new ArrayList());
				for (int j = 0; j < arrayList2.Count; j++)
				{
					Hashtable hashtable2 = arrayList2[j] as Hashtable;
					if (!string.IsNullOrEmpty((string)hashtable2["value"]))
					{
						list.Add(new Condition(hashtable2));
					}
				}
			}
		}

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x06003BC7 RID: 15303 RVA: 0x0014BE98 File Offset: 0x0014A098
		// (set) Token: 0x06003BC8 RID: 15304 RVA: 0x0014BEA0 File Offset: 0x0014A0A0
		public int LeaderboardSize { get; private set; }

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x06003BC9 RID: 15305 RVA: 0x0014BEAC File Offset: 0x0014A0AC
		// (set) Token: 0x06003BCA RID: 15306 RVA: 0x0014BEB4 File Offset: 0x0014A0B4
		public List<FusionGlobalSettingsFactionReputationData.RankRequirement> RankRequirements { get; private set; }

		// Token: 0x06003BCB RID: 15307 RVA: 0x0014BEC0 File Offset: 0x0014A0C0
		public FusionGlobalSettingsFactionReputationData.eRankType GetRank(int point, int leaderboardRank)
		{
			for (int i = this.RankRequirements.Count - 1; i >= 0; i--)
			{
				FusionGlobalSettingsFactionReputationData.RankRequirement rankRequirement = this.RankRequirements[i];
				bool flag = true;
				int num = rankRequirement.Entries.Count - 1;
				while (num >= 0 && flag)
				{
					FusionGlobalSettingsFactionReputationData.RankRequirementEntry rankRequirementEntry = rankRequirement.Entries[num];
					FusionGlobalSettingsFactionReputationData.eRequirementType type = rankRequirementEntry.type;
					if (type != FusionGlobalSettingsFactionReputationData.eRequirementType.Point)
					{
						if (type == FusionGlobalSettingsFactionReputationData.eRequirementType.LeaderboardRank)
						{
							if (leaderboardRank < 0 || leaderboardRank > rankRequirementEntry.value)
							{
								flag = false;
							}
						}
					}
					else if (point < rankRequirementEntry.value)
					{
						flag = false;
					}
					num--;
				}
				if (flag)
				{
					return rankRequirement.Rank;
				}
			}
			return FusionGlobalSettingsFactionReputationData.eRankType.Joined;
		}

		// Token: 0x06003BCC RID: 15308 RVA: 0x0014BF88 File Offset: 0x0014A188
		public void Dump()
		{
			DebugSystem.Log("LeaderboardSize: " + this.LeaderboardSize, "GlobalSettings", LogType.Log);
			DebugSystem.Log("RankRequirements: ", "GlobalSettings", LogType.Log);
			for (int i = 0; i < this.RankRequirements.Count; i++)
			{
				this.RankRequirements[i].Dump();
			}
		}

		// Token: 0x04004527 RID: 17703
		public Dictionary<string, List<Condition>> PrimaryFactionCharacterConditions;

		// Token: 0x02000811 RID: 2065
		public enum eRankType
		{
			// Token: 0x0400452B RID: 17707
			Unknown = -100,
			// Token: 0x0400452C RID: 17708
			Undiscovered = -1,
			// Token: 0x0400452D RID: 17709
			Joined,
			// Token: 0x0400452E RID: 17710
			Known,
			// Token: 0x0400452F RID: 17711
			Accepted,
			// Token: 0x04004530 RID: 17712
			Trusted,
			// Token: 0x04004531 RID: 17713
			Tier1,
			// Token: 0x04004532 RID: 17714
			Tier2,
			// Token: 0x04004533 RID: 17715
			Tier3,
			// Token: 0x04004534 RID: 17716
			Tier4,
			// Token: 0x04004535 RID: 17717
			Tier5
		}

		// Token: 0x02000812 RID: 2066
		public enum eRequirementType
		{
			// Token: 0x04004537 RID: 17719
			Unknown,
			// Token: 0x04004538 RID: 17720
			Point,
			// Token: 0x04004539 RID: 17721
			LeaderboardRank
		}

		// Token: 0x02000813 RID: 2067
		public class RankRequirementEntry
		{
			// Token: 0x06003BCD RID: 15309 RVA: 0x0014BFF4 File Offset: 0x0014A1F4
			public RankRequirementEntry(FusionGlobalSettingsFactionReputationData.eRequirementType type, int value)
			{
				this.type = type;
				this.value = value;
			}

			// Token: 0x06003BCE RID: 15310 RVA: 0x0014C00C File Offset: 0x0014A20C
			public void Dump()
			{
				DebugSystem.Log(string.Concat(new object[]
				{
					"type: ",
					this.type,
					" value: ",
					this.value
				}), "GlobalSettings", LogType.Log);
			}

			// Token: 0x0400453A RID: 17722
			public FusionGlobalSettingsFactionReputationData.eRequirementType type;

			// Token: 0x0400453B RID: 17723
			public int value;
		}

		// Token: 0x02000814 RID: 2068
		public class RankRequirement
		{
			// Token: 0x06003BCF RID: 15311 RVA: 0x0014C05C File Offset: 0x0014A25C
			public RankRequirement(Hashtable data)
			{
				this.Rank = Dot.Enum<FusionGlobalSettingsFactionReputationData.eRankType>("name", data, FusionGlobalSettingsFactionReputationData.eRankType.Unknown);
				this.Entries = new List<FusionGlobalSettingsFactionReputationData.RankRequirementEntry>();
				int num = Dot.Integer("point", data, -1);
				if (num >= 0)
				{
					this.Entries.Add(new FusionGlobalSettingsFactionReputationData.RankRequirementEntry(FusionGlobalSettingsFactionReputationData.eRequirementType.Point, num));
				}
				num = Dot.Integer("leaderboardRank", data, -1);
				if (num >= 0)
				{
					this.Entries.Add(new FusionGlobalSettingsFactionReputationData.RankRequirementEntry(FusionGlobalSettingsFactionReputationData.eRequirementType.LeaderboardRank, num));
				}
			}

			// Token: 0x1700082F RID: 2095
			// (get) Token: 0x06003BD0 RID: 15312 RVA: 0x0014C0DC File Offset: 0x0014A2DC
			// (set) Token: 0x06003BD1 RID: 15313 RVA: 0x0014C0E4 File Offset: 0x0014A2E4
			public FusionGlobalSettingsFactionReputationData.eRankType Rank { get; private set; }

			// Token: 0x17000830 RID: 2096
			// (get) Token: 0x06003BD2 RID: 15314 RVA: 0x0014C0F0 File Offset: 0x0014A2F0
			// (set) Token: 0x06003BD3 RID: 15315 RVA: 0x0014C0F8 File Offset: 0x0014A2F8
			public List<FusionGlobalSettingsFactionReputationData.RankRequirementEntry> Entries { get; private set; }

			// Token: 0x06003BD4 RID: 15316 RVA: 0x0014C104 File Offset: 0x0014A304
			public void Dump()
			{
				DebugSystem.Log("Rank: " + this.Rank + " requirements: ", "GlobalSettings", LogType.Log);
				for (int i = 0; i < this.Entries.Count; i++)
				{
					this.Entries[i].Dump();
				}
			}
		}
	}
}
