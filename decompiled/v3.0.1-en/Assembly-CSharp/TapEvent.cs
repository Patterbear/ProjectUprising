using System;
using UnityEngine;

// Token: 0x020003CE RID: 974
public class TapEvent : GameEvent
{
	// Token: 0x060020DC RID: 8412 RVA: 0x000CFFA4 File Offset: 0x000CE1A4
	public TapEvent(Vector3 screenPosition, Transform t, Vector3 groundPosition)
	{
		this.screenPosition = screenPosition;
		this.target = t;
		if (t != null)
		{
			this.position = t.position;
		}
		else
		{
			this.position = groundPosition;
		}
		this.groundPosition = groundPosition;
	}

	// Token: 0x060020DD RID: 8413 RVA: 0x000CFFF8 File Offset: 0x000CE1F8
	public TapEvent(Vector3 screenPosition, Vector3 position)
	{
		this.screenPosition = screenPosition;
		this.target = null;
		this.position = position;
		this.hasValidNavPoint = true;
	}

	// Token: 0x04001909 RID: 6409
	public Transform target;

	// Token: 0x0400190A RID: 6410
	public Vector3 position;

	// Token: 0x0400190B RID: 6411
	public Vector3 direction;

	// Token: 0x0400190C RID: 6412
	public Vector3 groundPosition;

	// Token: 0x0400190D RID: 6413
	public Vector3 screenPosition;

	// Token: 0x0400190E RID: 6414
	public bool hasValidNavPoint = true;
}
