using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020005A3 RID: 1443
	public struct STNodeLevelRef : Dot.IDotListItem
	{
		// Token: 0x060027F9 RID: 10233 RVA: 0x000A293C File Offset: 0x000A0B3C
		public STNodeLevelRef(Hashtable data = null)
		{
			this.nodeId = Dot.String("nodeId", data, null);
			if (this.nodeId == null)
			{
				this.nodeId = Dot.String("id", data, string.Empty);
			}
			this.nodeLevel = Dot.Integer("level", data, -1);
			if (this.nodeLevel < 0)
			{
				this.nodeLevel = Dot.Integer("lvl", data, 0);
			}
		}

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x060027FA RID: 10234 RVA: 0x000A29AC File Offset: 0x000A0BAC
		public bool IsValid
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04001875 RID: 6261
		public string nodeId;

		// Token: 0x04001876 RID: 6262
		public int nodeLevel;
	}
}
