using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x0200065D RID: 1629
[ActionCategory("Fusion")]
public class FUSION_ActivateCharacter : FsmStateAction
{
	// Token: 0x06003369 RID: 13161 RVA: 0x0012488C File Offset: 0x00122A8C
	public override void OnEnter()
	{
		base.OnEnter();
		GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.characterGameObject);
		if (null != ownerDefaultTarget)
		{
			Controller component = ownerDefaultTarget.GetComponent<Controller>();
			if (null != component && null != component.nameUI)
			{
				component.nameUI.SetActive(this.activate);
			}
			ownerDefaultTarget.SetActive(this.activate);
		}
		base.Finish();
	}

	// Token: 0x04003B5E RID: 15198
	[RequiredField]
	public FsmOwnerDefault characterGameObject;

	// Token: 0x04003B5F RID: 15199
	public bool activate = true;
}
