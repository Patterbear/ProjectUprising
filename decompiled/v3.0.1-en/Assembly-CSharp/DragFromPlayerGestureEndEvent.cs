using System;
using UnityEngine;

// Token: 0x020003C9 RID: 969
public class DragFromPlayerGestureEndEvent : DragFromPlayerGestureEvent
{
	// Token: 0x060020C3 RID: 8387 RVA: 0x000CFDD8 File Offset: 0x000CDFD8
	public DragFromPlayerGestureEndEvent(Vector3 screenPosition) : base(DragFromPlayerGestureEvent.eDragFromPlayerGestureEventType.End, screenPosition)
	{
	}

	// Token: 0x060020C4 RID: 8388 RVA: 0x000CFDE4 File Offset: 0x000CDFE4
	public DragFromPlayerGestureEndEvent(Vector3 screenPosition, Transform target) : base(DragFromPlayerGestureEvent.eDragFromPlayerGestureEventType.End, screenPosition, target)
	{
	}

	// Token: 0x060020C5 RID: 8389 RVA: 0x000CFDF0 File Offset: 0x000CDFF0
	public DragFromPlayerGestureEndEvent(Vector3 screenPosition, Vector3 position) : base(DragFromPlayerGestureEvent.eDragFromPlayerGestureEventType.End, screenPosition, position)
	{
	}
}
