using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020004F8 RID: 1272
	public class AlliancesDB
	{
		// Token: 0x060020F3 RID: 8435 RVA: 0x0008576C File Offset: 0x0008396C
		public AlliancesDB()
		{
			this.searchResults = new List<Alliance>();
			this.recommendedResults = new List<Alliance>();
			this.recommendedExpiry = 0;
			this.cachedResults = new List<Alliance>();
			this.AllianceMinRefreshInterval = 300;
		}

		// Token: 0x060020F4 RID: 8436 RVA: 0x000857B4 File Offset: 0x000839B4
		public void SetRecommendedExpiry(int expiry)
		{
			this.recommendedExpiry = expiry;
		}

		// Token: 0x060020F5 RID: 8437 RVA: 0x000857C0 File Offset: 0x000839C0
		public void SetCurrentAlliance(Hashtable data, bool keepExistingMembers = false)
		{
			if (Alliance.IsValid(data))
			{
				List<AllianceMember> list = (this.currentAlliance == null) ? null : this.currentAlliance.members;
				this.currentAlliance = new Alliance(data);
				if (keepExistingMembers && list != null)
				{
					this.currentAlliance.AddExistingMembers(list);
				}
			}
		}

		// Token: 0x060020F6 RID: 8438 RVA: 0x0008581C File Offset: 0x00083A1C
		public bool IsInAlliance()
		{
			return this.currentAlliance != null;
		}

		// Token: 0x060020F7 RID: 8439 RVA: 0x0008582C File Offset: 0x00083A2C
		public Alliance GetAlliance(Id aid)
		{
			if (this.currentAlliance != null && this.currentAlliance.aid == aid)
			{
				return this.currentAlliance;
			}
			for (int i = 0; i < this.searchResults.Count; i++)
			{
				if (this.searchResults[i].aid == aid)
				{
					return this.searchResults[i];
				}
			}
			for (int j = 0; j < this.recommendedResults.Count; j++)
			{
				if (this.recommendedResults[j].aid == aid)
				{
					return this.recommendedResults[j];
				}
			}
			for (int k = 0; k < this.cachedResults.Count; k++)
			{
				if (this.cachedResults[k].aid == aid)
				{
					return this.cachedResults[k];
				}
			}
			return null;
		}

		// Token: 0x060020F8 RID: 8440 RVA: 0x00085934 File Offset: 0x00083B34
		public void SetAlliance(Hashtable alliance, ArrayList members)
		{
			if (Alliance.IsValid(alliance))
			{
				Alliance alliance2 = new Alliance(alliance);
				for (int i = 0; i < this.searchResults.Count; i++)
				{
					if (this.searchResults[i].aid == alliance2.aid)
					{
						this.searchResults[i].Parse(alliance);
						if (members != null)
						{
							this.searchResults[i].AddMembers(members);
						}
						break;
					}
				}
				for (int j = 0; j < this.recommendedResults.Count; j++)
				{
					if (this.recommendedResults[j].aid == alliance2.aid)
					{
						this.recommendedResults[j].Parse(alliance);
						if (members != null)
						{
							this.recommendedResults[j].AddMembers(members);
						}
						break;
					}
				}
				for (int k = 0; k < this.cachedResults.Count; k++)
				{
					if (this.cachedResults[k].aid == alliance2.aid)
					{
						this.cachedResults[k].Parse(alliance);
						if (members != null)
						{
							this.cachedResults[k].AddMembers(members);
						}
						break;
					}
				}
				this.cachedResults.Add(new Alliance(alliance));
				if (members != null)
				{
					this.cachedResults[this.cachedResults.Count - 1].AddMembers(members);
				}
			}
		}

		// Token: 0x060020F9 RID: 8441 RVA: 0x00085ACC File Offset: 0x00083CCC
		public void ClearAlliance()
		{
			this.currentAlliance = null;
		}

		// Token: 0x060020FA RID: 8442 RVA: 0x00085AD8 File Offset: 0x00083CD8
		public void SetConfig(Hashtable data, Hashtable setData)
		{
			this.config = new AlliancesConfig(data, setData);
		}

		// Token: 0x060020FB RID: 8443 RVA: 0x00085AE8 File Offset: 0x00083CE8
		public void ApplyRanks()
		{
			this.ApplyRanks(this.currentAlliance);
			for (int i = 0; i < this.searchResults.Count; i++)
			{
				this.ApplyRanks(this.searchResults[i]);
			}
			for (int j = 0; j < this.recommendedResults.Count; j++)
			{
				this.ApplyRanks(this.recommendedResults[j]);
			}
			for (int k = 0; k < this.cachedResults.Count; k++)
			{
				this.ApplyRanks(this.cachedResults[k]);
			}
		}

		// Token: 0x060020FC RID: 8444 RVA: 0x00085B8C File Offset: 0x00083D8C
		private void ApplyRanks(Alliance a)
		{
			if (a != null && a.members != null)
			{
				for (int i = 0; i < a.members.Count; i++)
				{
					AllianceRank rank = this.GetRank(a.members[i].rank);
					a.members[i].SetRankData(rank);
				}
			}
		}

		// Token: 0x060020FD RID: 8445 RVA: 0x00085BF0 File Offset: 0x00083DF0
		public AllianceRank GetRank(string name)
		{
			if (this.config != null)
			{
				for (int i = 0; i < this.config.ranks.Count; i++)
				{
					if (this.config.ranks[i].name == name)
					{
						return this.config.ranks[i];
					}
				}
			}
			return null;
		}

		// Token: 0x060020FE RID: 8446 RVA: 0x00085C60 File Offset: 0x00083E60
		public AllianceRank GetNextRank(AllianceRank currentRank)
		{
			if (this.config != null)
			{
				AllianceRank allianceRank = null;
				foreach (AllianceRank allianceRank2 in this.config.ranks)
				{
					if (allianceRank2.value > currentRank.value && (allianceRank == null || allianceRank.value > allianceRank2.value))
					{
						allianceRank = allianceRank2;
					}
				}
				return allianceRank;
			}
			return null;
		}

		// Token: 0x060020FF RID: 8447 RVA: 0x00085D00 File Offset: 0x00083F00
		public AllianceRank GetPreviousRank(AllianceRank currentRank)
		{
			if (this.config != null)
			{
				AllianceRank allianceRank = null;
				foreach (AllianceRank allianceRank2 in this.config.ranks)
				{
					if (allianceRank2.value < currentRank.value && (allianceRank == null || allianceRank.value < allianceRank2.value))
					{
						allianceRank = allianceRank2;
					}
				}
				return allianceRank;
			}
			return null;
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06002100 RID: 8448 RVA: 0x00085DA0 File Offset: 0x00083FA0
		// (set) Token: 0x06002101 RID: 8449 RVA: 0x00085DA8 File Offset: 0x00083FA8
		public Alliance currentAlliance { get; private set; }

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06002102 RID: 8450 RVA: 0x00085DB4 File Offset: 0x00083FB4
		// (set) Token: 0x06002103 RID: 8451 RVA: 0x00085DBC File Offset: 0x00083FBC
		public List<Alliance> searchResults { get; private set; }

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06002104 RID: 8452 RVA: 0x00085DC8 File Offset: 0x00083FC8
		// (set) Token: 0x06002105 RID: 8453 RVA: 0x00085DD0 File Offset: 0x00083FD0
		public List<Alliance> recommendedResults { get; private set; }

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06002106 RID: 8454 RVA: 0x00085DDC File Offset: 0x00083FDC
		// (set) Token: 0x06002107 RID: 8455 RVA: 0x00085DE4 File Offset: 0x00083FE4
		public int recommendedExpiry { get; private set; }

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06002108 RID: 8456 RVA: 0x00085DF0 File Offset: 0x00083FF0
		// (set) Token: 0x06002109 RID: 8457 RVA: 0x00085DF8 File Offset: 0x00083FF8
		public List<Alliance> cachedResults { get; private set; }

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x0600210A RID: 8458 RVA: 0x00085E04 File Offset: 0x00084004
		// (set) Token: 0x0600210B RID: 8459 RVA: 0x00085E0C File Offset: 0x0008400C
		public AlliancesConfig config { get; private set; }

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x0600210C RID: 8460 RVA: 0x00085E18 File Offset: 0x00084018
		// (set) Token: 0x0600210D RID: 8461 RVA: 0x00085E20 File Offset: 0x00084020
		public int AllianceMinRefreshInterval { get; set; }
	}
}
