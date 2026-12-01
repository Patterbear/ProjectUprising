using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020003B0 RID: 944
[VisibleAtDesignLevel]
public class AllSpawnerEnemiesKilledEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x06002091 RID: 8337 RVA: 0x000CFA0C File Offset: 0x000CDC0C
	public AllSpawnerEnemiesKilledEvent()
	{
	}

	// Token: 0x06002092 RID: 8338 RVA: 0x000CFA14 File Offset: 0x000CDC14
	public AllSpawnerEnemiesKilledEvent(GameObject spawner)
	{
		this.spawner = spawner;
	}

	// Token: 0x06002093 RID: 8339 RVA: 0x000CFA24 File Offset: 0x000CDC24
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[]
		{
			this.spawner
		};
	}

	// Token: 0x06002094 RID: 8340 RVA: 0x000CFA38 File Offset: 0x000CDC38
	public void UpdateFsmEventData()
	{
		Fsm.EventData.GameObjectData = this.spawner;
	}

	// Token: 0x06002095 RID: 8341 RVA: 0x000CFA4C File Offset: 0x000CDC4C
	public SpawnerComponent GetSpawnerComponent()
	{
		return (!(this.spawner != null)) ? null : this.spawner.GetComponent<SpawnerComponent>();
	}

	// Token: 0x040018D7 RID: 6359
	public GameObject spawner;
}
