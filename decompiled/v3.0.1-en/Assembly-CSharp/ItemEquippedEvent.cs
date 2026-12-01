using System;
using UnityEngine;

// Token: 0x02000411 RID: 1041
[VisibleAtDesignLevel]
public class ItemEquippedEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x060021BE RID: 8638 RVA: 0x000D0F6C File Offset: 0x000CF16C
	public ItemEquippedEvent(ItemInstance instance)
	{
		this.ItemInstance = instance;
	}

	// Token: 0x170004BC RID: 1212
	// (get) Token: 0x060021BF RID: 8639 RVA: 0x000D0F7C File Offset: 0x000CF17C
	// (set) Token: 0x060021C0 RID: 8640 RVA: 0x000D0F84 File Offset: 0x000CF184
	public ItemInstance ItemInstance { get; private set; }

	// Token: 0x060021C1 RID: 8641 RVA: 0x000D0F90 File Offset: 0x000CF190
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[0];
	}

	// Token: 0x060021C2 RID: 8642 RVA: 0x000D0F98 File Offset: 0x000CF198
	public void UpdateFsmEventData()
	{
	}
}
