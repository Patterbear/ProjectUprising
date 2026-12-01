using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006F7 RID: 1783
[ActionCategory("Fusion Utils")]
public class FUSION_SetColliderEnabled : FsmStateAction
{
	// Token: 0x060034F6 RID: 13558 RVA: 0x00129D34 File Offset: 0x00127F34
	public override void OnEnter()
	{
		base.OnEnter();
		if (!this.target.IsNone)
		{
			Collider component = this.target.Value.GetComponent<Collider>();
			if (component != null)
			{
				component.enabled = this.enabled.Value;
			}
		}
		base.Finish();
	}

	// Token: 0x04003CEC RID: 15596
	public FsmGameObject target;

	// Token: 0x04003CED RID: 15597
	public FsmBool enabled;
}
