using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000899 RID: 2201
	public class StoredCharacterAttributesData
	{
		// Token: 0x060040F5 RID: 16629 RVA: 0x00157BD8 File Offset: 0x00155DD8
		public StoredCharacterAttributesData(Hashtable data)
		{
			this.IsNew = (Dot.Integer("n", data, 0) == 1);
			this.CharacterId = Dot.Integer("c", data, 0);
			this.Region = -1;
			string text = Dot.String("r", data, string.Empty);
			if (!string.IsNullOrEmpty(text) && "DEFAULT" != text)
			{
				try
				{
					int region = Convert.ToInt32(text);
					this.Region = region;
				}
				catch
				{
					DebugSystem.LogWarning("StoredCharacterAttributesData.StoredCharacterAttributesData() : region string could not be converted to a region id");
				}
			}
			this.Position = new Vector3(Dot.Single("x", data, 0f), Dot.Single("y", data, 0f), Dot.Single("z", data, 0f));
		}

		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x060040F6 RID: 16630 RVA: 0x00157CC0 File Offset: 0x00155EC0
		// (set) Token: 0x060040F7 RID: 16631 RVA: 0x00157CC8 File Offset: 0x00155EC8
		public bool IsNew { get; set; }

		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x060040F8 RID: 16632 RVA: 0x00157CD4 File Offset: 0x00155ED4
		// (set) Token: 0x060040F9 RID: 16633 RVA: 0x00157CDC File Offset: 0x00155EDC
		public int CharacterId { get; set; }

		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x060040FA RID: 16634 RVA: 0x00157CE8 File Offset: 0x00155EE8
		// (set) Token: 0x060040FB RID: 16635 RVA: 0x00157CF0 File Offset: 0x00155EF0
		public int Region { get; private set; }

		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x060040FC RID: 16636 RVA: 0x00157CFC File Offset: 0x00155EFC
		// (set) Token: 0x060040FD RID: 16637 RVA: 0x00157D04 File Offset: 0x00155F04
		public Vector3 Position { get; set; }
	}
}
