using System;
using EB;
using UnityEngine;

// Token: 0x02000405 RID: 1029
public class SpawnerEnemiesAggroEvent : ReplicatedEvent, IPlayMakerEvent
{
	// Token: 0x06002195 RID: 8597 RVA: 0x000D0DF0 File Offset: 0x000CEFF0
	public SpawnerEnemiesAggroEvent() : base(null, null)
	{
		this.isAggroStarting = false;
	}

	// Token: 0x06002196 RID: 8598 RVA: 0x000D0E04 File Offset: 0x000CF004
	public SpawnerEnemiesAggroEvent(GameObject instigator, bool isAggroStarting) : base(instigator, null)
	{
		this.isAggroStarting = isAggroStarting;
		this.instigator = instigator;
	}

	// Token: 0x06002197 RID: 8599 RVA: 0x000D0E1C File Offset: 0x000CF01C
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[]
		{
			this.target
		};
	}

	// Token: 0x06002198 RID: 8600 RVA: 0x000D0E30 File Offset: 0x000CF030
	public void UpdateFsmEventData()
	{
	}

	// Token: 0x06002199 RID: 8601 RVA: 0x000D0E34 File Offset: 0x000CF034
	public override void Serialize(EB.BitStream bs)
	{
		base.Serialize(bs);
		bs.Serialize(ref this.isAggroStarting);
	}

	// Token: 0x0400197C RID: 6524
	public bool isAggroStarting;
}
