using System;
using HutongGames.PlayMaker;

// Token: 0x020006B4 RID: 1716
[ActionCategory("Fusion AI")]
public class FUSION_SpawnerFinishedSpawningEventListener : FUSION_EventListener<SpawnerFinishedSpawningEvent>
{
	// Token: 0x0600344C RID: 13388 RVA: 0x00127CB8 File Offset: 0x00125EB8
	protected override void OnEventReceived()
	{
		base.Fsm.Event(this.callEvent);
	}

	// Token: 0x04003C5E RID: 15454
	public FsmEvent callEvent;
}
