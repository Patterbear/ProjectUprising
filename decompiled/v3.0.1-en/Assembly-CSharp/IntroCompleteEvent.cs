using System;
using UnityEngine;

// Token: 0x020003D9 RID: 985
[ConditionEvent("Dungeon Start")]
[VisibleAtDesignLevel]
public class IntroCompleteEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x06002123 RID: 8483 RVA: 0x000D053C File Offset: 0x000CE73C
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[0];
	}

	// Token: 0x06002124 RID: 8484 RVA: 0x000D0544 File Offset: 0x000CE744
	public void UpdateFsmEventData()
	{
	}
}
