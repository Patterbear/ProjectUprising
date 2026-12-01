using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x0200064E RID: 1614
[ActionCategory("Fusion AI")]
public class FUSION_FireFirstAvailableAbility : FsmStateAction
{
	// Token: 0x06003335 RID: 13109 RVA: 0x00123520 File Offset: 0x00121720
	public override void OnEnter()
	{
		base.OnEnter();
		FsmGameObject fsmGameObject = base.Fsm.GetFsmGameObject("AITarget");
		this._controller = ((!(null != base.Owner)) ? null : base.Owner.GetComponent<Controller>());
		this._animController = ((!(null != base.Owner)) ? null : base.Owner.GetComponent<AnimationController>());
		ConditionComponent conditionComponent = (!(null != this._controller)) ? null : this._controller.GetComponent<ConditionComponent>();
		if (this._controller == null || null == conditionComponent || !conditionComponent.CanUseAbilities)
		{
			base.Finish();
			return;
		}
		this._chosenAbility = null;
		int count = this._controller.CharacterModel.abilities.GetCurrent().abilities.Count;
		for (int i = 0; i < count; i++)
		{
			this._target = ((fsmGameObject == null) ? null : fsmGameObject.Value);
			Ability ability = this._controller.GetAbility(i);
			if (ability != null && ability.Model != null)
			{
				AbilityModel.eInputMode inputMode = ability.Model.inputMode;
				switch (inputMode)
				{
				case AbilityModel.eInputMode.SingleTarget:
					if (this._target != null && ability.IsAvailable(this._target, new Vector3?(this._target.transform.position)) == Ability.eCastResult.ReadyToCast && ability.IsValidTarget(this._target, new Vector3?(this._target.transform.position)) == Ability.eCastResult.ReadyToCast)
					{
						this._chosenAbility = ability;
					}
					break;
				default:
					if (inputMode != AbilityModel.eInputMode.Location)
					{
						if (inputMode == AbilityModel.eInputMode.SelfTarget)
						{
							if (null != base.Owner && ability.IsAvailable(base.Owner, new Vector3?(base.Owner.transform.position)) == Ability.eCastResult.ReadyToCast && ability.IsValidTarget(base.Owner, new Vector3?(base.Owner.transform.position)) == Ability.eCastResult.ReadyToCast)
							{
								this._chosenAbility = ability;
								this._target = base.Owner;
							}
						}
					}
					else if (this._target != null)
					{
						Vector3 value = this._target.transform.position + Vector3.up * ability.Model.locationHeightOffset;
						if (ability.IsAvailable(null, new Vector3?(value)) == Ability.eCastResult.ReadyToCast && ability.IsValidTarget(null, new Vector3?(value)) == Ability.eCastResult.ReadyToCast)
						{
							this._chosenAbility = ability;
							this._targetLocation = new Vector3?(value);
							this._target = null;
						}
					}
					break;
				case AbilityModel.eInputMode.mobility:
					if (!(this._target == null) && !(base.Owner == null))
					{
						Vector3 position = base.Owner.transform.position;
						EnemyController enemyController = this._controller as EnemyController;
						AIUtils.GetBestRangedPositionWithinRequirements(enemyController, enemyController.Targeting.AttackTarget.transform.position, out position, ability.Model, ability.Model.targetRequirements);
						if (ability.IsAvailable(null, new Vector3?(position)) == Ability.eCastResult.ReadyToCast && ability.IsValidTarget(null, new Vector3?(position)) == Ability.eCastResult.ReadyToCast)
						{
							this._targetLocation = new Vector3?(position);
							this._chosenAbility = ability;
							this._target = null;
						}
					}
					break;
				case AbilityModel.eInputMode.LeadingLocation:
					if (this._target != null)
					{
						Vector3 vector = this._target.transform.position;
						LocomotionComponentAPP component = this._target.GetComponent<LocomotionComponentAPP>();
						if (component != null)
						{
							vector += component.MaxSpeed * component.RVO.newVelocity.normalized * ability.Model.leadingLocaionTime;
							vector += Vector3.up * ability.Model.locationHeightOffset;
							if (ability.IsAvailable(null, new Vector3?(vector)) == Ability.eCastResult.ReadyToCast && ability.IsValidTarget(null, new Vector3?(vector)) == Ability.eCastResult.ReadyToCast)
							{
								this._chosenAbility = ability;
								this._targetLocation = new Vector3?(vector);
								this._target = null;
							}
						}
					}
					break;
				case AbilityModel.eInputMode.FriendlyTarget:
					this._target = (this._controller as EnemyController).FindFriendInRadius(ability.Model.range, true);
					if (this._target != null && ability.IsAvailable(this._target, new Vector3?(this._target.transform.position)) == Ability.eCastResult.ReadyToCast && ability.IsValidTarget(this._target, new Vector3?(this._target.transform.position)) == Ability.eCastResult.ReadyToCast)
					{
						this._chosenAbility = ability;
						this._targetLocation = new Vector3?(this._target.transform.position);
					}
					break;
				}
				if (this._chosenAbility != null)
				{
					break;
				}
			}
		}
		if (this._chosenAbility == null)
		{
			base.Finish();
			return;
		}
		this._hasAbilityBeenCast = false;
	}

	// Token: 0x06003336 RID: 13110 RVA: 0x00123A94 File Offset: 0x00121C94
	public override void OnUpdate()
	{
		base.OnUpdate();
		if (this._animController == null || this._chosenAbility == null)
		{
			base.Finish();
			return;
		}
		if ((!this._hasAbilityBeenCast && (this._animController.HasAnimationFinished(0) || this._animController.IsInCharacterState(new eCharacterAnimationState[1]) || this._animController.IsInCharacterState(new eCharacterAnimationState[]
		{
			eCharacterAnimationState.Locomotion
		}))) || this._animController.IsInCombatState())
		{
			this.CastAbility();
		}
		if (this._hasAbilityBeenCast && (this._chosenAbility.State == Ability.eState.Inactive || this._chosenAbility.State == Ability.eState.OnCooldown))
		{
			base.Finish();
		}
	}

	// Token: 0x06003337 RID: 13111 RVA: 0x00123B60 File Offset: 0x00121D60
	private void CastAbility()
	{
		this._controller.CastAbility(this._chosenAbility.Index, this._target, this._targetLocation);
		this._hasAbilityBeenCast = true;
	}

	// Token: 0x04003B2A RID: 15146
	private Controller _controller;

	// Token: 0x04003B2B RID: 15147
	private AnimationController _animController;

	// Token: 0x04003B2C RID: 15148
	private GameObject _target;

	// Token: 0x04003B2D RID: 15149
	private Vector3? _targetLocation;

	// Token: 0x04003B2E RID: 15150
	private bool _hasAbilityBeenCast;

	// Token: 0x04003B2F RID: 15151
	private Ability _chosenAbility;
}
