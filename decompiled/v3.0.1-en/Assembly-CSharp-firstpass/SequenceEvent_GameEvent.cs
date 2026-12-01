using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000446 RID: 1094
[MenuItem(Path = "Events/Game Event")]
public class SequenceEvent_GameEvent : EB.Sequence.Runtime.Event
{
	// Token: 0x06001AB0 RID: 6832 RVA: 0x00072EA4 File Offset: 0x000710A4
	public override bool CheckActivate(GameObject instigator, object target)
	{
		if (target.ToString() == this.eventName)
		{
			this.Instigator.Value = instigator;
			return true;
		}
		return false;
	}

	// Token: 0x0400122F RID: 4655
	[EB.Sequence.Property]
	public string eventName = string.Empty;

	// Token: 0x04001230 RID: 4656
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.Out)]
	public Variable Instigator = Variable.Null;
}
