using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000437 RID: 1079
[MenuItem(Path = "Actions/Rotate")]
public class SequenceAction_Rotate : EB.Sequence.Runtime.Action
{
	// Token: 0x06001A85 RID: 6789 RVA: 0x00071FB8 File Offset: 0x000701B8
	[Entry]
	public void Rotate()
	{
		GameObject gameObject = (GameObject)this.Target.Value;
		if (gameObject == null)
		{
			EB.Debug.LogError("No Target to rotate", new object[0]);
			return;
		}
		gameObject.transform.rotation = Quaternion.Euler(this.X, this.Y, this.Z);
	}

	// Token: 0x040011DF RID: 4575
	[EB.Sequence.Property]
	public float X;

	// Token: 0x040011E0 RID: 4576
	[EB.Sequence.Property]
	public float Y;

	// Token: 0x040011E1 RID: 4577
	[EB.Sequence.Property]
	public float Z;

	// Token: 0x040011E2 RID: 4578
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;
}
