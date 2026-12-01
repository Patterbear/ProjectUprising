using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020005A9 RID: 1449
	public class SkillTreeLayoutTile
	{
		// Token: 0x06002808 RID: 10248 RVA: 0x000A2FC8 File Offset: 0x000A11C8
		public SkillTreeLayoutTile(Hashtable data = null)
		{
			this.walkable = Dot.Bool("walkable", data, false);
			this.disableDiagonal = Dot.Bool("toggleDiagonal", data, false);
			this.nodeId = Dot.String("node", data, string.Empty);
		}

		// Token: 0x04001899 RID: 6297
		public bool walkable;

		// Token: 0x0400189A RID: 6298
		public bool disableDiagonal;

		// Token: 0x0400189B RID: 6299
		public string nodeId;
	}
}
