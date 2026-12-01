using System;
using UnityEngine;

// Token: 0x02000413 RID: 1043
[VisibleAtDesignLevel]
public class RelicCartPlayEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x060021C7 RID: 8647 RVA: 0x000D0FB4 File Offset: 0x000CF1B4
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[0];
	}

	// Token: 0x060021C8 RID: 8648 RVA: 0x000D0FBC File Offset: 0x000CF1BC
	public void UpdateFsmEventData()
	{
	}
}
