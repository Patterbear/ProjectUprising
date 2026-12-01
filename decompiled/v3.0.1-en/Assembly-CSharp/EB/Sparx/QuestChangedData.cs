using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000831 RID: 2097
	public class QuestChangedData
	{
		// Token: 0x06003CB8 RID: 15544 RVA: 0x0014E60C File Offset: 0x0014C80C
		public QuestChangedData(int characterId, Hashtable questRecord, string questLineId)
		{
			this.CharacterId = characterId;
			this.QuestRecord = questRecord;
			this.QuestLineId = questLineId;
		}

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x06003CB9 RID: 15545 RVA: 0x0014E634 File Offset: 0x0014C834
		// (set) Token: 0x06003CBA RID: 15546 RVA: 0x0014E63C File Offset: 0x0014C83C
		public int CharacterId { get; private set; }

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x06003CBB RID: 15547 RVA: 0x0014E648 File Offset: 0x0014C848
		// (set) Token: 0x06003CBC RID: 15548 RVA: 0x0014E650 File Offset: 0x0014C850
		public Hashtable QuestRecord { get; private set; }

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x06003CBD RID: 15549 RVA: 0x0014E65C File Offset: 0x0014C85C
		// (set) Token: 0x06003CBE RID: 15550 RVA: 0x0014E664 File Offset: 0x0014C864
		public string QuestLineId { get; private set; }
	}
}
