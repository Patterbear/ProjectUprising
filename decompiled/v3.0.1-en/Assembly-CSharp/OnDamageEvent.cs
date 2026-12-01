using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020003E5 RID: 997
[VisibleAtDesignLevel]
public class OnDamageEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x0600213C RID: 8508 RVA: 0x000D0724 File Offset: 0x000CE924
	public void Initialize(GameObject target, GameObject attacker, float damageAmount)
	{
		this.target = target;
		this.attacker = attacker;
		this.damageAmount = damageAmount;
	}

	// Token: 0x0600213D RID: 8509 RVA: 0x000D073C File Offset: 0x000CE93C
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[]
		{
			this.attacker,
			this.target
		};
	}

	// Token: 0x0600213E RID: 8510 RVA: 0x000D0758 File Offset: 0x000CE958
	public void UpdateFsmEventData()
	{
		Fsm.EventData.FloatData = this.damageAmount;
		Fsm.EventData.GameObjectData = this.target;
	}

	// Token: 0x0600213F RID: 8511 RVA: 0x000D0788 File Offset: 0x000CE988
	protected override void Reset()
	{
		base.Reset();
		this.damageAmount = 0f;
		this.attacker = null;
		this.target = null;
	}

	// Token: 0x04001938 RID: 6456
	[SerializeField]
	public float damageAmount;

	// Token: 0x04001939 RID: 6457
	public GameObject attacker;

	// Token: 0x0400193A RID: 6458
	public GameObject target;
}
