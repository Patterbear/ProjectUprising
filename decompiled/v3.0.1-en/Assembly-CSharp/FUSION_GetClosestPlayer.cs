using System;
using System.Collections.Generic;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x0200067D RID: 1661
[ActionCategory("Fusion AI")]
public class FUSION_GetClosestPlayer : FsmStateAction
{
	// Token: 0x060033B9 RID: 13241 RVA: 0x001259BC File Offset: 0x00123BBC
	public override void OnEnter()
	{
		this.DoCheck();
		if (!this.everyFrame.Value)
		{
			base.Finish();
		}
	}

	// Token: 0x060033BA RID: 13242 RVA: 0x001259DC File Offset: 0x00123BDC
	private void DoCheck()
	{
		GameObject value = null;
		float num = float.PositiveInfinity;
		List<PlayerController> sPlayerControllers = PlayerManager.sPlayerControllers;
		Transform transform = this.GetGameObjectToCheckAgainst();
		for (int i = 0; i < sPlayerControllers.Count; i++)
		{
			float sqrMagnitude = (sPlayerControllers[i].transform.position - transform.position).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				value = sPlayerControllers[i].gameObject;
				num = sqrMagnitude;
			}
		}
		this.storeGameObject.Value = value;
		this.storeDistanceSqr.Value = num;
	}

	// Token: 0x060033BB RID: 13243 RVA: 0x00125A74 File Offset: 0x00123C74
	public override void OnUpdate()
	{
		this.DoCheck();
	}

	// Token: 0x060033BC RID: 13244 RVA: 0x00125A7C File Offset: 0x00123C7C
	public Transform GetGameObjectToCheckAgainst()
	{
		GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObjectToCheckAgainst);
		if (null != ownerDefaultTarget)
		{
			return ownerDefaultTarget.transform;
		}
		return base.Owner.transform;
	}

	// Token: 0x04003BB4 RID: 15284
	public FsmGameObject storeGameObject;

	// Token: 0x04003BB5 RID: 15285
	public FsmFloat storeDistanceSqr;

	// Token: 0x04003BB6 RID: 15286
	public FsmBool everyFrame;

	// Token: 0x04003BB7 RID: 15287
	public FsmOwnerDefault gameObjectToCheckAgainst;
}
