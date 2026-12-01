using System;
using HutongGames.PlayMaker;

// Token: 0x02000698 RID: 1688
[ActionCategory("Fusion AI")]
[Tooltip("Triggers the specified event when a character is spawned and stores the spawned object")]
public class FUSION_OnSpawnListener : FUSION_EventListener<OnSpawnEvent>
{
	// Token: 0x060033FD RID: 13309 RVA: 0x00126AF4 File Offset: 0x00124CF4
	protected override void OnEventReceived()
	{
		this.storeGameObjectSpawned.Value = this.evt.target;
		base.Fsm.Event(this.callEvent);
	}

	// Token: 0x04003C0C RID: 15372
	[UIHint(UIHint.Variable)]
	[Tooltip("GameObject spawned")]
	public FsmGameObject storeGameObjectSpawned;

	// Token: 0x04003C0D RID: 15373
	public FsmEvent callEvent;
}
