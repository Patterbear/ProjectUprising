using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020004F2 RID: 1266
	public class AllianceRank
	{
		// Token: 0x0600206A RID: 8298 RVA: 0x00084240 File Offset: 0x00082440
		public AllianceRank(string name, Hashtable data)
		{
			this.entitlements = new List<string>();
			if (data != null)
			{
				this.name = name;
				this.localizedName = Dot.Loc("loc", data, string.Empty);
				this.value = Dot.Integer("value", data, 0);
				this.max = Dot.Integer("max", data, 1);
				ArrayList arrayList = Dot.Array("entitlements", data, Dot.EmptyArray);
				for (int i = 0; i < arrayList.Count; i++)
				{
					this.entitlements.Add(arrayList[i] as string);
				}
			}
		}

		// Token: 0x0600206B RID: 8299 RVA: 0x000842E4 File Offset: 0x000824E4
		public void setLocalizedName(string locText)
		{
			this.localizedName = locText;
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x0600206C RID: 8300 RVA: 0x000842F0 File Offset: 0x000824F0
		// (set) Token: 0x0600206D RID: 8301 RVA: 0x000842F8 File Offset: 0x000824F8
		public string name { get; private set; }

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x0600206E RID: 8302 RVA: 0x00084304 File Offset: 0x00082504
		// (set) Token: 0x0600206F RID: 8303 RVA: 0x0008430C File Offset: 0x0008250C
		public string localizedName { get; private set; }

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06002070 RID: 8304 RVA: 0x00084318 File Offset: 0x00082518
		// (set) Token: 0x06002071 RID: 8305 RVA: 0x00084320 File Offset: 0x00082520
		public int value { get; private set; }

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06002072 RID: 8306 RVA: 0x0008432C File Offset: 0x0008252C
		// (set) Token: 0x06002073 RID: 8307 RVA: 0x00084334 File Offset: 0x00082534
		public int max { get; private set; }

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06002074 RID: 8308 RVA: 0x00084340 File Offset: 0x00082540
		// (set) Token: 0x06002075 RID: 8309 RVA: 0x00084348 File Offset: 0x00082548
		public List<string> entitlements { get; private set; }
	}
}
