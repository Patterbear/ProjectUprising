using System;
using UnityEngine;

// Token: 0x0200025A RID: 602
[InputHandler(typeof(MobilityAbilityInputHandler), AbilityModel.eInputMode.mobility, DoesStartOnButtonPress = true)]
public class MobilityAbilityInputHandler : LocationAbilityInputHandler
{
	// Token: 0x060013D9 RID: 5081 RVA: 0x0009358C File Offset: 0x0009178C
	public MobilityAbilityInputHandler(Ability ability) : base(ability)
	{
		this._ability = ability;
	}

	// Token: 0x060013DA RID: 5082 RVA: 0x0009359C File Offset: 0x0009179C
	public override void Start(PlayerController controller)
	{
		base.Start(controller);
		this._locomotion = (this._characterComponent.LocomotionComponent as LocomotionComponentAPP);
	}

	// Token: 0x060013DB RID: 5083 RVA: 0x000935BC File Offset: 0x000917BC
	public override bool HandleInputEvent(GameEvent e)
	{
		if (e is DoubleTapEvent)
		{
			this._rangeTestPercent = 1f;
			DoubleTapEvent doubleTapEvent = (DoubleTapEvent)e;
			this.CastAtTargetLocation(doubleTapEvent.target, doubleTapEvent.position);
		}
		else if (e is TouchEndEvent)
		{
			this._rangeTestPercent = 1f;
			TouchEndEvent touchEndEvent = (TouchEndEvent)e;
			this.CastAtTargetLocation(touchEndEvent.target, touchEndEvent.position);
		}
		else
		{
			if (!(e is AbilityButtonEvent))
			{
				return base.HandleInputEvent(e);
			}
			AbilityButtonEvent abilityButtonEvent = e as AbilityButtonEvent;
			if (abilityButtonEvent.Type == AbilityButtonEvent.eType.Press)
			{
				if (this._ability.Model.prioritizeEnemyTargets)
				{
					CharacterTargetingComponent targeting = this._playerController.Targeting;
					GameObject gameObject = targeting.AttackTarget;
					if (gameObject == null)
					{
						gameObject = this._playerController.FindTargetInRadius(this._ability.Model.range, false, false, false);
						if (gameObject != null)
						{
							targeting.SetAttackTarget(gameObject, true);
						}
					}
					if (gameObject != null)
					{
						this.TryCasting(gameObject.transform.position, gameObject.transform.position, false);
					}
					else if (this._playerController.Targeting.MovementTarget != null)
					{
						this._rangeTestPercent = 1f;
						this.CastAtTargetLocation(null, this._playerController.Targeting.MovementTarget.Value);
					}
					else
					{
						this._rangeTestPercent = 1f;
						this.CastAtTargetLocation(null, this._characterComponent.transform.position + this._characterComponent.transform.forward * this._ability.Model.range);
					}
				}
				else if (this._playerController.Targeting.MovementTarget != null)
				{
					this._rangeTestPercent = 1f;
					this.CastAtTargetLocation(null, this._playerController.Targeting.MovementTarget.Value);
				}
				else
				{
					this._rangeTestPercent = 1f;
					this.CastAtTargetLocation(null, this._characterComponent.transform.position + this._characterComponent.transform.forward * this._ability.Model.range);
				}
			}
		}
		return true;
	}

	// Token: 0x060013DC RID: 5084 RVA: 0x00093834 File Offset: 0x00091A34
	private void CastAtTargetLocation(Transform targetObj, Vector3 targetPosition)
	{
		if (this.IsInteractable(targetObj))
		{
			this.CastAtTargetInteractableLocation(targetObj, targetPosition);
		}
		else
		{
			targetPosition = AStarPathfindingUtils.CalculatePointOnNavMeshOptimized(targetPosition, 0.1f, null);
			if (null != this._locomotion && null != this._locomotion.RVO && !this._locomotion.RVO.IsThereAColliderToStandOn(targetPosition))
			{
				base.CastAtLocation(this._characterComponent.transform.position, true);
			}
			else
			{
				base.CastAtLocation(targetPosition, true);
			}
		}
	}

	// Token: 0x060013DD RID: 5085 RVA: 0x000938D4 File Offset: 0x00091AD4
	private void CastAtTargetInteractableLocation(Transform targetObj, Vector3 targetPosition)
	{
		float num = 1.5f;
		CharacterComponent component = targetObj.GetComponent<CharacterComponent>();
		if (component != null)
		{
			num = this._characterComponent.RvoRadius + component.RvoRadius;
		}
		Vector3 a = targetPosition - this._characterComponent.transform.position;
		float magnitude = a.magnitude;
		if (magnitude > num)
		{
			float d = magnitude - num;
			Vector3 vector = this._characterComponent.transform.position + a / magnitude * d;
			Vector3 vector2 = targetPosition;
			vector = AStarPathfindingUtils.CalculateExitPointOfNavMeshOptimized(ref vector2, vector, true, null);
			base.CastAtLocation(vector, true);
		}
		else
		{
			base.CastAtLocation(this._characterComponent.transform.position, true);
		}
	}

	// Token: 0x060013DE RID: 5086 RVA: 0x000939A0 File Offset: 0x00091BA0
	private bool IsInteractable(Transform targetObj)
	{
		return null != targetObj && InteractableComponent.IsGameObjectInteractable(targetObj.gameObject);
	}

	// Token: 0x04001079 RID: 4217
	private LocomotionComponentAPP _locomotion;
}
