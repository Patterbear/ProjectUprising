using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006C3 RID: 1731
[ActionCategory("Fusion")]
public class FUSION_TriggerTrap : FsmStateAction
{
	// Token: 0x06003475 RID: 13429 RVA: 0x00128A38 File Offset: 0x00126C38
	public override void OnEnter()
	{
		base.OnEnter();
		GameObject value = this.trapGameObject.Value;
		if (value != null)
		{
			TrapComponent component = value.GetComponent<TrapComponent>();
			component.Trigger();
		}
		base.Finish();
	}

	// Token: 0x04003C88 RID: 15496
	public FsmGameObject trapGameObject;
}
