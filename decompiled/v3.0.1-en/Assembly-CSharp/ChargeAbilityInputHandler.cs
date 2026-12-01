using System;
using UnityEngine;

// Token: 0x02000246 RID: 582
[InputHandler(typeof(ChargeAbilityInputHandler), AbilityModel.eInputMode.Charged, DoesHandleTargetValidation = true, DoesIgnoreHitEvent = false, DoesStartOnButtonPress = true)]
public class ChargeAbilityInputHandler : IPlayerInputHandler
{
	// Token: 0x06001348 RID: 4936 RVA: 0x00090668 File Offset: 0x0008E868
	public ChargeAbilityInputHandler(Ability ability)
	{
		this._ability = ability;
	}

	// Token: 0x170002D8 RID: 728
	// (get) Token: 0x06001349 RID: 4937 RVA: 0x00090680 File Offset: 0x0008E880
	public bool ShouldBeRemoved
	{
		get
		{
			return this._finished;
		}
	}

	// Token: 0x0600134A RID: 4938 RVA: 0x00090688 File Offset: 0x0008E888
	public void Start(PlayerController controller)
	{
		this._playerController = controller;
		this._characterComponent = this._playerController.CharacterComponent;
		this._animController = this._playerController.GetComponent<AnimationController>();
		this._targetingComponent = this._playerController.Targeting;
		this._muzzle = GameUtils.SearchHierarchyForBone(this._playerController.SkinnedRigPrefab.transform, "muzzle", false, false);
		this._playerController.CastAbility(this._ability.Index, null, null);
		this._animController.OnHitEvent += this.OnHitEvent;
	}

	// Token: 0x0600134B RID: 4939 RVA: 0x00090728 File Offset: 0x0008E928
	public bool HandleInputEvent(GameEvent e)
	{
		if (e is DoubleTapEvent)
		{
			this._trackSelectedTarget = false;
			DoubleTapEvent doubleTapEvent = e as DoubleTapEvent;
			this.UpdateTargetLocation(doubleTapEvent.groundPosition, doubleTapEvent.direction);
		}
		else if (e is TwoFingerTouchStartEvent)
		{
			this._trackSelectedTarget = false;
			TwoFingerTouchStartEvent twoFingerTouchStartEvent = e as TwoFingerTouchStartEvent;
			this.UpdateTargetLocation(twoFingerTouchStartEvent.position1, twoFingerTouchStartEvent.direction1);
		}
		else if (e is TwoFingerTouchUpdateEvent)
		{
			this._trackSelectedTarget = false;
			TwoFingerTouchUpdateEvent twoFingerTouchUpdateEvent = e as TwoFingerTouchUpdateEvent;
			this.UpdateTargetLocation(twoFingerTouchUpdateEvent.position1, twoFingerTouchUpdateEvent.direction1);
		}
		else if (e is TwoFingerTouchEndEvent)
		{
			this._trackSelectedTarget = false;
			this.Finish();
		}
		else if (e is DragFromPlayerGestureStartEvent)
		{
			this._trackSelectedTarget = false;
			DragFromPlayerGestureStartEvent dragFromPlayerGestureStartEvent = e as DragFromPlayerGestureStartEvent;
			if (this._ability.Model.gesture == AbilityModel.eGesture.DragReverse)
			{
				this.ReverseDirectionAndUpdate(dragFromPlayerGestureStartEvent.position, dragFromPlayerGestureStartEvent.direction);
			}
			else
			{
				this.UpdateTargetLocation(dragFromPlayerGestureStartEvent.position, dragFromPlayerGestureStartEvent.direction);
			}
		}
		else if (e is DragFromPlayerGestureUpdateEvent)
		{
			this._trackSelectedTarget = false;
			DragFromPlayerGestureUpdateEvent dragFromPlayerGestureUpdateEvent = e as DragFromPlayerGestureUpdateEvent;
			if (this._ability.Model.gesture == AbilityModel.eGesture.DragReverse)
			{
				this.ReverseDirectionAndUpdate(dragFromPlayerGestureUpdateEvent.position, dragFromPlayerGestureUpdateEvent.direction);
			}
			else
			{
				this.UpdateTargetLocation(dragFromPlayerGestureUpdateEvent.position, dragFromPlayerGestureUpdateEvent.direction);
			}
		}
		else if (e is DragFromPlayerGestureEndEvent)
		{
			this._trackSelectedTarget = false;
			this.Finish();
		}
		else if (e is AbilityButtonEvent)
		{
			this._trackSelectedTarget = true;
			AbilityButtonEvent abilityButtonEvent = e as AbilityButtonEvent;
			if (abilityButtonEvent.Type == AbilityButtonEvent.eType.Press)
			{
				GameObject attackTarget = this._playerController.Targeting.AttackTarget;
				if (attackTarget != null)
				{
					this.UpdateTargetLocationWithEnemy(attackTarget);
				}
				else
				{
					Transform transform = this._playerController.transform;
					this.UpdateTargetLocation(transform.position + this.GetAimHeight() + transform.forward * 2f, transform.forward);
				}
			}
			else if (abilityButtonEvent.Type == AbilityButtonEvent.eType.Release)
			{
				if (this._playerController.Targeting.AttackTarget != null)
				{
					this.UpdateTargetLocationWithEnemy(this._playerController.Targeting.AttackTarget);
				}
				this.Finish();
			}
		}
		return true;
	}

	// Token: 0x0600134C RID: 4940 RVA: 0x0009099C File Offset: 0x0008EB9C
	public void Update()
	{
		if (UserData.ControlScheme != VpadInput.eControlScheme.TouchOnly && this._playerController.VpadInput != null && this._playerController.VpadInput.JoystickPosition != null)
		{
			Vector3 facingDirection = this._playerController.VpadInput.GetFacingDirection();
			GameObject closestEnemyInDirectionAndRange = GameUtils.GetClosestEnemyInDirectionAndRange(this._playerController.transform, facingDirection, this._ability.Model.range);
			if (closestEnemyInDirectionAndRange != null)
			{
				this._playerController.Targeting.SetAttackTarget(closestEnemyInDirectionAndRange, false);
			}
			this.UpdateTargetLocation(this._playerController.transform.position + facingDirection, facingDirection);
			this._ability.UpdateAimDirection(facingDirection);
		}
		else
		{
			this.TrackTarget();
		}
		if (this._chargeComplete)
		{
			this.Finish();
		}
		if (this._ability.State == Ability.eState.Inactive || this._ability.State == Ability.eState.ReadyToCast || this._ability.State == Ability.eState.OnCooldown)
		{
			this._finished = true;
		}
	}

	// Token: 0x0600134D RID: 4941 RVA: 0x00090AB8 File Offset: 0x0008ECB8
	public void OnHitEvent()
	{
		if (!this._finished && this._animController.IsInCastingState())
		{
			this._finished = true;
			this.ApplyHitEffects();
		}
	}

	// Token: 0x0600134E RID: 4942 RVA: 0x00090AF0 File Offset: 0x0008ECF0
	public void End()
	{
		this._animController.OnHitEvent -= this.OnHitEvent;
	}

	// Token: 0x0600134F RID: 4943 RVA: 0x00090B0C File Offset: 0x0008ED0C
	public void OnAbilityEvent(eEffectEvent eventType)
	{
	}

	// Token: 0x06001350 RID: 4944 RVA: 0x00090B10 File Offset: 0x0008ED10
	protected virtual void TrackTarget()
	{
		if (this._trackSelectedTarget)
		{
			if (this._targetingComponent.AttackTarget != null)
			{
				this.UpdateTargetLocationWithEnemy(this._targetingComponent.AttackTarget);
				Vector3 dir = this._targetingComponent.AttackTarget.transform.position - this._playerController.transform.position;
				this._ability.UpdateAimDirection(dir);
			}
			else
			{
				this._ability.UpdateAimDirection(this._playerController.transform.forward);
			}
		}
	}

	// Token: 0x06001351 RID: 4945 RVA: 0x00090BA8 File Offset: 0x0008EDA8
	protected virtual void ReverseDirectionAndUpdate(Vector3 location, Vector3 direction)
	{
		Vector3 position = this._playerController.transform.position;
		Vector3 location2 = position + position - location;
		location2.y = location.y;
		this.UpdateTargetLocation(location2, direction * -1f);
		this._ability.UpdateAimDirection(direction * -1f);
	}

	// Token: 0x06001352 RID: 4946 RVA: 0x00090C0C File Offset: 0x0008EE0C
	protected virtual void UpdateTargetLocationWithEnemy(GameObject enemyTarget)
	{
		Vector3 direction = Vector3.Normalize(enemyTarget.transform.position - this._playerController.transform.position);
		this.UpdateTargetLocation(enemyTarget.transform.position, direction);
	}

	// Token: 0x06001353 RID: 4947 RVA: 0x00090C54 File Offset: 0x0008EE54
	protected virtual void UpdateTargetLocation(Vector3 location, Vector3 direction)
	{
		this._characterComponent.FaceToward(this._playerController.transform.position + direction, false);
		this._ability.UpdatePreparingTarget(location);
		this._location = this._muzzle.position + direction * this._ability.Model.range;
	}

	// Token: 0x06001354 RID: 4948 RVA: 0x00090CBC File Offset: 0x0008EEBC
	protected Vector3 GetAimHeight()
	{
		float y = this._muzzle.position.y - this._playerController.transform.position.y;
		return new Vector3(0f, y, 0f);
	}

	// Token: 0x06001355 RID: 4949 RVA: 0x00090D08 File Offset: 0x0008EF08
	protected virtual void ApplyHitEffects()
	{
	}

	// Token: 0x06001356 RID: 4950 RVA: 0x00090D0C File Offset: 0x0008EF0C
	private void Finish()
	{
		if (!this._animController.IsInCastingState())
		{
			this._chargeComplete = true;
			return;
		}
		this._chargeComplete = false;
		this._characterComponent.FaceToward(this._location, true);
		this._playerController.FinishAbilityAnimation();
	}

	// Token: 0x04001036 RID: 4150
	protected bool _finished;

	// Token: 0x04001037 RID: 4151
	protected Ability _ability;

	// Token: 0x04001038 RID: 4152
	protected PlayerController _playerController;

	// Token: 0x04001039 RID: 4153
	protected CharacterComponent _characterComponent;

	// Token: 0x0400103A RID: 4154
	protected CharacterTargetingComponent _targetingComponent;

	// Token: 0x0400103B RID: 4155
	protected AnimationController _animController;

	// Token: 0x0400103C RID: 4156
	protected Transform _muzzle;

	// Token: 0x0400103D RID: 4157
	protected Vector3 _location;

	// Token: 0x0400103E RID: 4158
	protected bool _trackSelectedTarget = true;

	// Token: 0x0400103F RID: 4159
	protected bool _chargeComplete;
}
