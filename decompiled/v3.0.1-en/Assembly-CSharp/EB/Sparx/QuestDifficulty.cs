using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000881 RID: 2177
	public class QuestDifficulty
	{
		// Token: 0x0600402B RID: 16427 RVA: 0x00155AD4 File Offset: 0x00153CD4
		public QuestDifficulty(Hashtable data)
		{
			this.DifficultyType = Dot.Enum<QuestDifficulty.QuestDifficultyType>("difficulty", data, QuestDifficulty.QuestDifficultyType.Unknown);
			this.Xp = Dot.Integer("xp", data, 0);
			this.MetapowerOverride = Dot.Integer("mpOverride", data, 0);
			this.DungeonId = Dot.Integer("dungeonId", data, -1);
			this.StaminaCost = Dot.Integer("stamina", data, -1);
			this._shardId = Dot.Integer("shardType", data, 0);
			this.ShardCost = Dot.Integer("shardCost", data, 0);
			this._rewards = new List<RedeemerItem>();
			ArrayList arrayList = Dot.Array("rewards", data, null);
			if (arrayList != null)
			{
				for (int i = 0; i < arrayList.Count; i++)
				{
					RedeemerItem redeemerItem = Hub.Instance.RedeemerManager.CreateOrFind(arrayList[i] as Hashtable);
					if (redeemerItem.Quantity > 0)
					{
						this._rewards.Add(redeemerItem);
					}
				}
			}
			ArrayList arrayList2 = Dot.Array("questLineProcs", data, new ArrayList());
			this.ProcChances = new List<float>();
			foreach (object obj in arrayList2)
			{
				this.ProcChances.Add(Dot.Single("chance", obj as Hashtable, 0f));
			}
		}

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x0600402C RID: 16428 RVA: 0x00155C64 File Offset: 0x00153E64
		// (set) Token: 0x0600402D RID: 16429 RVA: 0x00155C6C File Offset: 0x00153E6C
		public QuestDifficulty.QuestDifficultyType DifficultyType { get; private set; }

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x0600402E RID: 16430 RVA: 0x00155C78 File Offset: 0x00153E78
		// (set) Token: 0x0600402F RID: 16431 RVA: 0x00155C80 File Offset: 0x00153E80
		public int Xp { get; private set; }

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x06004030 RID: 16432 RVA: 0x00155C8C File Offset: 0x00153E8C
		// (set) Token: 0x06004031 RID: 16433 RVA: 0x00155C94 File Offset: 0x00153E94
		public int DungeonId { get; private set; }

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x06004032 RID: 16434 RVA: 0x00155CA0 File Offset: 0x00153EA0
		// (set) Token: 0x06004033 RID: 16435 RVA: 0x00155CA8 File Offset: 0x00153EA8
		public int StaminaCost { get; private set; }

		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x06004034 RID: 16436 RVA: 0x00155CB4 File Offset: 0x00153EB4
		// (set) Token: 0x06004035 RID: 16437 RVA: 0x00155CBC File Offset: 0x00153EBC
		public int MetapowerOverride { get; set; }

		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x06004036 RID: 16438 RVA: 0x00155CC8 File Offset: 0x00153EC8
		public ShardModel ShardType
		{
			get
			{
				return ShardCatalog.Instance.GetModel(this._shardId);
			}
		}

		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x06004037 RID: 16439 RVA: 0x00155CDC File Offset: 0x00153EDC
		// (set) Token: 0x06004038 RID: 16440 RVA: 0x00155CE4 File Offset: 0x00153EE4
		public int ShardCost { get; private set; }

		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x06004039 RID: 16441 RVA: 0x00155CF0 File Offset: 0x00153EF0
		public List<RedeemerItem> Rewards
		{
			get
			{
				List<RedeemerItem> list = new List<RedeemerItem>();
				for (int i = 0; i < this._rewards.Count; i++)
				{
					RedeemerItem redeemerItem = this._rewards[i];
					if (redeemerItem.GetPrizeType() == PrizeData.PrizeType.RewardTable)
					{
						List<RedeemerItem> firstQualifyingRewardsFor = StoryDataInterface.GetFirstQualifyingRewardsFor(redeemerItem.Data);
						if (firstQualifyingRewardsFor != null)
						{
							list.AddRange(firstQualifyingRewardsFor);
						}
					}
					else
					{
						list.Add(redeemerItem);
					}
				}
				return list;
			}
		}

		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x0600403A RID: 16442 RVA: 0x00155D60 File Offset: 0x00153F60
		// (set) Token: 0x0600403B RID: 16443 RVA: 0x00155D68 File Offset: 0x00153F68
		public List<float> ProcChances { get; private set; }

		// Token: 0x0600403C RID: 16444 RVA: 0x00155D74 File Offset: 0x00153F74
		public static bool IsValidDifficultySetting(QuestDifficulty.QuestDifficultyType inputSetting)
		{
			return inputSetting != QuestDifficulty.QuestDifficultyType.NoneSetting && QuestDifficulty.QuestDifficultyType.Unknown != inputSetting;
		}

		// Token: 0x040047F3 RID: 18419
		private List<RedeemerItem> _rewards;

		// Token: 0x040047F4 RID: 18420
		private int _shardId;

		// Token: 0x02000882 RID: 2178
		public enum QuestDifficultyType
		{
			// Token: 0x040047FD RID: 18429
			Unknown = -1,
			// Token: 0x040047FE RID: 18430
			Easy,
			// Token: 0x040047FF RID: 18431
			Normal,
			// Token: 0x04004800 RID: 18432
			Hard,
			// Token: 0x04004801 RID: 18433
			VeryHard,
			// Token: 0x04004802 RID: 18434
			Master,
			// Token: 0x04004803 RID: 18435
			NoneSetting
		}
	}
}
