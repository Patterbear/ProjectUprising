using System;
using UnityEngine;

// Token: 0x02000419 RID: 1049
[VisibleAtDesignLevel]
public class SellItemEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x060021D9 RID: 8665 RVA: 0x000D104C File Offset: 0x000CF24C
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[0];
	}

	// Token: 0x060021DA RID: 8666 RVA: 0x000D1054 File Offset: 0x000CF254
	public void UpdateFsmEventData()
	{
	}
}
