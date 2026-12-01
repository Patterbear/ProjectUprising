using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x0200068D RID: 1677
[ActionCategory("Fusion AI")]
public class FUSION_IsPathing : FsmStateAction
{
	// Token: 0x060033E3 RID: 13283 RVA: 0x001263B8 File Offset: 0x001245B8
	public override void OnEnter()
	{
		GameObject gameObject = (this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner;
		if (gameObject != null)
		{
			LocomotionComponentAPP component = gameObject.GetComponent<LocomotionComponentAPP>();
			if (component != null)
			{
				this.storeBool.Value = Mathf.Approximately(component.RemainingDistance, 0f);
				if (this.storeBool.Value)
				{
					base.Fsm.Event(this.sendEventOnTrue);
				}
				else
				{
					base.Fsm.Event(this.sendEventOnFalse);
				}
			}
		}
	}

	// Token: 0x04003BE6 RID: 15334
	public FsmOwnerDefault gameObject;

	// Token: 0x04003BE7 RID: 15335
	public FsmBool storeBool;

	// Token: 0x04003BE8 RID: 15336
	public FsmEvent sendEventOnTrue;

	// Token: 0x04003BE9 RID: 15337
	public FsmEvent sendEventOnFalse;
}
