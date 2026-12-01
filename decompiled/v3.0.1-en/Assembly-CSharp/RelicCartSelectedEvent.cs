using System;
using UnityEngine;

// Token: 0x02000414 RID: 1044
[VisibleAtDesignLevel]
public class RelicCartSelectedEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x060021CA RID: 8650 RVA: 0x000D0FC8 File Offset: 0x000CF1C8
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[0];
	}

	// Token: 0x060021CB RID: 8651 RVA: 0x000D0FD0 File Offset: 0x000CF1D0
	public void UpdateFsmEventData()
	{
	}
}
