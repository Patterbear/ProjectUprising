using System;
using HutongGames.PlayMaker;

// Token: 0x020006BE RID: 1726
[ActionCategory("Fusion AI")]
public class FUSION_TargetLostEventListener : FUSION_EventListener<SpawnerEnemiesAggroEvent>
{
	// Token: 0x06003467 RID: 13415 RVA: 0x001284E4 File Offset: 0x001266E4
	protected override void OnEventReceived()
	{
		if (this.evt.target == base.Owner && !this.evt.isAggroStarting)
		{
			base.Fsm.Event(this.callEvent);
		}
	}

	// Token: 0x04003C79 RID: 15481
	public FsmEvent callEvent;
}
