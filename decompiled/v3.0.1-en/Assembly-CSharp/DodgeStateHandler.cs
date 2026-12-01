using System;
using UnityEngine;

// Token: 0x02000250 RID: 592
[CharacterStateHandler(eCharacterState.Dodge)]
public class DodgeStateHandler : CharacterStateHandler
{
	// Token: 0x06001397 RID: 5015 RVA: 0x0009249C File Offset: 0x0009069C
	public override void Begin(eCharacterState previousState)
	{
		this._oldSpeed = base.Stats.MovementSpeed.BaseValue;
		base.Stats.MovementSpeed.BaseValue *= 1.5f;
		base.Begin(previousState);
	}

	// Token: 0x06001398 RID: 5016 RVA: 0x000924E4 File Offset: 0x000906E4
	public void Initialize(Vector3 position, eCharacterStateCommand dodgeAnim)
	{
		base.Locomotion.Destination = position;
		base.SetDesiredAnimationState(dodgeAnim);
		this._oldShouldIgnoreRotation = base.Locomotion.ShouldIgnoreRotation;
		base.Locomotion.ShouldIgnoreRotation = true;
	}

	// Token: 0x06001399 RID: 5017 RVA: 0x00092524 File Offset: 0x00090724
	public override void Update()
	{
		base.Update();
		this._canInterruptMove = true;
		float remainingDistance = base.Locomotion.RemainingDistance;
		if (base.Locomotion.PathPending || remainingDistance > base.Locomotion.ArrivalThreshold)
		{
			base.AnimController.SetFloat(eCharacterAnimationParameter.Speed, base.Locomotion.CurrentSpeed);
		}
		else
		{
			if (!base.IsPlayer)
			{
				EventManager.instance.Raise(new MovementCompleteEvent(base.Controller, new Vector3?(base.Locomotion.Destination)));
			}
			base.SetState(eCharacterState.Idle);
		}
	}

	// Token: 0x0600139A RID: 5018 RVA: 0x000925C0 File Offset: 0x000907C0
	public override void End(eCharacterState newState)
	{
		base.End(newState);
		if (base.Locomotion != null)
		{
			base.Locomotion.Stop();
		}
		base.AnimController.SetPlaybackSpeed(1f);
		base.Locomotion.ShouldIgnoreRotation = this._oldShouldIgnoreRotation;
		base.Stats.MovementSpeed.BaseValue = this._oldSpeed;
	}

	// Token: 0x0400105E RID: 4190
	private bool _oldShouldIgnoreRotation;

	// Token: 0x0400105F RID: 4191
	private float _oldSpeed;
}
