using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200084D RID: 2125
	public class SpiritRealmNode
	{
		// Token: 0x06003DD9 RID: 15833 RVA: 0x00150A20 File Offset: 0x0014EC20
		public SpiritRealmNode(Hashtable data)
		{
			this.Links = new List<string>();
			this.Id = Dot.String("id", data, string.Empty);
			this.Track = Dot.String("track", data, string.Empty);
			this.Column = Dot.Single("column", data, 0f);
			this.Row = Dot.Single("row", data, 0f);
			this.QuestLineId = Dot.String("questLineId", data, string.Empty);
			this.Icon = Dot.String("icon", data, string.Empty);
			ArrayList arrayList = Dot.Array("links", data, null);
			if (arrayList != null)
			{
				for (int i = 0; i < arrayList.Count; i++)
				{
					this.Links.Add(arrayList[i] as string);
				}
			}
		}

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x06003DDA RID: 15834 RVA: 0x00150B04 File Offset: 0x0014ED04
		// (set) Token: 0x06003DDB RID: 15835 RVA: 0x00150B0C File Offset: 0x0014ED0C
		public string Id { get; private set; }

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x06003DDC RID: 15836 RVA: 0x00150B18 File Offset: 0x0014ED18
		// (set) Token: 0x06003DDD RID: 15837 RVA: 0x00150B20 File Offset: 0x0014ED20
		public string Track { get; private set; }

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x06003DDE RID: 15838 RVA: 0x00150B2C File Offset: 0x0014ED2C
		// (set) Token: 0x06003DDF RID: 15839 RVA: 0x00150B34 File Offset: 0x0014ED34
		public float Column { get; private set; }

		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x06003DE0 RID: 15840 RVA: 0x00150B40 File Offset: 0x0014ED40
		// (set) Token: 0x06003DE1 RID: 15841 RVA: 0x00150B48 File Offset: 0x0014ED48
		public float Row { get; private set; }

		// Token: 0x17000916 RID: 2326
		// (get) Token: 0x06003DE2 RID: 15842 RVA: 0x00150B54 File Offset: 0x0014ED54
		// (set) Token: 0x06003DE3 RID: 15843 RVA: 0x00150B5C File Offset: 0x0014ED5C
		public string QuestLineId { get; private set; }

		// Token: 0x17000917 RID: 2327
		// (get) Token: 0x06003DE4 RID: 15844 RVA: 0x00150B68 File Offset: 0x0014ED68
		// (set) Token: 0x06003DE5 RID: 15845 RVA: 0x00150B70 File Offset: 0x0014ED70
		public List<string> Links { get; private set; }

		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x06003DE6 RID: 15846 RVA: 0x00150B7C File Offset: 0x0014ED7C
		// (set) Token: 0x06003DE7 RID: 15847 RVA: 0x00150B84 File Offset: 0x0014ED84
		public string Icon { get; private set; }

		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x06003DE8 RID: 15848 RVA: 0x00150B90 File Offset: 0x0014ED90
		// (set) Token: 0x06003DE9 RID: 15849 RVA: 0x00150B98 File Offset: 0x0014ED98
		public bool IsStartNode { get; set; }
	}
}
