using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000436 RID: 1078
[MenuItem(Path = "Actions/Random")]
public class SequenceAction_Random : EB.Sequence.Runtime.Action
{
	// Token: 0x06001A81 RID: 6785 RVA: 0x00071E80 File Offset: 0x00070080
	public override void Init()
	{
		base.Init();
		float num = 0f;
		for (int i = 0; i < this.Probabilities.Length; i++)
		{
			num += (float)this.Probabilities[i];
		}
		float num2 = 0f;
		this._ranges = new float[this.Probabilities.Length];
		for (int j = 0; j < this.Probabilities.Length; j++)
		{
			num2 += (float)this.Probabilities[j] / num;
			this._ranges[j] = num2;
		}
		this.Triggers = new Trigger[this.Probabilities.Length];
		for (int k = 0; k < this.Triggers.Length; k++)
		{
			this.Triggers[k] = new Trigger();
		}
	}

	// Token: 0x06001A82 RID: 6786 RVA: 0x00071F48 File Offset: 0x00070148
	[Entry]
	public void RollTheDice()
	{
		this.Activate();
	}

	// Token: 0x06001A83 RID: 6787 RVA: 0x00071F54 File Offset: 0x00070154
	public override bool Update()
	{
		float value = UnityEngine.Random.value;
		for (int i = 0; i < this._ranges.Length; i++)
		{
			if (value <= this._ranges[i])
			{
				this.Triggers[i].Invoke();
				break;
			}
		}
		return false;
	}

	// Token: 0x040011DC RID: 4572
	[EB.Sequence.Property]
	public int[] Probabilities = new int[0];

	// Token: 0x040011DD RID: 4573
	private float[] _ranges;

	// Token: 0x040011DE RID: 4574
	[Trigger(Show = false)]
	public Trigger[] Triggers = new Trigger[0];
}
