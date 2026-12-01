using System;

// Token: 0x02000425 RID: 1061
public class InventoryOpenedEvent : GameEvent
{
	// Token: 0x060021FC RID: 8700 RVA: 0x000D1194 File Offset: 0x000CF394
	public InventoryOpenedEvent(InventoryOpenedEvent.eInventoryType type)
	{
		this.InventoryType = type;
	}

	// Token: 0x170004C4 RID: 1220
	// (get) Token: 0x060021FD RID: 8701 RVA: 0x000D11A4 File Offset: 0x000CF3A4
	// (set) Token: 0x060021FE RID: 8702 RVA: 0x000D11AC File Offset: 0x000CF3AC
	public InventoryOpenedEvent.eInventoryType InventoryType { get; set; }

	// Token: 0x02000426 RID: 1062
	public enum eInventoryType
	{
		// Token: 0x040019AA RID: 6570
		Items,
		// Token: 0x040019AB RID: 6571
		Spirits
	}
}
