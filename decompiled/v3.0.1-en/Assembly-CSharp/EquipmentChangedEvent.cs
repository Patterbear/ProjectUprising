using System;

// Token: 0x020003BC RID: 956
public class EquipmentChangedEvent : GameEvent
{
	// Token: 0x060020AE RID: 8366 RVA: 0x000CFC1C File Offset: 0x000CDE1C
	public EquipmentChangedEvent(bool isEquip, Equipment.eSlot inSlot)
	{
		this.isEquip = isEquip;
		this.inSlot = inSlot;
	}

	// Token: 0x040018E9 RID: 6377
	public bool isEquip;

	// Token: 0x040018EA RID: 6378
	public Equipment.eSlot inSlot;
}
