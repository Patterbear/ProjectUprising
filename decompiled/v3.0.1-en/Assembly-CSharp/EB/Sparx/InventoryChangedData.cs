using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000860 RID: 2144
	public class InventoryChangedData
	{
		// Token: 0x06003EA8 RID: 16040 RVA: 0x00151E00 File Offset: 0x00150000
		public InventoryChangedData(int characterId, Hashtable newInventoryRecord, Hashtable newItem, int quantity)
		{
			this.CharacterId = characterId;
			this.NewInventoryRecord = newInventoryRecord;
			this.NewItem = newItem;
			this.Quantity = quantity;
		}

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x06003EA9 RID: 16041 RVA: 0x00151E30 File Offset: 0x00150030
		// (set) Token: 0x06003EAA RID: 16042 RVA: 0x00151E38 File Offset: 0x00150038
		public int CharacterId { get; set; }

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x06003EAB RID: 16043 RVA: 0x00151E44 File Offset: 0x00150044
		// (set) Token: 0x06003EAC RID: 16044 RVA: 0x00151E4C File Offset: 0x0015004C
		public Hashtable NewInventoryRecord { get; set; }

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x06003EAD RID: 16045 RVA: 0x00151E58 File Offset: 0x00150058
		// (set) Token: 0x06003EAE RID: 16046 RVA: 0x00151E60 File Offset: 0x00150060
		public Hashtable NewItem { get; set; }

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x06003EAF RID: 16047 RVA: 0x00151E6C File Offset: 0x0015006C
		// (set) Token: 0x06003EB0 RID: 16048 RVA: 0x00151E74 File Offset: 0x00150074
		public int Quantity { get; set; }
	}
}
