using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000448 RID: 1096
[MenuItem(Path = "Events/Sequence Killed")]
public class SequenceEvent_SequenceKilled : EB.Sequence.Runtime.Event
{
	// Token: 0x06001AB5 RID: 6837 RVA: 0x00072F98 File Offset: 0x00071198
	public override bool CheckActivate(GameObject instigator, object target)
	{
		if (this.Sequence.IsNull)
		{
			return instigator == base.Parent.gameObject;
		}
		return Utils.Filter<GameObject>(this.Sequence, instigator);
	}

	// Token: 0x04001235 RID: 4661
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Sequence = Variable.Null;
}
