using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace EB.Sparx
{
	// Token: 0x0200088B RID: 2187
	public class SparxRewardTableData
	{
		// Token: 0x06004083 RID: 16515 RVA: 0x001569E0 File Offset: 0x00154BE0
		public SparxRewardTableData(JsonTextReader jsonTextReader)
		{
			while (jsonTextReader.Read())
			{
				if (jsonTextReader.TokenType == JsonToken.PropertyName)
				{
					jsonTextReader.Read();
					Hashtable data = Response.ParseHashtable(jsonTextReader);
					this.AddRewardTable(data);
				}
				else if (jsonTextReader.TokenType == JsonToken.EndObject)
				{
					break;
				}
			}
		}

		// Token: 0x06004084 RID: 16516 RVA: 0x00156A48 File Offset: 0x00154C48
		private void AddRewardTable(Hashtable data)
		{
			RewardTable rewardTable = new RewardTable(data);
			this.RewardTablesById.Add(rewardTable.Name, rewardTable);
		}

		// Token: 0x06004085 RID: 16517 RVA: 0x00156A70 File Offset: 0x00154C70
		public List<RedeemerItem> GetFirstQualifyingRewardsFor(string rewardTableName)
		{
			if (this.RewardTablesById.ContainsKey(rewardTableName))
			{
				return this.RewardTablesById[rewardTableName].GetFirstQualifyingRewards();
			}
			return null;
		}

		// Token: 0x04004827 RID: 18471
		private Dictionary<string, RewardTable> RewardTablesById = new Dictionary<string, RewardTable>();
	}
}
