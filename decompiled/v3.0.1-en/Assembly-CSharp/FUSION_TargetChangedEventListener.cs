using System;
using HutongGames.PlayMaker;

// Token: 0x020006BD RID: 1725
[ActionCategory("Fusion AI")]
public class FUSION_TargetChangedEventListener : FUSION_EventListener<TargetChangedEvent>
{
	// Token: 0x06003465 RID: 13413 RVA: 0x00128418 File Offset: 0x00126618
	protected override void OnEventReceived()
	{
		if (this.evt.owner != null && this.evt.owner == base.Owner)
		{
			FsmGameObject fsmGameObject = base.Fsm.Variables.FindFsmGameObject("AITarget");
			if (fsmGameObject != null)
			{
				fsmGameObject.Value = this.evt.newTarget;
			}
			if (this.evt.newTarget == null || !this.evt.newTarget.GetComponent<StatsComponent>().IsAlive)
			{
				base.Fsm.Event(this.invalidTargetEvent);
			}
			else
			{
				base.Fsm.Event(this.validTargetEvent);
			}
		}
	}

	// Token: 0x04003C77 RID: 15479
	public FsmEvent validTargetEvent;

	// Token: 0x04003C78 RID: 15480
	public FsmEvent invalidTargetEvent;
}
