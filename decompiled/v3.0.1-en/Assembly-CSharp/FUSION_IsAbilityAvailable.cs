using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x0200068B RID: 1675
[ActionCategory("Fusion AI")]
public class FUSION_IsAbilityAvailable : FsmStateAction
{
	// Token: 0x060033DB RID: 13275 RVA: 0x001261E8 File Offset: 0x001243E8
	public override void OnEnter()
	{
		this._ability = null;
		GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
		if (ownerDefaultTarget != null)
		{
			this._controller = ownerDefaultTarget.GetComponent<Controller>();
			if (this._controller != null)
			{
				this._ability = this._controller.GetAbility(this.abilityIndex.Value);
			}
		}
		if (this._ability == null)
		{
			DebugSystem.LogError("Could not find ability " + this.abilityIndex);
			base.Fsm.Event(this.callOnFalse);
			base.Finish();
			return;
		}
		this.CheckForCondition();
		if (!this.everyFrame)
		{
			base.Finish();
		}
	}

	// Token: 0x060033DC RID: 13276 RVA: 0x001262A4 File Offset: 0x001244A4
	public override void OnUpdate()
	{
		this.CheckForCondition();
	}

	// Token: 0x060033DD RID: 13277 RVA: 0x001262AC File Offset: 0x001244AC
	public void CheckForCondition()
	{
		GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.target);
		if (this._controller.CanFireAbilityOn(this._ability, ownerDefaultTarget, new Vector3?((!(ownerDefaultTarget != null)) ? this.position.Value : ownerDefaultTarget.transform.position)))
		{
			base.Fsm.Event(this.callOnTrue);
		}
		else
		{
			base.Fsm.Event(this.callOnFalse);
		}
	}

	// Token: 0x04003BDA RID: 15322
	public FsmOwnerDefault gameObject;

	// Token: 0x04003BDB RID: 15323
	public FsmInt abilityIndex;

	// Token: 0x04003BDC RID: 15324
	public FsmOwnerDefault target;

	// Token: 0x04003BDD RID: 15325
	public FsmVector3 position;

	// Token: 0x04003BDE RID: 15326
	public FsmEvent callOnTrue;

	// Token: 0x04003BDF RID: 15327
	public FsmEvent callOnFalse;

	// Token: 0x04003BE0 RID: 15328
	public bool everyFrame;

	// Token: 0x04003BE1 RID: 15329
	private Controller _controller;

	// Token: 0x04003BE2 RID: 15330
	private Ability _ability;
}
