using System;

// Token: 0x02000A6B RID: 2667
public class SpiritMissionSlotGroupUIComponent : SlotGroupController<SpiritInstance>
{
	// Token: 0x140000E0 RID: 224
	// (add) Token: 0x060051E5 RID: 20965 RVA: 0x001A5B90 File Offset: 0x001A3D90
	// (remove) Token: 0x060051E6 RID: 20966 RVA: 0x001A5BAC File Offset: 0x001A3DAC
	public event SpiritMissionSlotGroupUIComponent.SpiritEquippedHandler OnSpiritEquipped;

	// Token: 0x060051E7 RID: 20967 RVA: 0x001A5BC8 File Offset: 0x001A3DC8
	protected override void Awake()
	{
		base.Awake();
		base.MainDisplayMode = eGearDisplayMode.SpiritMissionListScreen;
		this._chosenSpirits = new SpiritInstance[this.slots.Length];
	}

	// Token: 0x060051E8 RID: 20968 RVA: 0x001A5BEC File Offset: 0x001A3DEC
	public void ToggleToObserve()
	{
		base.MainDisplayMode = eGearDisplayMode.SpiritMissionViewScreen;
		this.UpdateSlots();
	}

	// Token: 0x060051E9 RID: 20969 RVA: 0x001A5BFC File Offset: 0x001A3DFC
	public void ToggleToEdit()
	{
		base.MainDisplayMode = eGearDisplayMode.SpiritMissionListScreen;
		this.UpdateSlots();
	}

	// Token: 0x060051EA RID: 20970 RVA: 0x001A5C0C File Offset: 0x001A3E0C
	public void SetSlotCount(int count)
	{
		for (int i = count; i < this.slots.Length; i++)
		{
			this.slots[i].gameObject.SetActive(false);
		}
	}

	// Token: 0x060051EB RID: 20971 RVA: 0x001A5C48 File Offset: 0x001A3E48
	public void AssignSpiritToSlot(SpiritInstance instance, int slot)
	{
		this.EquipToSlot(instance, slot);
	}

	// Token: 0x060051EC RID: 20972 RVA: 0x001A5C54 File Offset: 0x001A3E54
	protected override void EquipGearOnSlot(SpiritInstance instance, int slot)
	{
		if (instance != null && instance.IsOnMission)
		{
			return;
		}
		this.EquipToSlot(instance, slot);
	}

	// Token: 0x060051ED RID: 20973 RVA: 0x001A5C70 File Offset: 0x001A3E70
	protected override SpiritInstance[] GetSlotContents()
	{
		return this._chosenSpirits;
	}

	// Token: 0x060051EE RID: 20974 RVA: 0x001A5C78 File Offset: 0x001A3E78
	private void EquipToSlot(SpiritInstance instance, int slot)
	{
		if (instance != null)
		{
			for (int i = 0; i < this.slots.Length; i++)
			{
				if (this.slots[i].GearInstance == instance)
				{
					this.EquipGearOnSlot(null, i);
					break;
				}
			}
		}
		this._chosenSpirits[slot] = instance;
		this.UpdateSlots();
		if (this.OnSpiritEquipped != null)
		{
			this.OnSpiritEquipped(instance);
		}
		if (instance != null)
		{
			EventManager.instance.Raise(new TutorialEvent(eTutorialEventType.CrewAssignedToRun));
		}
	}

	// Token: 0x0400566D RID: 22125
	private SpiritInstance[] _chosenSpirits;

	// Token: 0x02000BAE RID: 2990
	// (Invoke) Token: 0x060059F4 RID: 23028
	public delegate void SpiritEquippedHandler(SpiritInstance spirit);
}
