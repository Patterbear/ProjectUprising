using System;
using UnityEngine;

// Token: 0x020003CD RID: 973
public class DragFromPlayerGestureUpdateEvent : DragFromPlayerGestureEvent
{
	// Token: 0x060020D9 RID: 8409 RVA: 0x000CFF80 File Offset: 0x000CE180
	public DragFromPlayerGestureUpdateEvent(Vector3 screenPosition) : base(DragFromPlayerGestureEvent.eDragFromPlayerGestureEventType.Update, screenPosition)
	{
	}

	// Token: 0x060020DA RID: 8410 RVA: 0x000CFF8C File Offset: 0x000CE18C
	public DragFromPlayerGestureUpdateEvent(Vector3 screenPosition, Transform target) : base(DragFromPlayerGestureEvent.eDragFromPlayerGestureEventType.Update, screenPosition, target)
	{
	}

	// Token: 0x060020DB RID: 8411 RVA: 0x000CFF98 File Offset: 0x000CE198
	public DragFromPlayerGestureUpdateEvent(Vector3 screenPosition, Vector3 position) : base(DragFromPlayerGestureEvent.eDragFromPlayerGestureEventType.Update, screenPosition, position)
	{
	}
}
