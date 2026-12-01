using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000856 RID: 2134
	public class GuildData
	{
		// Token: 0x06003E36 RID: 15926 RVA: 0x001512D0 File Offset: 0x0014F4D0
		public GuildData(Hashtable data)
		{
			this.Id = Dot.String("_id", data, string.Empty);
			this.Name = Dot.String("name", data, string.Empty);
			this.Emblem = Dot.Object("emblem", data, null);
			this.MemberCount = Dot.Integer("memberCount", data, 0);
			Hashtable hashtable = Dot.Object("majordomo", data, null);
			if (hashtable != null)
			{
				this.MajordomoName = Dot.String("name", hashtable, string.Empty);
				this.MajordomoTarget = Dot.String("target", hashtable, string.Empty);
				this.MajordomoTargetOld = Dot.String("targetOld", hashtable, string.Empty);
				this.MajordomoTargetUpdated = Dot.Integer("targetUpdated", hashtable, 0);
			}
			else
			{
				this.MajordomoName = string.Empty;
				this.MajordomoTarget = string.Empty;
				this.MajordomoTargetOld = string.Empty;
				this.MajordomoTargetUpdated = 0;
			}
			if (this.Emblem == null)
			{
				this.Emblem = new Hashtable();
			}
			this.RecruitmentType = Dot.Enum<GuildData.eRecruitmentType>("recruitment", data, GuildData.eRecruitmentType.Unknown);
			this.Description = Dot.String("description", data, string.Empty);
			this.Rank = Dot.Integer("rank", data, 1);
			this.XP = Dot.Integer("xp", data, 0);
			ArrayList arrayList = Dot.Array("members", data, null);
			if (arrayList == null)
			{
				arrayList = new ArrayList();
			}
			this.Members = new List<GuildMemberData>();
			for (int i = 0; i < arrayList.Count; i++)
			{
				GuildMemberData guildMemberData = new GuildMemberData((Hashtable)arrayList[i]);
				guildMemberData.Guild = this;
				this.Members.Add(guildMemberData);
			}
			int num = Dot.Integer("activityLogsIndex", data, -1);
			ArrayList arrayList2 = Dot.Array("activityLogs", data, null);
			this.ActivityLogs = new List<GuildActivityData>();
			if (arrayList2 != null && num >= 0)
			{
				for (int j = 1; j <= arrayList2.Count; j++)
				{
					this.ActivityLogs.Add(new GuildActivityData((Hashtable)arrayList2[(j + num) % arrayList2.Count]));
				}
			}
		}

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x06003E37 RID: 15927 RVA: 0x00151504 File Offset: 0x0014F704
		// (set) Token: 0x06003E38 RID: 15928 RVA: 0x0015150C File Offset: 0x0014F70C
		public string Id { get; set; }

		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x06003E39 RID: 15929 RVA: 0x00151518 File Offset: 0x0014F718
		// (set) Token: 0x06003E3A RID: 15930 RVA: 0x00151520 File Offset: 0x0014F720
		public string Name { get; set; }

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x06003E3B RID: 15931 RVA: 0x0015152C File Offset: 0x0014F72C
		// (set) Token: 0x06003E3C RID: 15932 RVA: 0x00151534 File Offset: 0x0014F734
		public Hashtable Emblem { get; set; }

		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x06003E3D RID: 15933 RVA: 0x00151540 File Offset: 0x0014F740
		// (set) Token: 0x06003E3E RID: 15934 RVA: 0x00151548 File Offset: 0x0014F748
		public GuildData.eRecruitmentType RecruitmentType { get; set; }

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x06003E3F RID: 15935 RVA: 0x00151554 File Offset: 0x0014F754
		// (set) Token: 0x06003E40 RID: 15936 RVA: 0x0015155C File Offset: 0x0014F75C
		public string Description { get; set; }

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x06003E41 RID: 15937 RVA: 0x00151568 File Offset: 0x0014F768
		// (set) Token: 0x06003E42 RID: 15938 RVA: 0x00151570 File Offset: 0x0014F770
		public int MemberCount { get; set; }

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x06003E43 RID: 15939 RVA: 0x0015157C File Offset: 0x0014F77C
		// (set) Token: 0x06003E44 RID: 15940 RVA: 0x00151584 File Offset: 0x0014F784
		public List<GuildMemberData> Members { get; set; }

		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x06003E45 RID: 15941 RVA: 0x00151590 File Offset: 0x0014F790
		// (set) Token: 0x06003E46 RID: 15942 RVA: 0x00151598 File Offset: 0x0014F798
		public List<GuildActivityData> ActivityLogs { get; set; }

		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x06003E47 RID: 15943 RVA: 0x001515A4 File Offset: 0x0014F7A4
		// (set) Token: 0x06003E48 RID: 15944 RVA: 0x001515AC File Offset: 0x0014F7AC
		public int XP { get; set; }

		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x06003E49 RID: 15945 RVA: 0x001515B8 File Offset: 0x0014F7B8
		// (set) Token: 0x06003E4A RID: 15946 RVA: 0x001515C0 File Offset: 0x0014F7C0
		public int Rank { get; set; }

		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x06003E4B RID: 15947 RVA: 0x001515CC File Offset: 0x0014F7CC
		// (set) Token: 0x06003E4C RID: 15948 RVA: 0x001515D4 File Offset: 0x0014F7D4
		public string MajordomoName { get; set; }

		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x06003E4D RID: 15949 RVA: 0x001515E0 File Offset: 0x0014F7E0
		// (set) Token: 0x06003E4E RID: 15950 RVA: 0x001515E8 File Offset: 0x0014F7E8
		public string MajordomoTarget { get; set; }

		// Token: 0x17000948 RID: 2376
		// (get) Token: 0x06003E4F RID: 15951 RVA: 0x001515F4 File Offset: 0x0014F7F4
		// (set) Token: 0x06003E50 RID: 15952 RVA: 0x001515FC File Offset: 0x0014F7FC
		public string MajordomoTargetOld { get; set; }

		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x06003E51 RID: 15953 RVA: 0x00151608 File Offset: 0x0014F808
		// (set) Token: 0x06003E52 RID: 15954 RVA: 0x00151610 File Offset: 0x0014F810
		public int MajordomoTargetUpdated { get; set; }

		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x06003E53 RID: 15955 RVA: 0x0015161C File Offset: 0x0014F81C
		public int XPSinceLastRank
		{
			get
			{
				return this.XP - Hub.Instance.GetManager<GuildManager>().Config.RankCurve[this.Rank].XpRequired;
			}
		}

		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x06003E54 RID: 15956 RVA: 0x00151654 File Offset: 0x0014F854
		public int XPForNextRank
		{
			get
			{
				if (this.IsRankMax)
				{
					return Hub.Instance.GetManager<GuildManager>().Config.RankCurve[this.Rank].XpRequired;
				}
				return Hub.Instance.GetManager<GuildManager>().Config.RankCurve[this.Rank + 1].XpRequired;
			}
		}

		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x06003E55 RID: 15957 RVA: 0x001516B8 File Offset: 0x0014F8B8
		public int XPForCurrentRank
		{
			get
			{
				return Hub.Instance.GetManager<GuildManager>().Config.RankCurve[this.Rank].XpRequired;
			}
		}

		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x06003E56 RID: 15958 RVA: 0x001516EC File Offset: 0x0014F8EC
		public bool IsRankMax
		{
			get
			{
				return this.Rank == Hub.Instance.GetManager<GuildManager>().Config.RankCurve.Count - 1;
			}
		}

		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x06003E57 RID: 15959 RVA: 0x0015171C File Offset: 0x0014F91C
		public bool IsJoinable
		{
			get
			{
				return this.RecruitmentType != GuildData.eRecruitmentType.Closed && this.Members.Count < GuildUIController.GuildConfig.MemberLimit;
			}
		}

		// Token: 0x02000857 RID: 2135
		public enum eRecruitmentType
		{
			// Token: 0x040046CD RID: 18125
			Unknown,
			// Token: 0x040046CE RID: 18126
			Open,
			// Token: 0x040046CF RID: 18127
			Restricted,
			// Token: 0x040046D0 RID: 18128
			Closed
		}

		// Token: 0x02000858 RID: 2136
		public enum eMajordomoState
		{
			// Token: 0x040046D2 RID: 18130
			Locked,
			// Token: 0x040046D3 RID: 18131
			Available,
			// Token: 0x040046D4 RID: 18132
			Complete,
			// Token: 0x040046D5 RID: 18133
			SectorBattle,
			// Token: 0x040046D6 RID: 18134
			NoOpportunities,
			// Token: 0x040046D7 RID: 18135
			Started
		}
	}
}
