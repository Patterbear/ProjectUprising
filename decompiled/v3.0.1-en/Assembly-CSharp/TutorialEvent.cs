using System;
using UnityEngine;

// Token: 0x02000420 RID: 1056
[VisibleAtDesignLevel]
public class TutorialEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x060021F0 RID: 8688 RVA: 0x000D1110 File Offset: 0x000CF310
	public TutorialEvent(eTutorialEventType eventType)
	{
		this.TutorialEventType = eventType;
	}

	// Token: 0x170004C2 RID: 1218
	// (get) Token: 0x060021F1 RID: 8689 RVA: 0x000D1120 File Offset: 0x000CF320
	// (set) Token: 0x060021F2 RID: 8690 RVA: 0x000D1128 File Offset: 0x000CF328
	public eTutorialEventType TutorialEventType { get; private set; }

	// Token: 0x060021F3 RID: 8691 RVA: 0x000D1134 File Offset: 0x000CF334
	public GameObject[] GetRelevantGameObjects()
	{
		return null;
	}

	// Token: 0x060021F4 RID: 8692 RVA: 0x000D1138 File Offset: 0x000CF338
	public void UpdateFsmEventData()
	{
	}
}
