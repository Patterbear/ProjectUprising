using System;
using UnityEngine;

// Token: 0x02000406 RID: 1030
[VisibleAtDesignLevel]
public class SpawnerFinishedSpawningEvent : ReplicatedEvent, IPlayMakerEvent
{
	// Token: 0x0600219A RID: 8602 RVA: 0x000D0E4C File Offset: 0x000CF04C
	public SpawnerFinishedSpawningEvent() : base(null, null)
	{
	}

	// Token: 0x0600219B RID: 8603 RVA: 0x000D0E58 File Offset: 0x000CF058
	public SpawnerFinishedSpawningEvent(GameObject spawner) : base(null, spawner)
	{
	}

	// Token: 0x0600219C RID: 8604 RVA: 0x000D0E64 File Offset: 0x000CF064
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[]
		{
			this.target
		};
	}

	// Token: 0x0600219D RID: 8605 RVA: 0x000D0E78 File Offset: 0x000CF078
	public void UpdateFsmEventData()
	{
	}
}
