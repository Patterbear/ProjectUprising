using System;
using UnityEngine;

// Token: 0x020003D3 RID: 979
public class TouchUpdateEvent : TouchEvent
{
	// Token: 0x060020F9 RID: 8441 RVA: 0x000D0258 File Offset: 0x000CE458
	public void Initialize(Vector3 screenPosition)
	{
		this.hasValidNavPoint = true;
		base.Initialize(TouchEvent.eTouchEventType.Update, screenPosition);
	}

	// Token: 0x060020FA RID: 8442 RVA: 0x000D026C File Offset: 0x000CE46C
	public void Initialize(Vector3 screenPosition, Transform target, Vector3 groundPosition)
	{
		this.hasValidNavPoint = true;
		base.Initialize(TouchEvent.eTouchEventType.Update, screenPosition, target, groundPosition);
	}

	// Token: 0x060020FB RID: 8443 RVA: 0x000D0280 File Offset: 0x000CE480
	public void Initialize(Vector3 screenPosition, Vector3 position)
	{
		this.hasValidNavPoint = true;
		base.Initialize(TouchEvent.eTouchEventType.Update, screenPosition, position);
	}

	// Token: 0x060020FC RID: 8444 RVA: 0x000D0294 File Offset: 0x000CE494
	protected override void Reset()
	{
		base.Reset();
		this.hasValidNavPoint = true;
	}

	// Token: 0x04001919 RID: 6425
	public bool hasValidNavPoint = true;
}
