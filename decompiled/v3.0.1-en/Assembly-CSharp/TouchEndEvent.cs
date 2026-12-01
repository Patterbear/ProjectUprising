using System;
using UnityEngine;

// Token: 0x020003CF RID: 975
public class TouchEndEvent : TouchEvent
{
	// Token: 0x060020DF RID: 8415 RVA: 0x000D002C File Offset: 0x000CE22C
	public void Initialize(Vector3 screenPosition)
	{
		base.Initialize(TouchEvent.eTouchEventType.End, screenPosition);
	}

	// Token: 0x060020E0 RID: 8416 RVA: 0x000D0038 File Offset: 0x000CE238
	public void Initialize(Vector3 screenPosition, Transform target, Vector3 groundPosition)
	{
		base.Initialize(TouchEvent.eTouchEventType.End, screenPosition, target, groundPosition);
	}

	// Token: 0x060020E1 RID: 8417 RVA: 0x000D0044 File Offset: 0x000CE244
	public void Initialize(Vector3 screenPosition, Vector3 position)
	{
		base.Initialize(TouchEvent.eTouchEventType.End, screenPosition, position);
	}
}
