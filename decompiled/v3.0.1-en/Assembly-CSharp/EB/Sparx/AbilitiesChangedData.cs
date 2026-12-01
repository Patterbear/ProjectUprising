using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020007FD RID: 2045
	public class AbilitiesChangedData
	{
		// Token: 0x06003AEA RID: 15082 RVA: 0x0014A458 File Offset: 0x00148658
		public AbilitiesChangedData(int characterId, Hashtable newAbilitiesRecord)
		{
			this.CharacterId = characterId;
			this.NewAbilitiesRecord = newAbilitiesRecord;
		}

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x06003AEB RID: 15083 RVA: 0x0014A470 File Offset: 0x00148670
		// (set) Token: 0x06003AEC RID: 15084 RVA: 0x0014A478 File Offset: 0x00148678
		public int CharacterId { get; set; }

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x06003AED RID: 15085 RVA: 0x0014A484 File Offset: 0x00148684
		// (set) Token: 0x06003AEE RID: 15086 RVA: 0x0014A48C File Offset: 0x0014868C
		public Hashtable NewAbilitiesRecord { get; set; }
	}
}
