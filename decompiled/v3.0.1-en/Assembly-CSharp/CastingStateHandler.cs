using System;
using UnityEngine;

// Token: 0x02000228 RID: 552
[CharacterStateHandler(eCharacterState.Casting)]
public class CastingStateHandler : CharacterStateHandler
{
	// Token: 0x170002B9 RID: 697
	// (get) Token: 0x060012C2 RID: 4802 RVA: 0x0008DDCC File Offset: 0x0008BFCC
	public Ability Ability
	{
		get
		{
			return this._ability;
		}
	}

	// Token: 0x170002BA RID: 698
	// (get) Token: 0x060012C3 RID: 4803 RVA: 0x0008DDD4 File Offset: 0x0008BFD4
	public bool CanInterruptAbilityAnimation
	{
		get
		{
			return this._canInterruptAbilityAnimation;
		}
	}

	// Token: 0x060012C4 RID: 4804 RVA: 0x0008DDDC File Offset: 0x0008BFDC
	protected override void Reset()
	{
		base.Reset();
		this._castingAnimationStarted = false;
		this._castingStartTime = 0f;
		this._canInterruptAbilityAnimation = false;
		this._ability = null;
	}

	// Token: 0x060012C5 RID: 4805 RVA: 0x0008DE10 File Offset: 0x0008C010
	public override void Begin(eCharacterState previousState)
	{
		base.Begin(previousState);
		base.Targeting.SetMovementTarget(null, true, false);
		base.Targeting.OnAttackTargetChanged += this.OnAttackTargetChanged;
		base.AnimController.OnHitEvent += this.OnHitEvent;
	}

	// Token: 0x060012C6 RID: 4806 RVA: 0x0008DE68 File Offset: 0x0008C068
	public override void Update()
	{
		base.Update();
		if (this._castingAnimationStarted && !this._canInterruptAbilityAnimation && base.AnimController.IsEventActive(eAnimationEvent.InterruptMove))
		{
			this._canInterruptAbilityAnimation = true;
		}
		if (this._canInterruptAbilityAnimation && base.Targeting.AttackTarget != null && base.Combat.IsInRangeOfTarget() && (this._ability.State == Ability.eState.OnCooldown || this._ability.State == Ability.eState.Inactive))
		{
			this.InterruptCasting(eCharacterState.Idle);
		}
		float num = Time.time - this._castingStartTime;
		if (!this._castingAnimationStarted && !base.AnimController.IsInTransition() && (base.AnimController.IsInCastingState() || num > 1f))
		{
			this._castingAnimationStarted = true;
			base.AnimController.SetBool(eCharacterAnimationParameter.RestartCastingAnimation, false);
		}
		if (this._castingAnimationStarted && !base.AnimController.IsInCastingState() && this._ability.State != Ability.eState.WindDown)
		{
			if (base.IsPlayer && base.Targeting.MovementTarget != null)
			{
				base.SetState(eCharacterState.Move);
			}
			else
			{
				base.SetState(eCharacterState.Idle);
			}
			this._castingAnimationStarted = false;
		}
		if (!base.IsPlayer && base.Controller.Targeting.AttackTarget != null && (this._ability.Model.inputMode == AbilityModel.eInputMode.SingleTarget || this._ability.Model.inputMode == AbilityModel.eInputMode.FriendlyTarget || this._ability.Model.inputMode == AbilityModel.eInputMode.RandomTargets))
		{
			RotationController rotationController = base.Controller.gameObject.FusionGetComponent<RotationController>();
			rotationController.StartLookingAtPosition(new Vector3?(base.Controller.Targeting.AttackTarget.transform.position), RotationController.eRemovalStratagy.OnAlignment);
		}
		if (!base.Conditions.CanUseAbilities)
		{
			DebugSystem.Log("Ending casting ability because CanUseAbilities is false", LogType.Log);
			base.Character.FusionGetComponent<Controller>().InterruptAbility();
		}
	}

	// Token: 0x060012C7 RID: 4807 RVA: 0x0008E090 File Offset: 0x0008C290
	public void OnHitEvent()
	{
		if (base.AnimController.IsInCastingState())
		{
			base.Character.FireCastingHitEvent();
		}
	}

	// Token: 0x060012C8 RID: 4808 RVA: 0x0008E0B0 File Offset: 0x0008C2B0
	public override void End(eCharacterState newState)
	{
		base.End(newState);
		base.AnimController.SetPlaybackSpeed(1f);
		base.AnimController.OnHitEvent -= this.OnHitEvent;
		if (this._ability.IsActive)
		{
			base.Character.FusionGetComponent<Controller>().InterruptAbility();
		}
		base.Targeting.OnAttackTargetChanged -= this.OnAttackTargetChanged;
		if (this._ability.Model.hideEquippedWeapon)
		{
			base.Character.OnShowWeaponEvent();
		}
		RotationController rotationController = base.Controller.gameObject.FusionGetComponent<RotationController>();
		rotationController.SetRotationOverride(null);
	}

	// Token: 0x060012C9 RID: 4809 RVA: 0x0008E15C File Offset: 0x0008C35C
	public void StartCasting(Ability ability, int animationClip, bool isComplex = false)
	{
		base.Locomotion.Stop();
		base.AnimController.SetFloat(eCharacterAnimationParameter.CastingAnimation, (float)animationClip);
		base.AnimController.SetBool(eCharacterAnimationParameter.CastIsComplex, isComplex);
		base.AnimController.SetBool(eCharacterAnimationParameter.InterruptCast, false);
		this._canInterruptAbilityAnimation = false;
		this._castingAnimationStarted = false;
		this._castingStartTime = Time.time;
		this._ability = ability;
		base.SetDesiredAnimationState(eCharacterStateCommand.Casting);
		if (this._ability.Model.useAttackSpeed)
		{
			base.AnimController.SetPlaybackSpeed(base.Stats.GetAttackRate());
		}
		if (base.AnimController.IsInCharacterState(new eCharacterAnimationState[]
		{
			eCharacterAnimationState.CastStart
		}))
		{
			base.AnimController.RestartCurrentAnimation(0);
		}
		else if (base.AnimController.IsInCharacterState(new eCharacterAnimationState[]
		{
			eCharacterAnimationState.CastLoop,
			eCharacterAnimationState.CastEnd
		}))
		{
			base.AnimController.SetBool(eCharacterAnimationParameter.RestartCastingAnimation, true);
		}
		if (this._ability.Model.hideEquippedWeapon)
		{
			base.Character.OnHideWeaponEvent();
		}
		if (this._ability.Model.inputMode != AbilityModel.eInputMode.SelfTarget && (this._ability.RequestedTarget != null || this._ability.RequestedPosition != null))
		{
			RotationController rotationController = base.Controller.gameObject.FusionGetComponent<RotationController>();
			if (this._ability.Model.maxTurningTrackingRate <= 0.001f)
			{
				rotationController.StartLookingAtPosition((!(this._ability.RequestedTarget != null)) ? this._ability.RequestedPosition : new Vector3?(this._ability.RequestedTarget.transform.position), RotationController.eRemovalStratagy.OnAlignment);
			}
			else
			{
				float speedDegreesPerSecond = this._ability.Model.maxTurningTrackingRate * (1f / Time.deltaTime);
				rotationController.SetRotationOverride(new SpeedRotationOverrideData(speedDegreesPerSecond));
			}
		}
	}

	// Token: 0x060012CA RID: 4810 RVA: 0x0008E34C File Offset: 0x0008C54C
	public void EndCasting()
	{
		DebugSystem.Log("Ending cast, setting back to idle state", LogType.Log);
		if (base.Targeting.MovementTarget != null)
		{
			base.SetDesiredAnimationState(eCharacterStateCommand.Locomotion);
		}
		else
		{
			base.SetDesiredAnimationState(eCharacterStateCommand.Idle);
		}
	}

	// Token: 0x060012CB RID: 4811 RVA: 0x0008E390 File Offset: 0x0008C590
	public void InterruptCasting(eCharacterState newState)
	{
		base.AnimController.SetBool(eCharacterAnimationParameter.InterruptCast, true);
		base.SetState(newState);
	}

	// Token: 0x060012CC RID: 4812 RVA: 0x0008E3A8 File Offset: 0x0008C5A8
	public override void IssueAttackCommand(GameObject target)
	{
		if (this._ability.Model.canMoveWhileCasting)
		{
			base.Locomotion.Destination = target.transform.position;
		}
		else
		{
			base.IssueAttackCommand(target);
		}
	}

	// Token: 0x060012CD RID: 4813 RVA: 0x0008E3EC File Offset: 0x0008C5EC
	public override void IssueMoveCommand(Vector3 position)
	{
		if (this._ability.Model.canMoveWhileCasting)
		{
			base.Locomotion.Destination = position;
		}
		else
		{
			base.IssueMoveCommand(position);
		}
	}

	// Token: 0x060012CE RID: 4814 RVA: 0x0008E428 File Offset: 0x0008C628
	private void OnAttackTargetChanged(GameObject newTarget)
	{
		if (!(base.Controller is EnemyController))
		{
			return;
		}
		if (newTarget != null && this._canInterruptAbilityAnimation)
		{
			this.InterruptCasting(eCharacterState.AttackTarget);
			return;
		}
	}

	// Token: 0x04000EA4 RID: 3748
	private bool _castingAnimationStarted;

	// Token: 0x04000EA5 RID: 3749
	private float _castingStartTime;

	// Token: 0x04000EA6 RID: 3750
	private bool _canInterruptAbilityAnimation;

	// Token: 0x04000EA7 RID: 3751
	private Ability _ability;
}
