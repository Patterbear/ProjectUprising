using System;
using HutongGames.PlayMaker;

// Token: 0x02000688 RID: 1672
[ActionCategory("Fusion AI")]
public class FUSION_InitialAggroEventListener : FUSION_EventListener<SpawnerEnemiesAggroEvent>
{
	// Token: 0x060033D5 RID: 13269 RVA: 0x00126120 File Offset: 0x00124320
	protected override void OnEventReceived()
	{
		if (this.evt.target == base.Owner && this.evt.isAggroStarting)
		{
			base.Fsm.Event(this.callEvent);
		}
	}

	// Token: 0x04003BD6 RID: 15318
	public FsmEvent callEvent;
}
