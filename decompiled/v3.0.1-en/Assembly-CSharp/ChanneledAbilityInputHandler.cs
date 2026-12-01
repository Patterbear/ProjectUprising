using System;
using UnityEngine;

// Token: 0x02000229 RID: 553
[InputHandler(typeof(ChanneledAbilityInputHandler), AbilityModel.eInputMode.Channeled, DoesHandleTargetValidation = true, DoesIgnoreHitEvent = true, DoesStartOnButtonPress = true)]
public class ChanneledAbilityInputHandler : IPlayerInputHandler
{
	// Token: 0x060012CF RID: 4815 RVA: 0x0008E468 File Offset: 0x0008C668
	public ChanneledAbilityInputHandler(Ability ability)
	{
		this._ability = ability;
	}

	// Token: 0x170002BB RID: 699
	// (get) Token: 0x060012D0 RID: 4816 RVA: 0x0008E478 File Offset: 0x0008C678
	public bool ShouldBeRemoved
	{
		get
		{
			return this._finished;
		}
	}

	// Token: 0x170002BC RID: 700
	// (get) Token: 0x060012D1 RID: 4817 RVA: 0x0008E480 File Offset: 0x0008C680
	private float TickTime
	{
		get
		{
			return this._baseTickTime / this._statsComponent.GetAttackRate();
		}
	}

	// Token: 0x060012D2 RID: 4818 RVA: 0x0008E494 File Offset: 0x0008C694
	public void Start(PlayerController controller)
	{
		this._playerController = controller;
		this._characterComponent = this._playerController.CharacterComponent;
		this._statsComponent = this._playerController.Stats;
		this._targetingComponent = this._playerController.Targeting;
		this._baseTickTime = this._ability.Model.channeledEffectsTickTime;
		this._startTime = Time.time;
		this._animController = this._playerController.GetComponent<AnimationController>();
		this._animController.OnHitEvent += this.OnHitEvent;
		this._playerController.CastAbility(this._ability.Index, null, null);
		this._muzzle = GameUtils.SearchHierarchyForBone(this._playerController.SkinnedRigPrefab.transform, "muzzle", false, false);
	}

	// Token: 0x060012D3 RID: 4819 RVA: 0x0008E568 File Offset: 0x0008C768
	public bool HandleInputEvent(GameEvent e)
	{
		if (null != this._lockedEnemyTarget && !(e is AbilityButtonEvent))
		{
			return true;
		}
		if (e is DoubleTapEvent)
		{
			DoubleTapEvent doubleTapEvent = e as DoubleTapEvent;
			this._fireOnce = true;
			this.UpdateTargetLocation(doubleTapEvent.groundPosition, doubleTapEvent.direction);
		}
		else if (e is TouchEndEvent)
		{
			this.Finish();
		}
		else if (e is TwoFingerTouchStartEvent)
		{
			TwoFingerTouchStartEvent twoFingerTouchStartEvent = e as TwoFingerTouchStartEvent;
			this.UpdateTargetLocation(twoFingerTouchStartEvent.position1, twoFingerTouchStartEvent.direction1);
		}
		else if (e is TwoFingerTouchUpdateEvent)
		{
			TwoFingerTouchUpdateEvent twoFingerTouchUpdateEvent = e as TwoFingerTouchUpdateEvent;
			this.UpdateTargetLocation(twoFingerTouchUpdateEvent.position1, twoFingerTouchUpdateEvent.direction1);
		}
		else if (e is TwoFingerTouchEndEvent)
		{
			this.Finish();
		}
		else if (e is DragFromPlayerGestureStartEvent)
		{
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
			this.Finish();
		}
		else if (e is AbilityButtonEvent)
		{
			AbilityButtonEvent abilityButtonEvent = e as AbilityButtonEvent;
			if (abilityButtonEvent.Type == AbilityButtonEvent.eType.Press)
			{
				this._startedFromButton = true;
			}
			else if (abilityButtonEvent.Type == AbilityButtonEvent.eType.Release)
			{
				if (this._hasFired)
				{
					this.Finish();
				}
				else
				{
					this._fireOnce = true;
					this.Fire();
				}
			}
		}
		return true;
	}

	// Token: 0x060012D4 RID: 4820 RVA: 0x0008E764 File Offset: 0x0008C964
	public void Update()
	{
		if (UserData.ControlScheme == VpadInput.eControlScheme.TouchOnly || (this._playerController.VpadInput != null && this._playerController.VpadInput.JoystickPosition == null))
		{
			if (this._startedFromButton && this._targetingComponent.AttackTarget != null && this._targetingComponent.AttackTarget != this._lockedEnemyTarget && this._targetingComponent.AttackTarget != this._playerController.gameObject)
			{
				this._lockedEnemyTarget = this._targetingComponent.AttackTarget;
			}
			if (null != this._lockedEnemyTarget && this._lockedEnemyTarget.GetComponent<BaseStatsComponent>().IsAlive)
			{
				this.UpdateTargetLocationWithEnemy(this._lockedEnemyTarget);
			}
			else if (this._startedFromButton)
			{
				this.AutoFindTarget();
			}
		}
		else if (this._playerController.VpadInput != null)
		{
			Vector3 facingDirection = this._playerController.VpadInput.GetFacingDirection();
			GameObject closestEnemyInDirectionAndRange = GameUtils.GetClosestEnemyInDirectionAndRange(this._playerController.transform, facingDirection, this._ability.Model.range);
			if (closestEnemyInDirectionAndRange != null)
			{
				this._playerController.Targeting.SetAttackTarget(closestEnemyInDirectionAndRange, false);
			}
			this.UpdateTargetLocation(this._muzzle.position + facingDirection * this._ability.Model.range, facingDirection);
			this._ability.UpdateAimDirection(facingDirection);
		}
		Vector3? targetLocation = this._targetLocation;
		if (targetLocation != null)
		{
			this._characterComponent.FaceToward(this._targetLocation.GetValueOrDefault(), false);
			if (!this._fireOnce && this.TickTime > 0f && this._hasHitCurveHit && Time.time >= this._nextTickTime)
			{
				this.Fire();
			}
		}
		if (this._playerController.CharacterComponent.State != eCharacterState.Casting)
		{
			this.Finish();
			this._playerController.TurnOffAllReticles();
		}
	}

	// Token: 0x060012D5 RID: 4821 RVA: 0x0008E998 File Offset: 0x0008CB98
	public void End()
	{
		DebugSystem.Log("ChanneledAbilityInputHandler End", LogType.Log);
		this._playerController.EndAbility(this._ability.Index);
		this._animController.OnHitEvent -= this.OnHitEvent;
	}

	// Token: 0x060012D6 RID: 4822 RVA: 0x0008E9E0 File Offset: 0x0008CBE0
	public void OnAbilityEvent(eEffectEvent eventType)
	{
	}

	// Token: 0x060012D7 RID: 4823 RVA: 0x0008E9E4 File Offset: 0x0008CBE4
	protected void OnHitEvent()
	{
		Vector3? targetLocation = this._targetLocation;
		if (targetLocation != null && !this._hasHitCurveHit)
		{
			this.Fire();
			this._hasHitCurveHit = true;
		}
	}

	// Token: 0x060012D8 RID: 4824 RVA: 0x0008EA1C File Offset: 0x0008CC1C
	private void AutoFindTarget()
	{
		GameObject attackTarget = this._playerController.Targeting.AttackTarget;
		if (attackTarget != this._playerController.gameObject)
		{
			this._lockedEnemyTarget = attackTarget;
		}
		if (this._lockedEnemyTarget == null)
		{
			Transform transform = this._playerController.transform;
			this._lockedEnemyTarget = this._playerController.FindTargetInRadius(this._ability.Model.range, false, false, false);
			if (this._lockedEnemyTarget == null)
			{
				this.UpdateTargetLocation(transform.position + transform.forward * this._ability.Model.range, transform.forward);
			}
		}
		this._targetingComponent.SetAttackTarget(this._lockedEnemyTarget, false);
	}

	// Token: 0x060012D9 RID: 4825 RVA: 0x0008EAF0 File Offset: 0x0008CCF0
	protected virtual void ReverseDirectionAndUpdate(Vector3 targetLocation, Vector3 direction)
	{
		Vector3 position = this._playerController.transform.position;
		(position - targetLocation + position).y = targetLocation.y;
		Vector3 vector = direction * -1f;
		vector.y = 0f;
		this.UpdateTargetLocation(this._muzzle.position + vector * this._ability.Model.range, vector);
	}

	// Token: 0x060012DA RID: 4826 RVA: 0x0008EB70 File Offset: 0x0008CD70
	protected virtual void UpdateTargetLocationWithEnemy(GameObject enemyTarget)
	{
		float num = this._muzzle.position.y - this._playerController.transform.position.y;
		Vector3 vector = enemyTarget.transform.position;
		vector.y += num;
		Vector3 vector2 = Vector3.Normalize(enemyTarget.transform.position - this._playerController.transform.position);
		if ((vector - this._playerController.transform.position).sqrMagnitude > this._ability.Model.range * this._ability.Model.range)
		{
			vector = this._playerController.transform.position + vector2 * this._ability.Model.range;
		}
		this.UpdateTargetLocation(vector, vector2);
	}

	// Token: 0x060012DB RID: 4827 RVA: 0x0008EC68 File Offset: 0x0008CE68
	protected virtual void UpdateTargetLocation(Vector3 targetLocation, Vector3 direction)
	{
		float sqrMagnitude = (targetLocation - this._playerController.transform.position).sqrMagnitude;
		if (sqrMagnitude > 1f)
		{
			this._targetLocation = new Vector3?(targetLocation);
		}
	}

	// Token: 0x060012DC RID: 4828 RVA: 0x0008ECAC File Offset: 0x0008CEAC
	protected virtual void Fire()
	{
		DebugSystem.Log("ChanneledAbilityInputHandler Fire", LogType.Log);
		if ((this._hasFired && this._fireOnce) || !this._ability.CanFire)
		{
			return;
		}
		this._hasFired = true;
		this._characterComponent.FaceToward(this._targetLocation.GetValueOrDefault(), true);
		this._playerController.ApplyAbility(this._ability.Index, null, new Vector3?(this._targetLocation.GetValueOrDefault()));
		if (this._fireOnce)
		{
			this.Finish();
		}
		else
		{
			this._nextTickTime = Time.time + this.TickTime;
		}
	}

	// Token: 0x060012DD RID: 4829 RVA: 0x0008ED58 File Offset: 0x0008CF58
	private void Finish()
	{
		DebugSystem.Log("ChanneledAbilityInputHandler Finish", LogType.Log);
		this._finished = true;
	}

	// Token: 0x04000EA8 RID: 3752
	protected const float MIN_DIST_FROM_PLAYER = 1f;

	// Token: 0x04000EA9 RID: 3753
	protected bool _finished;

	// Token: 0x04000EAA RID: 3754
	protected PlayerController _playerController;

	// Token: 0x04000EAB RID: 3755
	protected CharacterTargetingComponent _targetingComponent;

	// Token: 0x04000EAC RID: 3756
	protected StatsComponent _statsComponent;

	// Token: 0x04000EAD RID: 3757
	protected AnimationController _animController;

	// Token: 0x04000EAE RID: 3758
	protected Transform _muzzle;

	// Token: 0x04000EAF RID: 3759
	protected CharacterComponent _characterComponent;

	// Token: 0x04000EB0 RID: 3760
	protected Ability _ability;

	// Token: 0x04000EB1 RID: 3761
	protected Vector3? _targetLocation;

	// Token: 0x04000EB2 RID: 3762
	protected GameObject _target;

	// Token: 0x04000EB3 RID: 3763
	protected bool _fireOnce;

	// Token: 0x04000EB4 RID: 3764
	protected float _startTime;

	// Token: 0x04000EB5 RID: 3765
	protected float _baseTickTime;

	// Token: 0x04000EB6 RID: 3766
	protected float _nextTickTime;

	// Token: 0x04000EB7 RID: 3767
	protected GameObject _lockedEnemyTarget;

	// Token: 0x04000EB8 RID: 3768
	protected bool _hasFired;

	// Token: 0x04000EB9 RID: 3769
	protected GameObject _lastTarget;

	// Token: 0x04000EBA RID: 3770
	protected bool _hasHitCurveHit;

	// Token: 0x04000EBB RID: 3771
	protected bool _startedFromButton;
}
