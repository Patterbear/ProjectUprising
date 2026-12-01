using System;
using UnityEngine;

// Token: 0x02000252 RID: 594
[CharacterStateHandler(eCharacterState.Fear)]
public class FearStateHandler : CharacterStateHandler
{
	// Token: 0x0600139F RID: 5023 RVA: 0x0009263C File Offset: 0x0009083C
	protected override void Reset()
	{
		base.Reset();
	}

	// Token: 0x060013A0 RID: 5024 RVA: 0x00092644 File Offset: 0x00090844
	public override void Begin(eCharacterState previousState)
	{
		base.Begin(previousState);
		if (base.IsPlayer && NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.Controller.gameObject, null))
		{
			this._selectionLogic = base.Controller.GetComponent<SelectionLogic>();
			this._selectionLogic.DisablePlayerSelectionControls();
			PlayerController playerController = base.Controller as PlayerController;
			playerController.TurnOffAllReticles();
		}
		base.Locomotion.Stop();
		if (base.Character.UseAdvancedLocomotionAnimation)
		{
			base.AnimController.SetFloat(eCharacterAnimationParameter.RunDistanceRemaining, 50f);
		}
	}

	// Token: 0x060013A1 RID: 5025 RVA: 0x000926D4 File Offset: 0x000908D4
	public override void Update()
	{
		base.Update();
		if (!base.Conditions.IsAfraid)
		{
			base.SetState(eCharacterState.Idle);
			return;
		}
		if (base.Locomotion.PathPending || base.Locomotion.RemainingDistance > base.Locomotion.ArrivalThreshold)
		{
			base.AnimController.SetFloat(eCharacterAnimationParameter.Speed, base.Locomotion.CurrentSpeed);
		}
		else
		{
			base.SetDesiredAnimationState(eCharacterStateCommand.Locomotion);
			Vector2 vector = 10f * UnityEngine.Random.insideUnitCircle;
			Vector3 destination = base.Character.transform.position + new Vector3(vector.x, 0f, vector.y);
			base.Locomotion.Destination = destination;
		}
		if (base.Character.UseAdvancedLocomotionAnimation && Time.time - base.Character.LastMoveCommandTimestamp > 0.1f)
		{
			base.AnimController.SetFloat(eCharacterAnimationParameter.RunDistanceRemaining, base.Locomotion.RemainingDistance);
		}
	}

	// Token: 0x060013A2 RID: 5026 RVA: 0x000927DC File Offset: 0x000909DC
	public override void End(eCharacterState newState)
	{
		base.End(newState);
		if (this._selectionLogic != null)
		{
			this._selectionLogic.EnablePlayerSelectionControls();
		}
	}

	// Token: 0x04001060 RID: 4192
	private SelectionLogic _selectionLogic;
}
