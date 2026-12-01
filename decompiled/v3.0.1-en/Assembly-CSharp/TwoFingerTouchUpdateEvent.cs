using System;
using UnityEngine;

// Token: 0x020003D8 RID: 984
public class TwoFingerTouchUpdateEvent : TwoFingerTouchEvent
{
	// Token: 0x06002121 RID: 8481 RVA: 0x000D0528 File Offset: 0x000CE728
	public TwoFingerTouchUpdateEvent(Vector3 screenPosition1, Vector3 screenPosition2) : base(TwoFingerTouchEvent.eTwoFingerTouchEventType.Update, screenPosition1, screenPosition2)
	{
	}
}
