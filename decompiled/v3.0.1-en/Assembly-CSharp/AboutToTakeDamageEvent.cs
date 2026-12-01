using System;
using UnityEngine;

// Token: 0x020003AF RID: 943
public class AboutToTakeDamageEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x0600208D RID: 8333 RVA: 0x000CF9B8 File Offset: 0x000CDBB8
	public void Initialize(GameObject instigator, GameObject target, float damageAmount)
	{
		this.instigator = instigator;
		this.target = target;
		this.damageAmount = damageAmount;
	}

	// Token: 0x0600208E RID: 8334 RVA: 0x000CF9D0 File Offset: 0x000CDBD0
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[]
		{
			this.target
		};
	}

	// Token: 0x0600208F RID: 8335 RVA: 0x000CF9E4 File Offset: 0x000CDBE4
	public void UpdateFsmEventData()
	{
	}

	// Token: 0x06002090 RID: 8336 RVA: 0x000CF9E8 File Offset: 0x000CDBE8
	protected override void Reset()
	{
		base.Reset();
		this.instigator = null;
		this.target = null;
		this.damageAmount = 0f;
	}

	// Token: 0x040018D4 RID: 6356
	public GameObject instigator;

	// Token: 0x040018D5 RID: 6357
	public GameObject target;

	// Token: 0x040018D6 RID: 6358
	public float damageAmount;
}
