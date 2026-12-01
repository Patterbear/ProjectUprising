using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x02000675 RID: 1653
[ActionCategory("Fusion AI")]
public class FUSION_FireAbility : FsmStateAction
{
	// Token: 0x0600339F RID: 13215 RVA: 0x00125354 File Offset: 0x00123554
	public override void OnEnter()
	{
		if (!NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.Owner, null))
		{
			base.Finish();
			return;
		}
		GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.caster);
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
			base.Finish();
			return;
		}
		this._hasAbilityBeenCast = false;
		if (!this.waitForEndOfCurrentAnimation.Value)
		{
			this.CastAbility();
		}
		else
		{
			this._animController = this._controller.GetComponent<AnimationController>();
		}
	}

	// Token: 0x060033A0 RID: 13216 RVA: 0x00125418 File Offset: 0x00123618
	public override void OnUpdate()
	{
		if ((!this._hasAbilityBeenCast && this.waitForEndOfCurrentAnimation.Value && (this._animController.HasAnimationFinished(0) || this._animController.IsInCharacterState(new eCharacterAnimationState[1]))) || this._animController.IsInCombatState())
		{
			this.CastAbility();
		}
		if (this._hasAbilityBeenCast && (this._ability.State == Ability.eState.Inactive || this._ability.State == Ability.eState.OnCooldown))
		{
			base.Finish();
		}
	}

	// Token: 0x060033A1 RID: 13217 RVA: 0x001254B0 File Offset: 0x001236B0
	private void CastAbility()
	{
		GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.target);
		this._controller.CastAbility(this._ability.Index, ownerDefaultTarget, new Vector3?((!(ownerDefaultTarget != null)) ? this.position.Value : ownerDefaultTarget.transform.position));
		this._hasAbilityBeenCast = true;
		if (!this.waitForAbilityToEnd.Value)
		{
			base.Finish();
		}
	}

	// Token: 0x04003B97 RID: 15255
	public FsmOwnerDefault caster;

	// Token: 0x04003B98 RID: 15256
	public FsmOwnerDefault target;

	// Token: 0x04003B99 RID: 15257
	public FsmVector3 position;

	// Token: 0x04003B9A RID: 15258
	public FsmInt abilityIndex;

	// Token: 0x04003B9B RID: 15259
	public FsmBool waitForAbilityToEnd;

	// Token: 0x04003B9C RID: 15260
	[HutongGames.PlayMaker.Tooltip("Determines whether we want to wait for the end of the current animation or not")]
	public FsmBool waitForEndOfCurrentAnimation;

	// Token: 0x04003B9D RID: 15261
	private Controller _controller;

	// Token: 0x04003B9E RID: 15262
	private AnimationController _animController;

	// Token: 0x04003B9F RID: 15263
	private Ability _ability;

	// Token: 0x04003BA0 RID: 15264
	private bool _hasAbilityBeenCast;
}
