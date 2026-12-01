using System;
using UnityEngine;

// Token: 0x0200024B RID: 587
[CharacterStateHandler(eCharacterState.ChaseTarget)]
public class ChaseTargetStateHandler : CharacterStateHandler
{
	// Token: 0x06001377 RID: 4983 RVA: 0x00091580 File Offset: 0x0008F780
	protected override void Reset()
	{
		base.Reset();
	}

	// Token: 0x06001378 RID: 4984 RVA: 0x00091588 File Offset: 0x0008F788
	public override void Begin(eCharacterState previousState)
	{
		base.Begin(previousState);
		this._locomotionTowardsTargetHasFinished = false;
		this._locomotionTowardsTargetHasArrived = false;
		if (!base.Combat.IsInRangeOfTarget())
		{
			if (base.Conditions.CanMove)
			{
				base.SetDesiredAnimationState(eCharacterStateCommand.Locomotion);
			}
			else
			{
				base.SetDesiredAnimationState(eCharacterStateCommand.Idle);
			}
		}
		GameObject attackTarget = base.Targeting.AttackTarget;
		if (attackTarget == null)
		{
			base.SetState(eCharacterState.Idle);
			return;
		}
		BaseStatsComponent baseStatsComponent = attackTarget.FusionGetComponent<BaseStatsComponent>();
		this._baseSpeed = ((GameStateManager.Instance.State != eGameState.Overworld) ? base.Stats.CharacterModel.speed : base.Stats.CharacterModel.overworldSpeed);
		if (!this.IsTeamInteractableOrDestructible(baseStatsComponent.Team))
		{
			base.Locomotion.Destination = attackTarget.transform.position;
		}
		else if (base.IsPlayer)
		{
			if (baseStatsComponent.Team == eTeamId.Destructible)
			{
				this.Path(baseStatsComponent, attackTarget.transform.position);
			}
			else if (baseStatsComponent.Team == eTeamId.Interactable)
			{
				InteractableComponent interactableComponent = (baseStatsComponent as IInteractable).Interactable;
				if (interactableComponent == null)
				{
					interactableComponent = attackTarget.GetComponent<InteractableComponent>();
				}
				if (!(interactableComponent != null))
				{
					DebugSystem.LogError("Target: " + attackTarget.name);
					if (baseStatsComponent != null && baseStatsComponent is StatsComponent && (baseStatsComponent as StatsComponent).CharacterModel != null)
					{
						DebugSystem.LogError("Target: " + (baseStatsComponent as StatsComponent).CharacterModel.GetName());
					}
					DebugSystem.LogError("Error: Targeted interactable has a broken component.");
					base.SetState(eCharacterState.Idle);
					return;
				}
				this.Path(baseStatsComponent, interactableComponent.GetClosestInteractionPoint(base.Character.transform.position));
			}
		}
		if (base.Character.UseAdvancedLocomotionAnimation)
		{
			base.AnimController.SetFloat(eCharacterAnimationParameter.RunDistanceRemaining, 50f);
		}
	}

	// Token: 0x06001379 RID: 4985 RVA: 0x00091788 File Offset: 0x0008F988
	public override void Update()
	{
		base.Update();
		if (UIWindowingSystem.Instance != null && UIWindowingSystem.Instance.IsUIBlockingScreen)
		{
			base.StopMoving();
			return;
		}
		if (null != base.AnimController && null != base.Controller && this._baseSpeed != 0f)
		{
			base.AnimController.SetPlaybackSpeed((base.Stats.MovementSpeed.Value + base.Stats.MovementSpeed.Value * base.Stats.BonusMovementSpeed.Value) / this._baseSpeed);
		}
		GameObject gameObject = (!(null != base.Targeting)) ? null : base.Targeting.AttackTarget;
		if (gameObject == null)
		{
			base.SetState(eCharacterState.Idle);
			return;
		}
		BaseStatsComponent component = gameObject.GetComponent<BaseStatsComponent>();
		eTeamId eTeamId = (!(component != null)) ? eTeamId.Player : component.Team;
		bool flag = base.Combat.IsInRangeOfTarget();
		if (this.IsTeamInteractableOrDestructible(eTeamId))
		{
			if (base.IsPlayer)
			{
				if (eTeamId == eTeamId.Interactable)
				{
					flag = this._locomotionTowardsTargetHasArrived;
				}
				else if (eTeamId == eTeamId.Destructible)
				{
					flag = (flag || this._locomotionTowardsTargetHasArrived);
				}
			}
			else if (flag)
			{
				IInteractable interactable = component as IInteractable;
				LocomotionComponentAPP locomotionComponentAPP = base.Locomotion as LocomotionComponentAPP;
				if (interactable != null && locomotionComponentAPP != null && interactable.Interactable is AnimatedInteractableComponent && !locomotionComponentAPP.TargetReached)
				{
					flag = false;
				}
			}
		}
		if (!flag && base.Conditions.CanMove)
		{
			if (base.IsPlayer && component is StatsComponent)
			{
				CharacterModel characterModel = (component as StatsComponent).CharacterModel;
				if (characterModel != null)
				{
					(base.Controller as PlayerController).UpdateMoveReticleScale(characterModel.CharacterRadiusNormalized);
				}
			}
			Vector3 vector = Vector3.zero;
			if (eTeamId != eTeamId.Interactable)
			{
				vector = gameObject.transform.position;
			}
			else if (base.IsPlayer)
			{
				InteractableComponent interactableComponent = (component as IInteractable).Interactable;
				if (interactableComponent == null)
				{
					interactableComponent = gameObject.GetComponent<InteractableComponent>();
				}
				if (!(interactableComponent != null))
				{
					DebugSystem.LogError("Target: " + gameObject.name);
					if (component != null && component is StatsComponent && (component as StatsComponent).CharacterModel != null)
					{
						DebugSystem.LogError("Target: " + (component as StatsComponent).CharacterModel.GetName());
					}
					DebugSystem.LogError("Error: Targeted interactable has a broken component.");
					base.Locomotion.Stop();
					base.SetState(eCharacterState.Idle);
					return;
				}
				vector = interactableComponent.GetClosestInteractionPoint(base.Character.transform.position);
			}
			float distSqXZ = GameUtils.GetDistSqXZ(base.Locomotion.Destination, vector);
			if (distSqXZ > 1f)
			{
				this.Path(component, vector);
			}
			if (this._locomotionTowardsTargetHasFinished)
			{
				if (component.Team == eTeamId.Interactable)
				{
					base.Targeting.SetAttackTarget(null, true);
				}
				base.SetState(eCharacterState.Idle);
				return;
			}
			float magnitude = base.Locomotion.Velocity.magnitude;
			base.AnimController.SetFloat(eCharacterAnimationParameter.Speed, magnitude);
		}
		else
		{
			base.AnimController.SetFloat(eCharacterAnimationParameter.Speed, 0f);
			if (base.IsPlayer && component.Team.IsEnemy(base.Stats.Team))
			{
				base.SetState(eCharacterState.AttackTarget);
			}
			else if (component.Team == eTeamId.Interactable)
			{
				IInteractable interactable2 = (IInteractable)gameObject.GetComponent(typeof(IInteractable));
				if (interactable2.Interactable.deselectOnInteract)
				{
					base.Targeting.SetAttackTarget(null, true);
				}
				interactable2.Interact(base.Character.gameObject);
				if (base.IsPlayer && base.Character.State != eCharacterState.Interact)
				{
					base.SetState(eCharacterState.Idle);
				}
			}
		}
		if (base.Character.UseAdvancedLocomotionAnimation && Time.time - base.Character.LastMoveCommandTimestamp > 0.1f)
		{
			base.AnimController.SetFloat(eCharacterAnimationParameter.RunDistanceRemaining, base.Locomotion.RemainingDistance);
		}
		this._canInterruptMove = true;
	}

	// Token: 0x0600137A RID: 4986 RVA: 0x00091C08 File Offset: 0x0008FE08
	public override void End(eCharacterState newState)
	{
		base.End(newState);
		EventManager.instance.RemoveListener<PathTargetReachedEvent>(new EventManager.EventDelegate<PathTargetReachedEvent>(this.OnPathTargetReached));
		if (base.Locomotion != null && (base.IsPlayer || newState != eCharacterState.Move))
		{
			base.Locomotion.Stop();
		}
		if (base.AnimController != null)
		{
			base.AnimController.SetFloat(eCharacterAnimationParameter.Speed, 0f);
			base.AnimController.SetPlaybackSpeed(1f);
		}
		PlayerController playerController = base.Controller as PlayerController;
		if (base.IsPlayer && playerController != null)
		{
			playerController.UpdateMoveReticleScale(1f);
		}
	}

	// Token: 0x0600137B RID: 4987 RVA: 0x00091CBC File Offset: 0x0008FEBC
	private void Path(BaseStatsComponent targetStats, Vector3 targetLocation)
	{
		LocomotionComponentAPP locomotionComponentAPP = base.Locomotion as LocomotionComponentAPP;
		if (this.IsTeamInteractableOrDestructible(targetStats))
		{
			IInteractable interactable = targetStats as IInteractable;
			if (interactable != null)
			{
				float arrivalThreshold = Mathf.Sqrt(interactable.GetTriggerRangeSqr());
				locomotionComponentAPP.SetDestination(targetLocation, false, arrivalThreshold);
			}
			else
			{
				locomotionComponentAPP.SetDestination(targetLocation, false, 0.2f);
			}
			this._targetDestination = locomotionComponentAPP.Destination;
			this._locomotionTowardsTargetHasFinished = false;
			this._locomotionTowardsTargetHasArrived = false;
			EventManager.instance.AddListener<PathTargetReachedEvent>(new EventManager.EventDelegate<PathTargetReachedEvent>(this.OnPathTargetReached), 0);
		}
		else
		{
			locomotionComponentAPP.Destination = targetLocation;
		}
	}

	// Token: 0x0600137C RID: 4988 RVA: 0x00091D54 File Offset: 0x0008FF54
	private bool IsTeamInteractableOrDestructible(BaseStatsComponent targetStatsBase)
	{
		return null != targetStatsBase && this.IsTeamInteractableOrDestructible(targetStatsBase.Team);
	}

	// Token: 0x0600137D RID: 4989 RVA: 0x00091D74 File Offset: 0x0008FF74
	private bool IsTeamInteractableOrDestructible(eTeamId team)
	{
		return team == eTeamId.Interactable || eTeamId.Destructible == team;
	}

	// Token: 0x0600137E RID: 4990 RVA: 0x00091D84 File Offset: 0x0008FF84
	private void OnPathTargetReached(PathTargetReachedEvent evt)
	{
		LocomotionComponentAPP locomotionComponentAPP = base.Locomotion as LocomotionComponentAPP;
		if (null == locomotionComponentAPP || locomotionComponentAPP.gameObject != evt.pather)
		{
			return;
		}
		if (GameUtils.IsVeryCloseToZero(GameUtils.GetDistSqXZ(this._targetDestination, evt.destination)))
		{
			this._locomotionTowardsTargetHasFinished = true;
			this._locomotionTowardsTargetHasArrived = true;
		}
		else if (!base.Locomotion.PathPending)
		{
			this._locomotionTowardsTargetHasFinished = true;
		}
	}

	// Token: 0x04001050 RID: 4176
	private const float MinDistForRepathSq = 1f;

	// Token: 0x04001051 RID: 4177
	private float _baseSpeed;

	// Token: 0x04001052 RID: 4178
	private bool _locomotionTowardsTargetHasFinished;

	// Token: 0x04001053 RID: 4179
	private bool _locomotionTowardsTargetHasArrived;

	// Token: 0x04001054 RID: 4180
	private Vector3 _targetDestination = Vector3.zero;
}
