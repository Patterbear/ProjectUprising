using System;
using HutongGames.PlayMaker;

// Token: 0x020006CF RID: 1743
[ActionCategory("Fusion Tutorial")]
public class FUSION_CheckCondition : FsmStateAction
{
	// Token: 0x06003498 RID: 13464 RVA: 0x00129110 File Offset: 0x00127310
	public override void OnEnter()
	{
		base.OnEnter();
		if (this.condition.EvaluateCondition())
		{
			base.Fsm.Event(this.conditionIsTrue);
		}
		else
		{
			base.Fsm.Event(this.conditionIsFalse);
		}
		base.Finish();
	}

	// Token: 0x04003CAE RID: 15534
	public Condition condition;

	// Token: 0x04003CAF RID: 15535
	public FsmEvent conditionIsTrue;

	// Token: 0x04003CB0 RID: 15536
	public FsmEvent conditionIsFalse;
}
