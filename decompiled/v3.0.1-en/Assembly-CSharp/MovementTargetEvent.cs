using System;
using UnityEngine;

// Token: 0x020003DF RID: 991
public class MovementTargetEvent : GameEvent
{
	// Token: 0x0600212E RID: 8494 RVA: 0x000D05C0 File Offset: 0x000CE7C0
	public MovementTargetEvent(Vector3? p = null, Transform t = null)
	{
		this.position = p;
		this.target = t;
	}

	// Token: 0x0600212F RID: 8495 RVA: 0x000D05D8 File Offset: 0x000CE7D8
	public override string ToString()
	{
		string[] array = new string[5];
		array[0] = base.ToString();
		array[1] = ": target ";
		array[2] = ((!(this.target != null)) ? "null" : this.target.ToString());
		array[3] = ", position ";
		int num = 4;
		Vector3? vector = this.position;
		array[num] = ((vector == null) ? "null" : this.position.ToString());
		return string.Concat(array);
	}

	// Token: 0x04001932 RID: 6450
	public Vector3? position;

	// Token: 0x04001933 RID: 6451
	public Transform target;
}
