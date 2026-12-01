using System;
using EB.Sparx;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x02000672 RID: 1650
[ActionCategory("Fusion")]
public class Fusion_ExitStoneAppearedEventListener : FUSION_EventListener<ExitStoneAppearedEvent>
{
	// Token: 0x0600339B RID: 13211 RVA: 0x00125270 File Offset: 0x00123470
	protected override void OnEventReceived()
	{
		if (!this.filterObjectType || this.evt.exitObjectType == this.exitObjectType)
		{
			base.Fsm.Event(this.callEvent);
		}
	}

	// Token: 0x04003B8E RID: 15246
	public FsmEvent callEvent;

	// Token: 0x04003B8F RID: 15247
	[HideInInspector]
	public bool filterObjectType;

	// Token: 0x04003B90 RID: 15248
	[HideInInspector]
	public eExitObjectType exitObjectType;
}
