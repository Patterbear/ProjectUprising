using System;
using UnityEngine;

// Token: 0x020003BE RID: 958
public class FormationDestinationEvent : GameEvent
{
	// Token: 0x060020B0 RID: 8368 RVA: 0x000CFC3C File Offset: 0x000CDE3C
	public FormationDestinationEvent(Vector3 p, GameObject t = null)
	{
		this.destination = p;
		this.target = t;
	}

	// Token: 0x060020B1 RID: 8369 RVA: 0x000CFC54 File Offset: 0x000CDE54
	public override string ToString()
	{
		return string.Concat(new string[]
		{
			base.ToString(),
			": target ",
			(!(this.target != null)) ? "null" : this.target.ToString(),
			", position ",
			this.destination.ToString()
		});
	}

	// Token: 0x040018EB RID: 6379
	public Vector3 destination;

	// Token: 0x040018EC RID: 6380
	public GameObject target;
}
