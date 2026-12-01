using System;
using HutongGames.PlayMaker;

// Token: 0x020006EF RID: 1775
[ActionCategory("Fusion UI")]
[Tooltip("Triggers when the exit stone or exit button is interacted")]
public class FUSION_ExitInteractionEventListener : FUSION_EventListener<ExitInteractionEvent>
{
	// Token: 0x060034E3 RID: 13539 RVA: 0x00129A6C File Offset: 0x00127C6C
	protected override void OnEventReceived()
	{
		base.Fsm.Event(this.callEvent);
	}

	// Token: 0x04003CE1 RID: 15585
	public FsmEvent callEvent;
}
