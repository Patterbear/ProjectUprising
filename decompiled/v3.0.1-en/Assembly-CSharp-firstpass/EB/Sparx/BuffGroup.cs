using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200050B RID: 1291
	public class BuffGroup
	{
		// Token: 0x06002183 RID: 8579 RVA: 0x00088904 File Offset: 0x00086B04
		public BuffGroup(Hashtable data = null)
		{
			if (data != null)
			{
				this.stackable = Dot.Bool("stackable", data, true);
			}
			else
			{
				this.stackable = true;
			}
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06002184 RID: 8580 RVA: 0x0008893C File Offset: 0x00086B3C
		// (set) Token: 0x06002185 RID: 8581 RVA: 0x00088944 File Offset: 0x00086B44
		public bool stackable { get; private set; }
	}
}
