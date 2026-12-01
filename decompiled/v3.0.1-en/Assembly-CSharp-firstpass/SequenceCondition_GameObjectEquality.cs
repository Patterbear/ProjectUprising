using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000442 RID: 1090
[MenuItem(Path = "Conditions/Game Object Equality")]
public class SequenceCondition_GameObjectEquality : Condition
{
	// Token: 0x06001AA6 RID: 6822 RVA: 0x00072B34 File Offset: 0x00070D34
	public override bool Update()
	{
		object value = this.A.Value;
		object value2 = this.B.Value;
		if (value != null && value2 != null)
		{
			GameObject x = (GameObject)value;
			GameObject y = (GameObject)value2;
			if (x == y)
			{
				this.Check1.Invoke();
			}
			if (x != y)
			{
				this.Check2.Invoke();
			}
		}
		else
		{
			EB.Debug.Log("Equality test failed, game object A or B is null - Parent:" + base.Parent.name, new object[0]);
		}
		return false;
	}

	// Token: 0x0400121D RID: 4637
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable A = Variable.Null;

	// Token: 0x0400121E RID: 4638
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable B = Variable.Null;

	// Token: 0x0400121F RID: 4639
	[Trigger(EditorName = "A == B")]
	public Trigger Check1 = new Trigger();

	// Token: 0x04001220 RID: 4640
	[Trigger(EditorName = "A != B")]
	public Trigger Check2 = new Trigger();
}
