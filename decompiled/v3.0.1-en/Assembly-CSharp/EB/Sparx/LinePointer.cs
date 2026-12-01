using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200087B RID: 2171
	public class LinePointer
	{
		// Token: 0x06003FC2 RID: 16322 RVA: 0x00154E1C File Offset: 0x0015301C
		public LinePointer(Hashtable data)
		{
			this.QuestGiverId = Dot.String("questGiverId", data, string.Empty);
			this.DialogueId = Dot.String("dialogueId", data, string.Empty);
		}

		// Token: 0x170009D8 RID: 2520
		// (get) Token: 0x06003FC3 RID: 16323 RVA: 0x00154E5C File Offset: 0x0015305C
		// (set) Token: 0x06003FC4 RID: 16324 RVA: 0x00154E64 File Offset: 0x00153064
		public string Id { get; private set; }

		// Token: 0x170009D9 RID: 2521
		// (get) Token: 0x06003FC5 RID: 16325 RVA: 0x00154E70 File Offset: 0x00153070
		// (set) Token: 0x06003FC6 RID: 16326 RVA: 0x00154E78 File Offset: 0x00153078
		public string QuestGiverId { get; private set; }

		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x06003FC7 RID: 16327 RVA: 0x00154E84 File Offset: 0x00153084
		// (set) Token: 0x06003FC8 RID: 16328 RVA: 0x00154E8C File Offset: 0x0015308C
		public string DialogueId { get; private set; }
	}
}
