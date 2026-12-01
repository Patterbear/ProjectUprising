using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020004F6 RID: 1270
	public class AllianceMember
	{
		// Token: 0x060020B3 RID: 8371 RVA: 0x00084BEC File Offset: 0x00082DEC
		public AllianceMember(Hashtable data)
		{
			this.ParseData(data);
		}

		// Token: 0x060020B4 RID: 8372 RVA: 0x00084BFC File Offset: 0x00082DFC
		public void ParseData(Hashtable data)
		{
			this.entitlements = new List<string>();
			this.stats = new Dictionary<string, AllianceStatValue>();
			if (data != null)
			{
				this.uid = new Id(Dot.Find("uid", data));
				this.name = Dot.String("name", data, string.Empty);
				this.rank = Dot.String("rank", data, string.Empty);
				this.lastLogin = Dot.Integer("login_time_last", data, 0);
				this.joinTime = Dot.Integer("time_join", data, 0);
				Hashtable hashtable = Dot.Object("stats", data, null);
				if (hashtable != null)
				{
					foreach (object obj in hashtable)
					{
						string key = ((DictionaryEntry)obj).Key as string;
						this.stats[key] = new AllianceStatValue(hashtable, key);
					}
				}
			}
		}

		// Token: 0x060020B5 RID: 8373 RVA: 0x00084D18 File Offset: 0x00082F18
		public void SetRankData(AllianceRank rankData)
		{
			if (rankData != null)
			{
				this.entitlements = rankData.entitlements;
			}
		}

		// Token: 0x060020B6 RID: 8374 RVA: 0x00084D2C File Offset: 0x00082F2C
		public bool HasEntitlement(string entitlement)
		{
			for (int i = 0; i < this.entitlements.Count; i++)
			{
				if (this.entitlements[i] == entitlement)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060020B7 RID: 8375 RVA: 0x00084D70 File Offset: 0x00082F70
		public int GetLevel()
		{
			if (this.stats.ContainsKey("lvl"))
			{
				return this.stats["lvl"].intValue;
			}
			return 1;
		}

		// Token: 0x060020B8 RID: 8376 RVA: 0x00084DAC File Offset: 0x00082FAC
		public bool IsLocal()
		{
			return this.uid == Hub.Instance.LoginManager.LocalUserId;
		}

		// Token: 0x060020B9 RID: 8377 RVA: 0x00084DD4 File Offset: 0x00082FD4
		public bool IsOwner()
		{
			return this.HasEntitlement("ownership");
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x060020BA RID: 8378 RVA: 0x00084DE4 File Offset: 0x00082FE4
		// (set) Token: 0x060020BB RID: 8379 RVA: 0x00084DEC File Offset: 0x00082FEC
		public Id uid { get; private set; }

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x060020BC RID: 8380 RVA: 0x00084DF8 File Offset: 0x00082FF8
		// (set) Token: 0x060020BD RID: 8381 RVA: 0x00084E00 File Offset: 0x00083000
		public string name { get; private set; }

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x060020BE RID: 8382 RVA: 0x00084E0C File Offset: 0x0008300C
		// (set) Token: 0x060020BF RID: 8383 RVA: 0x00084E14 File Offset: 0x00083014
		public string rank { get; private set; }

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x060020C0 RID: 8384 RVA: 0x00084E20 File Offset: 0x00083020
		// (set) Token: 0x060020C1 RID: 8385 RVA: 0x00084E28 File Offset: 0x00083028
		public int lastLogin { get; private set; }

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x060020C2 RID: 8386 RVA: 0x00084E34 File Offset: 0x00083034
		// (set) Token: 0x060020C3 RID: 8387 RVA: 0x00084E3C File Offset: 0x0008303C
		public int joinTime { get; private set; }

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x060020C4 RID: 8388 RVA: 0x00084E48 File Offset: 0x00083048
		// (set) Token: 0x060020C5 RID: 8389 RVA: 0x00084E50 File Offset: 0x00083050
		public List<string> entitlements { get; private set; }

		// Token: 0x040014E0 RID: 5344
		public Dictionary<string, AllianceStatValue> stats;
	}
}
