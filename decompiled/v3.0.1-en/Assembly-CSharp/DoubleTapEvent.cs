using System;
using UnityEngine;

// Token: 0x020003C8 RID: 968
public class DoubleTapEvent : GameEvent
{
	// Token: 0x060020C1 RID: 8385 RVA: 0x000CFD5C File Offset: 0x000CDF5C
	public DoubleTapEvent(Vector3 screenPosition, Transform t, Vector3 groundPosition)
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

	// Token: 0x060020C2 RID: 8386 RVA: 0x000CFDA8 File Offset: 0x000CDFA8
	public DoubleTapEvent(Vector3 screenPosition, Vector3 position)
	{
		this.screenPosition = screenPosition;
		this.target = null;
		this.position = position;
		this.groundPosition = position;
	}

	// Token: 0x040018FA RID: 6394
	public Transform target;

	// Token: 0x040018FB RID: 6395
	public Vector3 position;

	// Token: 0x040018FC RID: 6396
	public Vector3 direction;

	// Token: 0x040018FD RID: 6397
	public Vector3 groundPosition;

	// Token: 0x040018FE RID: 6398
	public Vector3 screenPosition;
}
