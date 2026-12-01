using System;
using UnityEngine;

// Token: 0x02000248 RID: 584
[CharacterStateHandler(eCharacterState.ChargeAttack)]
public class ChargeAttackStateHandler : CharacterStateHandler
{
	// Token: 0x170002DB RID: 731
	// (get) Token: 0x06001362 RID: 4962 RVA: 0x00090E90 File Offset: 0x0008F090
	public bool IsCharging
	{
		get
		{
			return base.AnimController.IsInCharacterState(new eCharacterAnimationState[]
			{
				eCharacterAnimationState.BeginCharge,
				eCharacterAnimationState.LoopCharge,
				eCharacterAnimationState.ReleaseCharge
			});
		}
	}

	// Token: 0x06001363 RID: 4963 RVA: 0x00090EC0 File Offset: 0x0008F0C0
	protected override void Reset()
	{
		base.Reset();
		this._target = null;
		this._hasFired = false;
		this._hasReleased = false;
		this._timeHeld = 0f;
	}

	// Token: 0x06001364 RID: 4964 RVA: 0x00090EF4 File Offset: 0x0008F0F4
	public override void Begin(eCharacterState previousState)
	{
		base.Begin(previousState);
		base.SetDesiredAnimationState(eCharacterStateCommand.ChargeAttack);
		base.AnimController.OnHitEvent += this.OnHitEvent;
	}

	// Token: 0x06001365 RID: 4965 RVA: 0x00090F28 File Offset: 0x0008F128
	public override void Update()
	{
		base.Update();
		if (this._target == null || !base.Conditions.CanUseCombat || !this._target.GetComponent<BaseStatsComponent>().IsAlive)
		{
			base.SetState(eCharacterState.Idle);
			return;
		}
		base.FaceToward(this._target.transform.position, false);
		if (this._hasFired && !this.IsCharging)
		{
			base.SetState(eCharacterState.Idle);
		}
	}

	// Token: 0x06001366 RID: 4966 RVA: 0x00090FB0 File Offset: 0x0008F1B0
	public void OnHitEvent()
	{
		if (this._hasReleased && !this._hasFired)
		{
			base.Combat.ChargeAttack(this._target, this._timeHeld);
			this._hasFired = true;
		}
	}

	// Token: 0x06001367 RID: 4967 RVA: 0x00090FF4 File Offset: 0x0008F1F4
	public override void End(eCharacterState newState)
	{
		base.End(newState);
		base.AnimController.OnHitEvent -= this.OnHitEvent;
		base.Combat.CancelChargeAttack();
		if (this._target != null && this._target.GetComponent<BaseStatsComponent>().IsAlive)
		{
			base.Targeting.SetAttackTarget(this._target, true);
		}
	}

	// Token: 0x06001368 RID: 4968 RVA: 0x00091064 File Offset: 0x0008F264
	public void BeginChargeAttack(GameObject target)
	{
		this._target = target;
		base.Combat.StartChargeAttack(target);
	}

	// Token: 0x06001369 RID: 4969 RVA: 0x0009107C File Offset: 0x0008F27C
	public void Fire(float timeHeld)
	{
		this._timeHeld = timeHeld;
		this._hasReleased = true;
	}

	// Token: 0x0600136A RID: 4970 RVA: 0x0009108C File Offset: 0x0008F28C
	public override void IssueMoveCommand(Vector3 position)
	{
		if (base.Combat.CanMoveAndAttack)
		{
			base.Targeting.SetAttackTarget(this._target, true);
			base.Locomotion.Destination = position;
		}
		else
		{
			base.IssueMoveCommand(position);
		}
	}

	// Token: 0x04001046 RID: 4166
	private GameObject _target;

	// Token: 0x04001047 RID: 4167
	private bool _hasFired;

	// Token: 0x04001048 RID: 4168
	private bool _hasReleased;

	// Token: 0x04001049 RID: 4169
	private float _timeHeld;
}
