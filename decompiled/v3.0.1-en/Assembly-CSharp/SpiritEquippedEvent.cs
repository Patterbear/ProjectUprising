using System;
using UnityEngine;

// Token: 0x0200041C RID: 1052
[VisibleAtDesignLevel]
public class SpiritEquippedEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x060021E1 RID: 8673 RVA: 0x000D1080 File Offset: 0x000CF280
	public SpiritEquippedEvent(SpiritInstance instance, eSpiritEquipSlotType slot)
	{
		this.SpiritInstance = instance;
		this.SpiritSlot = slot;
	}

	// Token: 0x170004BF RID: 1215
	// (get) Token: 0x060021E2 RID: 8674 RVA: 0x000D1098 File Offset: 0x000CF298
	// (set) Token: 0x060021E3 RID: 8675 RVA: 0x000D10A0 File Offset: 0x000CF2A0
	public SpiritInstance SpiritInstance { get; private set; }

	// Token: 0x170004C0 RID: 1216
	// (get) Token: 0x060021E4 RID: 8676 RVA: 0x000D10AC File Offset: 0x000CF2AC
	// (set) Token: 0x060021E5 RID: 8677 RVA: 0x000D10B4 File Offset: 0x000CF2B4
	public eSpiritEquipSlotType SpiritSlot { get; private set; }

	// Token: 0x060021E6 RID: 8678 RVA: 0x000D10C0 File Offset: 0x000CF2C0
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[0];
	}

	// Token: 0x060021E7 RID: 8679 RVA: 0x000D10C8 File Offset: 0x000CF2C8
	public void UpdateFsmEventData()
	{
	}
}
