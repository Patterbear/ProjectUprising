using System;
using UnityEngine;

// Token: 0x02000227 RID: 551
[InputHandler(typeof(BoltAbilityInputHandler), AbilityModel.eInputMode.Bolt, DoesHandleTargetValidation = true)]
public class BoltAbilityInputHandler : IPlayerInputHandler
{
	// Token: 0x060012B7 RID: 4791 RVA: 0x0008D9C8 File Offset: 0x0008BBC8
	public BoltAbilityInputHandler(Ability ability)
	{
		this._ability = ability;
	}

	// Token: 0x170002B8 RID: 696
	// (get) Token: 0x060012B8 RID: 4792 RVA: 0x0008D9D8 File Offset: 0x0008BBD8
	public bool ShouldBeRemoved
	{
		get
		{
			return this._finished;
		}
	}

	// Token: 0x060012B9 RID: 4793 RVA: 0x0008D9E0 File Offset: 0x0008BBE0
	public void Start(PlayerController controller)
	{
		this._playerController = controller;
		this._characterComponent = this._playerController.CharacterComponent;
		this._targeting = this._playerController.Targeting;
		this._readyToCast = false;
		GameObject attackTarget = this._targeting.AttackTarget;
		if (null != attackTarget)
		{
			if (this._ability.IsValidTarget(attackTarget, new Vector3?(attackTarget.transform.position)) == Ability.eCastResult.ReadyToCast)
			{
				this._currentTarget = attackTarget.transform;
				this._lookTarget = new Vector3?(this._currentTarget.position);
			}
			else
			{
				this._targeting.SetAttackTarget(null, true);
				this._targeting.SetMovementTarget(null, true, false);
			}
		}
		this._characterComponent.PreparingAnimationEnded += this.OnPreparingAnimationEnded;
	}

	// Token: 0x060012BA RID: 4794 RVA: 0x0008DAB8 File Offset: 0x0008BCB8
	public bool HandleInputEvent(GameEvent e)
	{
		bool result = false;
		if (e is TouchStartEvent)
		{
			result = true;
		}
		if (e is TouchUpdateEvent || e is TapEvent)
		{
			Transform target;
			Vector3 groundPosition;
			if (e is TouchUpdateEvent)
			{
				TouchUpdateEvent touchUpdateEvent = e as TouchUpdateEvent;
				target = touchUpdateEvent.target;
				groundPosition = touchUpdateEvent.groundPosition;
			}
			else
			{
				TapEvent tapEvent = e as TapEvent;
				target = tapEvent.target;
				groundPosition = tapEvent.groundPosition;
			}
			if (null != target && this._ability.IsValidTarget(target.gameObject, new Vector3?(target.position)) == Ability.eCastResult.ReadyToCast)
			{
				this._currentTarget = target;
				this._lookTarget = new Vector3?(target.position);
				this._currentTargetLocation = null;
			}
			else if (this._ability.IsValidTarget(null, new Vector3?(groundPosition)) == Ability.eCastResult.ReadyToCast)
			{
				this._currentTarget = null;
				this._lookTarget = new Vector3?(groundPosition);
				this._currentTargetLocation = new Vector3?(groundPosition);
			}
			result = true;
		}
		if (e is TouchEndEvent || e is TapEvent)
		{
			if (this._readyToCast)
			{
				this.TryCasting();
			}
			result = true;
		}
		return result;
	}

	// Token: 0x060012BB RID: 4795 RVA: 0x0008DBE8 File Offset: 0x0008BDE8
	public void Update()
	{
		Vector3? lookTarget = this._lookTarget;
		if (lookTarget == null && null != this._currentTarget)
		{
			this._characterComponent.FaceToward(this._currentTarget.position, false);
		}
		else
		{
			Vector3? lookTarget2 = this._lookTarget;
			if (lookTarget2 != null)
			{
				this._characterComponent.FaceToward(this._lookTarget.GetValueOrDefault(), false);
			}
		}
	}

	// Token: 0x060012BC RID: 4796 RVA: 0x0008DC64 File Offset: 0x0008BE64
	public void End()
	{
		this._characterComponent.PreparingAnimationEnded -= this.OnPreparingAnimationEnded;
	}

	// Token: 0x060012BD RID: 4797 RVA: 0x0008DC80 File Offset: 0x0008BE80
	public void OnPreparingAnimationEnded()
	{
		this._readyToCast = true;
		this._characterComponent.PreparingAnimationEnded -= this.OnPreparingAnimationEnded;
		this.TryCasting();
	}

	// Token: 0x060012BE RID: 4798 RVA: 0x0008DCB4 File Offset: 0x0008BEB4
	public void OnAbilityEvent(eEffectEvent eventType)
	{
	}

	// Token: 0x060012BF RID: 4799 RVA: 0x0008DCB8 File Offset: 0x0008BEB8
	private void TryCasting()
	{
		if (null != this._currentTarget && this._ability.IsValidTarget(this._currentTarget.gameObject, new Vector3?(this._currentTarget.position)) == Ability.eCastResult.ReadyToCast)
		{
			this._characterComponent.FaceToward(this._currentTarget.position, true);
			this.CastAndFinish(this._currentTarget.gameObject, this._currentTarget.position);
		}
		else
		{
			Vector3? currentTargetLocation = this._currentTargetLocation;
			if (currentTargetLocation != null && this._ability.IsValidTarget(null, this._currentTargetLocation) == Ability.eCastResult.ReadyToCast)
			{
				this._characterComponent.FaceToward(this._currentTargetLocation.GetValueOrDefault(), true);
				this.CastAndFinish(null, this._currentTargetLocation.GetValueOrDefault());
			}
		}
	}

	// Token: 0x060012C0 RID: 4800 RVA: 0x0008DD90 File Offset: 0x0008BF90
	private void CastAndFinish(GameObject target, Vector3 location)
	{
		this._playerController.CastAbility(this._ability.Index, target, new Vector3?(location));
		this._finished = true;
	}

	// Token: 0x04000E9B RID: 3739
	private bool _finished;

	// Token: 0x04000E9C RID: 3740
	private PlayerController _playerController;

	// Token: 0x04000E9D RID: 3741
	private CharacterComponent _characterComponent;

	// Token: 0x04000E9E RID: 3742
	private CharacterTargetingComponent _targeting;

	// Token: 0x04000E9F RID: 3743
	private Ability _ability;

	// Token: 0x04000EA0 RID: 3744
	private Transform _currentTarget;

	// Token: 0x04000EA1 RID: 3745
	private Vector3? _lookTarget;

	// Token: 0x04000EA2 RID: 3746
	private Vector3? _currentTargetLocation;

	// Token: 0x04000EA3 RID: 3747
	private bool _readyToCast;
}
