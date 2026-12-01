using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200043D RID: 1085
[MenuItem(Path = "Actions/Set Value to Number")]
public class SequenceAction_SetValueToNumber : EB.Sequence.Runtime.Action
{
	// Token: 0x06001A94 RID: 6804 RVA: 0x000724B4 File Offset: 0x000706B4
	[Entry]
	public void Set()
	{
		float num = (float)this.ToThisNumber.Value;
		if (this.clamp)
		{
			num = Mathf.Clamp(num, this.minValue, this.maxValue);
		}
		this.SetThisNumber.Value = num;
		this.Finished.Invoke();
	}

	// Token: 0x040011FB RID: 4603
	[Variable(ExpectedType = typeof(float))]
	public Variable SetThisNumber = Variable.Null;

	// Token: 0x040011FC RID: 4604
	[Variable(ExpectedType = typeof(float))]
	public Variable ToThisNumber = Variable.Null;

	// Token: 0x040011FD RID: 4605
	[EB.Sequence.Property]
	public bool clamp;

	// Token: 0x040011FE RID: 4606
	[EB.Sequence.Property]
	public float minValue;

	// Token: 0x040011FF RID: 4607
	[EB.Sequence.Property]
	public float maxValue;

	// Token: 0x04001200 RID: 4608
	[Trigger]
	public Trigger Finished = new Trigger();
}
