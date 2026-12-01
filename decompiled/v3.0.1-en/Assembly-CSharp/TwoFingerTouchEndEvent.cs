using System;
using UnityEngine;

// Token: 0x020003D4 RID: 980
public class TwoFingerTouchEndEvent : TwoFingerTouchEvent
{
	// Token: 0x060020FD RID: 8445 RVA: 0x000D02A4 File Offset: 0x000CE4A4
	public TwoFingerTouchEndEvent(Vector3 screenPosition1, Vector3 screenPosition2) : base(TwoFingerTouchEvent.eTwoFingerTouchEventType.End, screenPosition1, screenPosition2)
	{
	}
}
