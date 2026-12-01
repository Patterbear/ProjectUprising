using System;
using UnityEngine;

// Token: 0x0200041E RID: 1054
[VisibleAtDesignLevel]
public class StartQuestLineEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x060021EE RID: 8686 RVA: 0x000D1104 File Offset: 0x000CF304
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[0];
	}

	// Token: 0x060021EF RID: 8687 RVA: 0x000D110C File Offset: 0x000CF30C
	public void UpdateFsmEventData()
	{
	}
}
