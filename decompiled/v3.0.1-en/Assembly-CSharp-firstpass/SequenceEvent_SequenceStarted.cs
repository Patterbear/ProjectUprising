using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000449 RID: 1097
[MenuItem(Path = "Events/Sequence Started")]
public class SequenceEvent_SequenceStarted : EB.Sequence.Runtime.Event
{
	// Token: 0x06001AB7 RID: 6839 RVA: 0x00072FF0 File Offset: 0x000711F0
	public override bool CheckActivate(GameObject instigator, object target)
	{
		if (this.Sequence.IsNull)
		{
			return instigator == base.Parent.gameObject;
		}
		return Utils.Filter<GameObject>(this.Sequence, instigator);
	}

	// Token: 0x04001236 RID: 4662
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Sequence = Variable.Null;
}
