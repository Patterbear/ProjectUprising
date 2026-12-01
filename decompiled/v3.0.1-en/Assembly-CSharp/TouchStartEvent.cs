using System;
using UnityEngine;

// Token: 0x020003D2 RID: 978
public class TouchStartEvent : TouchEvent
{
	// Token: 0x060020F5 RID: 8437 RVA: 0x000D0224 File Offset: 0x000CE424
	public void Initialize(Vector3 screenPosition)
	{
		base.Initialize(TouchEvent.eTouchEventType.Start, screenPosition);
	}

	// Token: 0x060020F6 RID: 8438 RVA: 0x000D0230 File Offset: 0x000CE430
	public void Initialize(Vector3 screenPosition, Transform target, Vector3 groundPosition)
	{
		base.Initialize(TouchEvent.eTouchEventType.Start, screenPosition, target, groundPosition);
	}

	// Token: 0x060020F7 RID: 8439 RVA: 0x000D023C File Offset: 0x000CE43C
	public void Initialize(Vector3 screenPosition, Vector3 position)
	{
		base.Initialize(TouchEvent.eTouchEventType.Start, screenPosition, position);
	}
}
