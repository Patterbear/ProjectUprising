using System;
using HutongGames.PlayMaker;

// Token: 0x02000663 RID: 1635
[ActionCategory("Fusion Spawner Behaviour")]
public class Fusion_BossSpawnedEventListener : FUSION_EventListener<BossesSpawnedEvent>
{
	// Token: 0x06003376 RID: 13174 RVA: 0x00124B28 File Offset: 0x00122D28
	protected override void OnEventReceived()
	{
		base.Fsm.Event(this.callEvent);
	}

	// Token: 0x04003B6B RID: 15211
	public FsmEvent callEvent;
}
