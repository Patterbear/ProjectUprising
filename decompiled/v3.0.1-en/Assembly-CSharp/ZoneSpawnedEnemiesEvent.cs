using System;
using UnityEngine;

// Token: 0x02000407 RID: 1031
[ConditionEvent("Dungeon Zone Spawned Enemies")]
[VisibleAtDesignLevel]
public class ZoneSpawnedEnemiesEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x0600219E RID: 8606 RVA: 0x000D0E7C File Offset: 0x000CF07C
	public ZoneSpawnedEnemiesEvent(ZoneDescriptor zone)
	{
		this.Zone = zone;
	}

	// Token: 0x170004BA RID: 1210
	// (get) Token: 0x0600219F RID: 8607 RVA: 0x000D0E8C File Offset: 0x000CF08C
	// (set) Token: 0x060021A0 RID: 8608 RVA: 0x000D0E94 File Offset: 0x000CF094
	public ZoneDescriptor Zone { get; private set; }

	// Token: 0x060021A1 RID: 8609 RVA: 0x000D0EA0 File Offset: 0x000CF0A0
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[0];
	}

	// Token: 0x060021A2 RID: 8610 RVA: 0x000D0EA8 File Offset: 0x000CF0A8
	public void UpdateFsmEventData()
	{
	}
}
