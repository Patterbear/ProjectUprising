using System;
using UnityEngine;

// Token: 0x020003DE RID: 990
public class MovementCompleteEvent : GameEvent
{
	// Token: 0x0600212D RID: 8493 RVA: 0x000D05A8 File Offset: 0x000CE7A8
	public MovementCompleteEvent(Controller c, Vector3? p = null)
	{
		this.position = p;
		this.character = c;
	}

	// Token: 0x04001930 RID: 6448
	public Vector3? position;

	// Token: 0x04001931 RID: 6449
	public Controller character;
}
