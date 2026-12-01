using System;
using EB;
using UnityEngine;

// Token: 0x020003B7 RID: 951
[VisibleAtDesignLevel]
public class CollisionTriggerEvent : ReplicatedEvent, IPlayMakerEvent
{
	// Token: 0x060020A0 RID: 8352 RVA: 0x000CFAF8 File Offset: 0x000CDCF8
	public CollisionTriggerEvent() : base(null, null)
	{
	}

	// Token: 0x060020A1 RID: 8353 RVA: 0x000CFB04 File Offset: 0x000CDD04
	public CollisionTriggerEvent(GameObject instigator, GameObject target, bool isEntering) : base(instigator, target)
	{
		this.isEntering = isEntering;
	}

	// Token: 0x060020A2 RID: 8354 RVA: 0x000CFB18 File Offset: 0x000CDD18
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[]
		{
			this.instigator,
			this.target
		};
	}

	// Token: 0x060020A3 RID: 8355 RVA: 0x000CFB34 File Offset: 0x000CDD34
	public void UpdateFsmEventData()
	{
	}

	// Token: 0x060020A4 RID: 8356 RVA: 0x000CFB38 File Offset: 0x000CDD38
	public override void Serialize(EB.BitStream bs)
	{
		base.Serialize(bs);
		bs.Serialize(ref this.isEntering);
	}

	// Token: 0x040018E0 RID: 6368
	public bool isEntering;
}
