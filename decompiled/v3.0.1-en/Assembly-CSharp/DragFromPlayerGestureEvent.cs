using System;
using UnityEngine;

// Token: 0x020003CA RID: 970
public class DragFromPlayerGestureEvent : GameEvent
{
	// Token: 0x060020C6 RID: 8390 RVA: 0x000CFDFC File Offset: 0x000CDFFC
	public DragFromPlayerGestureEvent(DragFromPlayerGestureEvent.eDragFromPlayerGestureEventType eventType, Vector3 screenPosition)
	{
		this.eventType = eventType;
		this.screenPosition = screenPosition;
	}

	// Token: 0x060020C7 RID: 8391 RVA: 0x000CFE14 File Offset: 0x000CE014
	public DragFromPlayerGestureEvent(DragFromPlayerGestureEvent.eDragFromPlayerGestureEventType eventType, Vector3 screenPosition, Transform target) : this(eventType, screenPosition)
	{
		this.target = target;
		if (target != null)
		{
			this.position = target.position;
		}
	}

	// Token: 0x060020C8 RID: 8392 RVA: 0x000CFE48 File Offset: 0x000CE048
	public DragFromPlayerGestureEvent(DragFromPlayerGestureEvent.eDragFromPlayerGestureEventType eventType, Vector3 screenPosition, Vector3 position) : this(eventType, screenPosition)
	{
		this.target = null;
		this.position = position;
	}

	// Token: 0x17000494 RID: 1172
	// (get) Token: 0x060020C9 RID: 8393 RVA: 0x000CFE60 File Offset: 0x000CE060
	// (set) Token: 0x060020CA RID: 8394 RVA: 0x000CFE68 File Offset: 0x000CE068
	public Transform target { get; set; }

	// Token: 0x17000495 RID: 1173
	// (get) Token: 0x060020CB RID: 8395 RVA: 0x000CFE74 File Offset: 0x000CE074
	// (set) Token: 0x060020CC RID: 8396 RVA: 0x000CFE7C File Offset: 0x000CE07C
	public Vector3 position { get; set; }

	// Token: 0x17000496 RID: 1174
	// (get) Token: 0x060020CD RID: 8397 RVA: 0x000CFE88 File Offset: 0x000CE088
	// (set) Token: 0x060020CE RID: 8398 RVA: 0x000CFE90 File Offset: 0x000CE090
	public Vector3 screenPosition { get; set; }

	// Token: 0x17000497 RID: 1175
	// (get) Token: 0x060020CF RID: 8399 RVA: 0x000CFE9C File Offset: 0x000CE09C
	// (set) Token: 0x060020D0 RID: 8400 RVA: 0x000CFEA4 File Offset: 0x000CE0A4
	public Vector3 direction { get; set; }

	// Token: 0x17000498 RID: 1176
	// (get) Token: 0x060020D1 RID: 8401 RVA: 0x000CFEB0 File Offset: 0x000CE0B0
	// (set) Token: 0x060020D2 RID: 8402 RVA: 0x000CFEB8 File Offset: 0x000CE0B8
	public Vector3 groundPosition { get; set; }

	// Token: 0x17000499 RID: 1177
	// (get) Token: 0x060020D3 RID: 8403 RVA: 0x000CFEC4 File Offset: 0x000CE0C4
	// (set) Token: 0x060020D4 RID: 8404 RVA: 0x000CFECC File Offset: 0x000CE0CC
	public DragFromPlayerGestureEvent.eDragFromPlayerGestureEventType eventType { get; private set; }

	// Token: 0x060020D5 RID: 8405 RVA: 0x000CFED8 File Offset: 0x000CE0D8
	public override string ToString()
	{
		return string.Concat(new string[]
		{
			base.ToString(),
			": target ",
			(!this.target) ? "null" : this.target.ToString(),
			", position ",
			this.position.ToString(),
			", screenPosition ",
			this.screenPosition.ToString()
		});
	}

	// Token: 0x020003CB RID: 971
	public enum eDragFromPlayerGestureEventType
	{
		// Token: 0x04001906 RID: 6406
		Start,
		// Token: 0x04001907 RID: 6407
		Update,
		// Token: 0x04001908 RID: 6408
		End
	}
}
