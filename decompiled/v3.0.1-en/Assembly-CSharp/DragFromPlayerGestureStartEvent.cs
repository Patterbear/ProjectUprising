using System;
using UnityEngine;

// Token: 0x020003CC RID: 972
public class DragFromPlayerGestureStartEvent : DragFromPlayerGestureEvent
{
	// Token: 0x060020D6 RID: 8406 RVA: 0x000CFF5C File Offset: 0x000CE15C
	public DragFromPlayerGestureStartEvent(Vector3 screenPosition) : base(DragFromPlayerGestureEvent.eDragFromPlayerGestureEventType.Start, screenPosition)
	{
	}

	// Token: 0x060020D7 RID: 8407 RVA: 0x000CFF68 File Offset: 0x000CE168
	public DragFromPlayerGestureStartEvent(Vector3 screenPosition, Transform target) : base(DragFromPlayerGestureEvent.eDragFromPlayerGestureEventType.Start, screenPosition, target)
	{
	}

	// Token: 0x060020D8 RID: 8408 RVA: 0x000CFF74 File Offset: 0x000CE174
	public DragFromPlayerGestureStartEvent(Vector3 screenPosition, Vector3 position) : base(DragFromPlayerGestureEvent.eDragFromPlayerGestureEventType.Start, screenPosition, position)
	{
	}
}
