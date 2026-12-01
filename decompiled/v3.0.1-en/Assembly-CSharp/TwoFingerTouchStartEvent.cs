using System;
using UnityEngine;

// Token: 0x020003D7 RID: 983
public class TwoFingerTouchStartEvent : TwoFingerTouchEvent
{
	// Token: 0x06002120 RID: 8480 RVA: 0x000D051C File Offset: 0x000CE71C
	public TwoFingerTouchStartEvent(Vector3 screenPosition1, Vector3 screenPosition2) : base(TwoFingerTouchEvent.eTwoFingerTouchEventType.Start, screenPosition1, screenPosition2)
	{
	}
}
