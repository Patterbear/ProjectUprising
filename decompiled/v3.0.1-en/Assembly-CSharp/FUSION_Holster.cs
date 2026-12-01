using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x02000687 RID: 1671
[ActionCategory("Fusion")]
public class FUSION_Holster : FsmStateAction
{
	// Token: 0x060033D3 RID: 13267 RVA: 0x001260A4 File Offset: 0x001242A4
	public override void OnEnter()
	{
		base.OnEnter();
		GameObject character = FUSION_SetLevelSpecificPlayerAnimation.GetCharacter(this.useLocalPlayer, base.Fsm.GetOwnerDefaultTarget(this.characterGameObject));
		if (null != character)
		{
			Holstering component = character.GetComponent<Holstering>();
			if (null != component)
			{
				if (this.doHolster)
				{
					component.Holster();
				}
				else
				{
					component.Unholster();
				}
			}
		}
		base.Finish();
	}

	// Token: 0x04003BD3 RID: 15315
	[RequiredField]
	public FsmOwnerDefault characterGameObject;

	// Token: 0x04003BD4 RID: 15316
	public bool useLocalPlayer = true;

	// Token: 0x04003BD5 RID: 15317
	public bool doHolster;
}
