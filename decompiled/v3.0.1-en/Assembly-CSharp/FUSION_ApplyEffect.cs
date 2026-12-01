using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x02000660 RID: 1632
[ActionCategory("Fusion AI")]
public class FUSION_ApplyEffect : FsmStateAction
{
	// Token: 0x0600336F RID: 13167 RVA: 0x001249C4 File Offset: 0x00122BC4
	public override void OnEnter()
	{
		GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.owner);
		GameObject ownerDefaultTarget2 = base.Fsm.GetOwnerDefaultTarget(this.target);
		if (this.effectModel != null && this.effectModel is EffectModel && ownerDefaultTarget != null && ownerDefaultTarget2 != null)
		{
			if (ownerDefaultTarget.GetComponent<GenericEffectReceiver>() == null)
			{
				ownerDefaultTarget.AddComponent<GenericEffectReceiver>();
			}
			if (!this.effectModel.HasBeenPreloaded)
			{
				this.effectModel.Preload();
			}
			EffectContext effectContext = EffectContext.Create();
			if (effectContext != null)
			{
				effectContext.Initialize(ownerDefaultTarget, ownerDefaultTarget2, null);
				this.effectModel.CreateAndCast(ownerDefaultTarget, ownerDefaultTarget2, effectContext);
			}
		}
		base.Finish();
	}

	// Token: 0x04003B64 RID: 15204
	public EffectModel effectModel;

	// Token: 0x04003B65 RID: 15205
	public FsmOwnerDefault owner;

	// Token: 0x04003B66 RID: 15206
	public FsmOwnerDefault target;

	// Token: 0x04003B67 RID: 15207
	public FsmVar var;
}
