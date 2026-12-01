using System;
using UnityEngine;

// Token: 0x020003D0 RID: 976
public class TouchEvent : GameEvent
{
	// Token: 0x1700049A RID: 1178
	// (get) Token: 0x060020E3 RID: 8419 RVA: 0x000D0058 File Offset: 0x000CE258
	// (set) Token: 0x060020E4 RID: 8420 RVA: 0x000D0060 File Offset: 0x000CE260
	public Transform target { get; set; }

	// Token: 0x1700049B RID: 1179
	// (get) Token: 0x060020E5 RID: 8421 RVA: 0x000D006C File Offset: 0x000CE26C
	// (set) Token: 0x060020E6 RID: 8422 RVA: 0x000D0074 File Offset: 0x000CE274
	public Vector3 position { get; set; }

	// Token: 0x1700049C RID: 1180
	// (get) Token: 0x060020E7 RID: 8423 RVA: 0x000D0080 File Offset: 0x000CE280
	// (set) Token: 0x060020E8 RID: 8424 RVA: 0x000D0088 File Offset: 0x000CE288
	public Vector3 groundPosition { get; set; }

	// Token: 0x1700049D RID: 1181
	// (get) Token: 0x060020E9 RID: 8425 RVA: 0x000D0094 File Offset: 0x000CE294
	// (set) Token: 0x060020EA RID: 8426 RVA: 0x000D009C File Offset: 0x000CE29C
	public Vector3 screenPosition { get; set; }

	// Token: 0x1700049E RID: 1182
	// (get) Token: 0x060020EB RID: 8427 RVA: 0x000D00A8 File Offset: 0x000CE2A8
	// (set) Token: 0x060020EC RID: 8428 RVA: 0x000D00B0 File Offset: 0x000CE2B0
	public Vector3 direction { get; set; }

	// Token: 0x1700049F RID: 1183
	// (get) Token: 0x060020ED RID: 8429 RVA: 0x000D00BC File Offset: 0x000CE2BC
	// (set) Token: 0x060020EE RID: 8430 RVA: 0x000D00C4 File Offset: 0x000CE2C4
	public TouchEvent.eTouchEventType touchEventType { get; private set; }

	// Token: 0x060020EF RID: 8431 RVA: 0x000D00D0 File Offset: 0x000CE2D0
	public virtual void Initialize(TouchEvent.eTouchEventType touchEventType, Vector3 screenPosition)
	{
		this.touchEventType = touchEventType;
		this.screenPosition = screenPosition;
	}

	// Token: 0x060020F0 RID: 8432 RVA: 0x000D00E0 File Offset: 0x000CE2E0
	public virtual void Initialize(TouchEvent.eTouchEventType touchEventType, Vector3 screenPosition, Transform target, Vector3 groundPosition)
	{
		this.Initialize(touchEventType, screenPosition);
		this.target = target;
		if (target != null)
		{
			this.position = target.position;
		}
		this.groundPosition = groundPosition;
	}

	// Token: 0x060020F1 RID: 8433 RVA: 0x000D011C File Offset: 0x000CE31C
	public virtual void Initialize(TouchEvent.eTouchEventType touchEventType, Vector3 screenPosition, Vector3 position)
	{
		this.Initialize(touchEventType, screenPosition);
		this.target = null;
		this.position = position;
		this.groundPosition = position;
	}

	// Token: 0x060020F2 RID: 8434 RVA: 0x000D0148 File Offset: 0x000CE348
	protected override void Reset()
	{
		this.target = null;
		this.position = default(Vector3);
		this.groundPosition = default(Vector3);
		this.screenPosition = default(Vector3);
		this.direction = default(Vector3);
	}

	// Token: 0x060020F3 RID: 8435 RVA: 0x000D0198 File Offset: 0x000CE398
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

	// Token: 0x020003D1 RID: 977
	public enum eTouchEventType
	{
		// Token: 0x04001916 RID: 6422
		Start,
		// Token: 0x04001917 RID: 6423
		Update,
		// Token: 0x04001918 RID: 6424
		End
	}
}
