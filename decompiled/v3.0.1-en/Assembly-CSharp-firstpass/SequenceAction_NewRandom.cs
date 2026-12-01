using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000434 RID: 1076
[MenuItem(Path = "Actions/New Random")]
public class SequenceAction_NewRandom : EB.Sequence.Runtime.Action
{
	// Token: 0x06001A7C RID: 6780 RVA: 0x00071D74 File Offset: 0x0006FF74
	[Entry]
	public void PickANewOne()
	{
		if (this.Number != null)
		{
			int num = (int)((float)this.Number.Value);
			int num2;
			for (num2 = num; num2 == num; num2 = UnityEngine.Random.Range(0, this.PossibleOutcomes.Length))
			{
			}
			this.Number.Value = (float)num2;
			this.Finished.Invoke();
		}
		else
		{
			EB.Debug.LogError("Number is null. Parent: " + this.ToString(), new object[0]);
		}
	}

	// Token: 0x040011D5 RID: 4565
	[EB.Sequence.Property]
	public int[] PossibleOutcomes = new int[0];

	// Token: 0x040011D6 RID: 4566
	[Variable(ExpectedType = typeof(float))]
	public Variable Number = Variable.Null;

	// Token: 0x040011D7 RID: 4567
	[Trigger]
	public Trigger Finished = new Trigger();
}
