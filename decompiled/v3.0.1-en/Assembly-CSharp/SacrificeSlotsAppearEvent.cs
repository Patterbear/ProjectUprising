using System;
using UnityEngine;

// Token: 0x02000415 RID: 1045
[VisibleAtDesignLevel]
public class SacrificeSlotsAppearEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x060021CD RID: 8653 RVA: 0x000D0FDC File Offset: 0x000CF1DC
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[0];
	}

	// Token: 0x060021CE RID: 8654 RVA: 0x000D0FE4 File Offset: 0x000CF1E4
	public void UpdateFsmEventData()
	{
	}
}
