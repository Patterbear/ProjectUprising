using System;
using UnityEngine;

// Token: 0x020003B2 RID: 946
public class CappedResourceUpdateEvent : GameEvent
{
	// Token: 0x06002098 RID: 8344 RVA: 0x000CFA90 File Offset: 0x000CDC90
	public void Initialize(GameObject target, CappedResource resource)
	{
		this.target = target;
		this.resource = resource;
	}

	// Token: 0x06002099 RID: 8345 RVA: 0x000CFAA0 File Offset: 0x000CDCA0
	protected override void Reset()
	{
		this.target = null;
		this.resource = null;
	}

	// Token: 0x040018D8 RID: 6360
	public GameObject target;

	// Token: 0x040018D9 RID: 6361
	public CappedResource resource;
}
