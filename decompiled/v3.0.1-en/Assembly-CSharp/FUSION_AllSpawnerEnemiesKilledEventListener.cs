using System;
using HutongGames.PlayMaker;

// Token: 0x0200065E RID: 1630
[ActionCategory("Fusion AI")]
public class FUSION_AllSpawnerEnemiesKilledEventListener : FUSION_EventListener<AllSpawnerEnemiesKilledEvent>
{
	// Token: 0x0600336B RID: 13163 RVA: 0x0012490C File Offset: 0x00122B0C
	protected override void OnEventReceived()
	{
		if (this.evt.spawner == base.Owner)
		{
			base.Fsm.Event(this.callEvent);
		}
	}

	// Token: 0x04003B60 RID: 15200
	public FsmEvent callEvent;
}
