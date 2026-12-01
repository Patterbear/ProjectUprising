using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000853 RID: 2131
	public class GuildApplicationsData
	{
		// Token: 0x06003E1D RID: 15901 RVA: 0x00151064 File Offset: 0x0014F264
		public GuildApplicationsData(Hashtable data)
		{
			ArrayList arrayList = Dot.Array("members", data, null);
			if (arrayList == null)
			{
				arrayList = new ArrayList();
			}
			this.Members = new List<GuildMemberData>();
			for (int i = 0; i < arrayList.Count; i++)
			{
				this.Members.Add(new GuildMemberData((Hashtable)arrayList[i]));
			}
		}

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x06003E1E RID: 15902 RVA: 0x001510D0 File Offset: 0x0014F2D0
		// (set) Token: 0x06003E1F RID: 15903 RVA: 0x001510D8 File Offset: 0x0014F2D8
		public List<GuildMemberData> Members { get; set; }
	}
}
