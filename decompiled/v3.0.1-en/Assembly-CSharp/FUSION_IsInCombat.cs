using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x0200068C RID: 1676
[ActionCategory("Fusion AI")]
public class FUSION_IsInCombat : FsmStateAction
{
	// Token: 0x060033DF RID: 13279 RVA: 0x00126340 File Offset: 0x00124540
	public override void OnEnter()
	{
		this.CheckForCondition();
		if (!this.everyFrame)
		{
			base.Finish();
		}
	}

	// Token: 0x060033E0 RID: 13280 RVA: 0x0012635C File Offset: 0x0012455C
	public override void OnUpdate()
	{
		this.CheckForCondition();
	}

	// Token: 0x060033E1 RID: 13281 RVA: 0x00126364 File Offset: 0x00124564
	public void CheckForCondition()
	{
		GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
		if (ownerDefaultTarget != null && ownerDefaultTarget.GetComponent<CombatController>().IsInCombat)
		{
			base.Fsm.Event(this.callEvent);
		}
	}

	// Token: 0x04003BE3 RID: 15331
	public FsmOwnerDefault gameObject;

	// Token: 0x04003BE4 RID: 15332
	public FsmEvent callEvent;

	// Token: 0x04003BE5 RID: 15333
	public bool everyFrame;
}
