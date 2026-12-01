using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000851 RID: 2129
	public class GuildActivityData
	{
		// Token: 0x06003E15 RID: 15893 RVA: 0x00150EEC File Offset: 0x0014F0EC
		public GuildActivityData(Hashtable data)
		{
			this.Action = Dot.Enum<GuildActivityData.eActivityType>("action", data, GuildActivityData.eActivityType.Unknown);
			ArrayList arrayList = Dot.Array("data", data, null);
			this.Data = new List<string>();
			if (arrayList != null)
			{
				for (int i = 0; i < arrayList.Count; i++)
				{
					if (arrayList[i] == null)
					{
						arrayList[i] = string.Empty;
					}
					this.Data.Add(arrayList[i].ToString());
				}
			}
			this.Timestamp = Dot.Integer("ts", data, 0);
		}

		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x06003E16 RID: 15894 RVA: 0x00150F88 File Offset: 0x0014F188
		// (set) Token: 0x06003E17 RID: 15895 RVA: 0x00150F90 File Offset: 0x0014F190
		public GuildActivityData.eActivityType Action { get; set; }

		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x06003E18 RID: 15896 RVA: 0x00150F9C File Offset: 0x0014F19C
		// (set) Token: 0x06003E19 RID: 15897 RVA: 0x00150FA4 File Offset: 0x0014F1A4
		public List<string> Data { get; set; }

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x06003E1A RID: 15898 RVA: 0x00150FB0 File Offset: 0x0014F1B0
		// (set) Token: 0x06003E1B RID: 15899 RVA: 0x00150FB8 File Offset: 0x0014F1B8
		public int Timestamp { get; set; }

		// Token: 0x06003E1C RID: 15900 RVA: 0x00150FC4 File Offset: 0x0014F1C4
		public string ToLocalizedString()
		{
			if (this.Action != GuildActivityData.eActivityType.Promoted)
			{
				return string.Format(GlobalStringData.GetLocalizedString("ID_UI_Guild_Activity_" + this.Action, true), this.Data.ToArray());
			}
			GuildMemberData.eRoleType role = (GuildMemberData.eRoleType)((int)Enum.Parse(typeof(GuildMemberData.eRoleType), this.Data[1]));
			return string.Format(GlobalStringData.GetLocalizedString("ID_UI_Guild_Activity_" + this.Action, true), this.Data[0], GlobalStringData.GetLocalizedString(role.GetRoleName(), true));
		}

		// Token: 0x02000852 RID: 2130
		public enum eActivityType
		{
			// Token: 0x040046AA RID: 18090
			Unknown,
			// Token: 0x040046AB RID: 18091
			Joined,
			// Token: 0x040046AC RID: 18092
			Promoted,
			// Token: 0x040046AD RID: 18093
			Kicked,
			// Token: 0x040046AE RID: 18094
			Left,
			// Token: 0x040046AF RID: 18095
			RankUp,
			// Token: 0x040046B0 RID: 18096
			ApplicationCountChanged,
			// Token: 0x040046B1 RID: 18097
			StatsChanged,
			// Token: 0x040046B2 RID: 18098
			MemberCharacterChanged
		}
	}
}
