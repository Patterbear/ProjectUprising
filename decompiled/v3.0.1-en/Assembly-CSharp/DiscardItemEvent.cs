using System;
using UnityEngine;

// Token: 0x0200040B RID: 1035
[VisibleAtDesignLevel]
public class DiscardItemEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x060021AF RID: 8623 RVA: 0x000D0F0C File Offset: 0x000CF10C
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[0];
	}

	// Token: 0x060021B0 RID: 8624 RVA: 0x000D0F14 File Offset: 0x000CF114
	public void UpdateFsmEventData()
	{
	}
}
