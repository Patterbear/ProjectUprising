using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006A5 RID: 1701
[ActionCategory("Fusion")]
public class FUSION_SetPropAnimationState : FsmStateAction
{
	// Token: 0x06003421 RID: 13345 RVA: 0x0012739C File Offset: 0x0012559C
	public override void OnEnter()
	{
		if (this.gameObject != null)
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget)
			{
				this._animators = ownerDefaultTarget.GetComponentsInChildren<Animator>();
			}
		}
		if (this._animators == null || this._animators.Length == 0)
		{
			Debug.LogError("Unable to locate Animator component");
			base.Finish();
			return;
		}
		foreach (Animator animator in this._animators)
		{
			int stateNameHash = Animator.StringToHash("Base Layer." + this.animState.ToString());
			animator.Play(stateNameHash);
		}
		base.Finish();
	}

	// Token: 0x04003C35 RID: 15413
	public FsmOwnerDefault gameObject;

	// Token: 0x04003C36 RID: 15414
	public FUSION_SetPropAnimationState.ePropAnimationState animState;

	// Token: 0x04003C37 RID: 15415
	private Animator[] _animators;

	// Token: 0x020006A6 RID: 1702
	public enum ePropAnimationState
	{
		// Token: 0x04003C39 RID: 15417
		Idle,
		// Token: 0x04003C3A RID: 15418
		Open,
		// Token: 0x04003C3B RID: 15419
		Close,
		// Token: 0x04003C3C RID: 15420
		Docked
	}
}
