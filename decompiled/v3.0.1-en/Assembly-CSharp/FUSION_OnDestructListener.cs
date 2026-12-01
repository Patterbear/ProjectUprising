using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x02000697 RID: 1687
[ActionCategory("Fusion AI")]
[HutongGames.PlayMaker.Tooltip("Listens to the OnDestruct event and provides the associated information")]
public class FUSION_OnDestructListener : FUSION_EventListener<OnDestructEvent>
{
	// Token: 0x060033FB RID: 13307 RVA: 0x00126A60 File Offset: 0x00124C60
	protected override void OnEventReceived()
	{
		if (this.monitor == null || this.monitor.GetInstanceID() == this.evt.target.GetInstanceID())
		{
			this.storeKilled.Value = this.evt.target;
			this.storeKiller.Value = this.evt.instigator;
			base.Fsm.Event(this.callEvent);
		}
		else
		{
			Debug.Log("Destructed but not the right monitor");
		}
	}

	// Token: 0x04003C08 RID: 15368
	[UIHint(UIHint.Variable)]
	public GameObject monitor;

	// Token: 0x04003C09 RID: 15369
	[UIHint(UIHint.Variable)]
	public FsmGameObject storeKilled;

	// Token: 0x04003C0A RID: 15370
	[UIHint(UIHint.Variable)]
	public FsmGameObject storeKiller;

	// Token: 0x04003C0B RID: 15371
	public FsmEvent callEvent;
}
