using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200080D RID: 2061
	public class FusionFactionRepRecordData : GameEvent
	{
		// Token: 0x06003B91 RID: 15249 RVA: 0x0014B870 File Offset: 0x00149A70
		public FusionFactionRepRecordData(int characterId, Hashtable factionRepRecord)
		{
			this.CharacterId = characterId;
			this.NewFactionRepRecord = factionRepRecord;
		}

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x06003B92 RID: 15250 RVA: 0x0014B888 File Offset: 0x00149A88
		// (set) Token: 0x06003B93 RID: 15251 RVA: 0x0014B890 File Offset: 0x00149A90
		public int CharacterId { get; private set; }

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x06003B94 RID: 15252 RVA: 0x0014B89C File Offset: 0x00149A9C
		// (set) Token: 0x06003B95 RID: 15253 RVA: 0x0014B8A4 File Offset: 0x00149AA4
		public Hashtable NewFactionRepRecord { get; private set; }
	}
}
