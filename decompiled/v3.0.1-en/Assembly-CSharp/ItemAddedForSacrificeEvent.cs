using System;
using UnityEngine;

// Token: 0x02000410 RID: 1040
[VisibleAtDesignLevel]
public class ItemAddedForSacrificeEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x060021BC RID: 8636 RVA: 0x000D0F60 File Offset: 0x000CF160
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[0];
	}

	// Token: 0x060021BD RID: 8637 RVA: 0x000D0F68 File Offset: 0x000CF168
	public void UpdateFsmEventData()
	{
	}
}
