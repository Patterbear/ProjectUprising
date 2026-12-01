using System;
using UnityEngine;

// Token: 0x02000408 RID: 1032
[VisibleAtDesignLevel]
public class AbilityEquippedEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x060021A3 RID: 8611 RVA: 0x000D0EAC File Offset: 0x000CF0AC
	public AbilityEquippedEvent(AbilityModel model)
	{
		this.AbilityModel = model;
	}

	// Token: 0x170004BB RID: 1211
	// (get) Token: 0x060021A4 RID: 8612 RVA: 0x000D0EBC File Offset: 0x000CF0BC
	// (set) Token: 0x060021A5 RID: 8613 RVA: 0x000D0EC4 File Offset: 0x000CF0C4
	public AbilityModel AbilityModel { get; private set; }

	// Token: 0x060021A6 RID: 8614 RVA: 0x000D0ED0 File Offset: 0x000CF0D0
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[0];
	}

	// Token: 0x060021A7 RID: 8615 RVA: 0x000D0ED8 File Offset: 0x000CF0D8
	public void UpdateFsmEventData()
	{
	}
}
