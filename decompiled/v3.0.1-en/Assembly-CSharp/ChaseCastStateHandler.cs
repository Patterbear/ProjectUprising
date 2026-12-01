using System;
using UnityEngine;

// Token: 0x02000249 RID: 585
[CharacterStateHandler(eCharacterState.ChaseCast)]
public class ChaseCastStateHandler : CharacterStateHandler
{
	// Token: 0x0600136C RID: 4972 RVA: 0x000910DC File Offset: 0x0008F2DC
	protected override void Reset()
	{
		base.Reset();
		this._abilityIndex = 0;
		this._playerController = null;
	}

	// Token: 0x0600136D RID: 4973 RVA: 0x000910F4 File Offset: 0x0008F2F4
	public override void Begin(eCharacterState previousState)
	{
		base.Begin(previousState);
		base.SetDesiredAnimationState(eCharacterStateCommand.Locomotion);
	}

	// Token: 0x0600136E RID: 4974 RVA: 0x00091104 File Offset: 0x0008F304
	public override void Update()
	{
		base.Update();
		if (this._playerController == null)
		{
			base.SetState(eCharacterState.Idle);
			return;
		}
		Vector3 vector;
		if (base.Targeting.AttackTarget != null)
		{
			GameObject attackTarget = base.Targeting.AttackTarget;
			vector = attackTarget.transform.position;
		}
		else
		{
			vector = base.Targeting.MovementTarget.Value;
		}
		if (base.Conditions.CanMove)
		{
			float distSqXZ = GameUtils.GetDistSqXZ(base.Locomotion.Destination, vector);
			if (distSqXZ > 1f)
			{
				base.Locomotion.Destination = vector;
			}
			float magnitude = base.Locomotion.Velocity.magnitude;
			base.AnimController.SetFloat(eCharacterAnimationParameter.Speed, magnitude);
			if (GameUtils.GetDistSqXZ(base.Locomotion.Destination, base.Character.transform.position) < base.Locomotion.ArrivalThreshold)
			{
				base.SetState(eCharacterState.Idle);
				this._playerController.CancelWaitingAbility();
			}
		}
		else
		{
			base.Locomotion.Stop();
			base.AnimController.SetFloat(eCharacterAnimationParameter.Speed, 0f);
			base.SetState(eCharacterState.Idle);
		}
		this._playerController.TryAbility(this._abilityIndex);
		this._canInterruptMove = true;
	}

	// Token: 0x0600136F RID: 4975 RVA: 0x00091258 File Offset: 0x0008F458
	public override void End(eCharacterState newState)
	{
		base.End(newState);
		this._playerController.CancelWaitingAbility();
	}

	// Token: 0x06001370 RID: 4976 RVA: 0x0009126C File Offset: 0x0008F46C
	public void SetWaitingAbility(PlayerController playerController, int abilityIndex)
	{
		this._playerController = playerController;
		this._abilityIndex = abilityIndex;
	}

	// Token: 0x0400104A RID: 4170
	private const float MinDistForRepathSq = 1f;

	// Token: 0x0400104B RID: 4171
	private int _abilityIndex;

	// Token: 0x0400104C RID: 4172
	private PlayerController _playerController;
}
