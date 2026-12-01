using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200087D RID: 2173
	public class BeatTask : TaskBase
	{
		// Token: 0x06004004 RID: 16388 RVA: 0x00155630 File Offset: 0x00153830
		public BeatTask(Hashtable data, QuestLine line = null) : base(data, line)
		{
			this.PathXpRequiredToUnlock = Dot.Integer("xpRequiredToUnlock", data, 0);
			this.PathDisplayNameOverride = Dot.String("lineDisplayNameOverride", data, string.Empty);
			this.DungeonLevelOverride = Dot.Integer("dungeonLevelOverride", data, -1);
		}

		// Token: 0x170009F8 RID: 2552
		// (get) Token: 0x06004005 RID: 16389 RVA: 0x00155680 File Offset: 0x00153880
		// (set) Token: 0x06004006 RID: 16390 RVA: 0x00155688 File Offset: 0x00153888
		public int PathXpRequiredToUnlock { get; private set; }

		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x06004007 RID: 16391 RVA: 0x00155694 File Offset: 0x00153894
		// (set) Token: 0x06004008 RID: 16392 RVA: 0x0015569C File Offset: 0x0015389C
		public string PathDisplayNameOverride { get; private set; }

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x06004009 RID: 16393 RVA: 0x001556A8 File Offset: 0x001538A8
		// (set) Token: 0x0600400A RID: 16394 RVA: 0x001556B0 File Offset: 0x001538B0
		public string Layout { get; private set; }

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x0600400B RID: 16395 RVA: 0x001556BC File Offset: 0x001538BC
		// (set) Token: 0x0600400C RID: 16396 RVA: 0x001556C4 File Offset: 0x001538C4
		public int DungeonLevelOverride { get; private set; }
	}
}
