using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x0200065F RID: 1631
[ActionCategory("Fusion")]
public class FUSION_AllowHolsteringStateChanges : FsmStateAction
{
	// Token: 0x0600336D RID: 13165 RVA: 0x00124958 File Offset: 0x00122B58
	public override void OnEnter()
	{
		base.OnEnter();
		GameObject character = FUSION_SetLevelSpecificPlayerAnimation.GetCharacter(this.useLocalPlayer, base.Fsm.GetOwnerDefaultTarget(this.characterGameObject));
		if (null != character)
		{
			Holstering component = character.GetComponent<Holstering>();
			if (null != component)
			{
				component.AreHolsteringStateChangesAllowed = this.doAllowHolsteringStateChanges;
			}
		}
		base.Finish();
	}

	// Token: 0x04003B61 RID: 15201
	[RequiredField]
	public FsmOwnerDefault characterGameObject;

	// Token: 0x04003B62 RID: 15202
	public bool useLocalPlayer = true;

	// Token: 0x04003B63 RID: 15203
	public bool doAllowHolsteringStateChanges;
}
