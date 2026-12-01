using System;

// Token: 0x0200074C RID: 1868
public class CrewSlotGroupController : SlotGroupController<SpiritInstance>
{
	// Token: 0x060036A7 RID: 13991 RVA: 0x00133A50 File Offset: 0x00131C50
	protected override SpiritInstance[] GetSlotContents()
	{
		return null;
	}

	// Token: 0x060036A8 RID: 13992 RVA: 0x00133A54 File Offset: 0x00131C54
	protected override void EquipGearOnSlot(SpiritInstance instance, int slot)
	{
		if (this.inventory != null)
		{
			this.inventory.SelectedSpirit = instance;
		}
	}

	// Token: 0x04003F46 RID: 16198
	public CrewInventory inventory;
}
