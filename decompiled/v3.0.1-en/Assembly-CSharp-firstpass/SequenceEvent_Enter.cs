using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000445 RID: 1093
[MenuItem(Path = "Events/Enter")]
public class SequenceEvent_Enter : EB.Sequence.Runtime.Event
{
	// Token: 0x06001AAD RID: 6829 RVA: 0x00072E0C File Offset: 0x0007100C
	public override bool CheckActivate(GameObject instigator, object target)
	{
		if (this.CheckFilter(instigator, this.Source) && this.CheckFilter(target as GameObject, this.Target))
		{
			this.SourceOut.Value = instigator;
			this.TargetOut.Value = target;
			return true;
		}
		return false;
	}

	// Token: 0x06001AAE RID: 6830 RVA: 0x00072E60 File Offset: 0x00071060
	private bool CheckFilter(GameObject go, Variable filter)
	{
		return filter.IsNull || Utils.Contains<GameObject>(filter.Value, go);
	}

	// Token: 0x0400122B RID: 4651
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Source = Variable.Null;

	// Token: 0x0400122C RID: 4652
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x0400122D RID: 4653
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.Out)]
	public Variable SourceOut = Variable.Null;

	// Token: 0x0400122E RID: 4654
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.Out)]
	public Variable TargetOut = Variable.Null;
}
