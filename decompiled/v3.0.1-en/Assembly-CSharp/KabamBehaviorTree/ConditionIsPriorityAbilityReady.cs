using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001C1 RID: 449
	public class ConditionIsPriorityAbilityReady : Conditional
	{
		// Token: 0x06000FBD RID: 4029 RVA: 0x00082584 File Offset: 0x00080784
		public override void OnAwake()
		{
			base.OnAwake();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x000825A0 File Offset: 0x000807A0
		public override TaskStatus OnUpdate()
		{
			if (!this._enemyController.GetComponent<ConditionComponent>().CanUseAbilities)
			{
				return TaskStatus.Failure;
			}
			int count = this._enemyController.CharacterModel.abilities.GetCurrent().abilities.Count;
			for (int i = 0; i < count; i++)
			{
				Ability ability = this._enemyController.GetAbility(i);
				if (ability != null && ability.IsAvailable() == Ability.eCastResult.ReadyToCast)
				{
					this._sharedAbility.Value = ability;
					if (this.CanMeetTargetingRequirements(ability))
					{
						return TaskStatus.Success;
					}
				}
			}
			return TaskStatus.Failure;
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x00082630 File Offset: 0x00080830
		private bool CanMeetTargetingRequirements(Ability ability)
		{
			if (!this.DetermineTargetsByInputMode(ability))
			{
				return false;
			}
			List<AbilityRequirement> failedTargetRequirements = AIUtils.AbilityCasting.GetFailedTargetRequirements(ability, this._sharedTargetObject.Value, this._sharedTargetLocation.Value);
			if (failedTargetRequirements.Count == 0)
			{
				return true;
			}
			Vector3? abilityTargetPosition = AIUtils.AbilityCasting.GetAbilityTargetPosition(this._sharedTargetObject.Value, this._sharedTargetLocation.Value);
			Vector3 vector;
			return abilityTargetPosition != null && AIUtils.AbilityCasting.VerifyTargetingRequirementsResolvable(ability, this.transform.position, abilityTargetPosition.Value, failedTargetRequirements, out vector);
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x000826C0 File Offset: 0x000808C0
		private bool DetermineTargetsByInputMode(Ability ability)
		{
			this._sharedTargetObject.Value = null;
			AbilityModel.eInputMode inputMode = ability.Model.inputMode;
			switch (inputMode)
			{
			case AbilityModel.eInputMode.SingleTarget:
				this._sharedTargetObject.Value = this._enemyController.Targeting.AttackTarget;
				break;
			default:
				if (inputMode != AbilityModel.eInputMode.Location)
				{
					if (inputMode == AbilityModel.eInputMode.SelfTarget)
					{
						this._sharedTargetObject.Value = this.gameObject;
						this._sharedTargetLocation.Value = new Vector3?(this.gameObject.transform.position);
					}
				}
				else
				{
					this._sharedTargetLocation.Value = new Vector3?(this._enemyController.Targeting.AttackTarget.transform.position + Vector3.up * ability.Model.locationHeightOffset);
				}
				break;
			case AbilityModel.eInputMode.mobility:
				if (!(this._enemyController.Targeting.AttackTarget == null))
				{
					Vector3 value;
					AIUtils.GetBestRangedPositionWithinRequirements(this._enemyController, this._enemyController.Targeting.AttackTarget.transform.position, out value, ability.Model, ability.Model.targetRequirements);
					this._sharedTargetLocation.Value = new Vector3?(value);
				}
				break;
			case AbilityModel.eInputMode.LeadingLocation:
			{
				LocomotionComponentAPP component = this._enemyController.Targeting.AttackTarget.GetComponent<LocomotionComponentAPP>();
				if (component != null)
				{
					Vector3 vector = this._enemyController.Targeting.AttackTarget.transform.position;
					vector += component.MaxSpeed * component.RVO.newVelocity.normalized * ability.Model.leadingLocaionTime;
					vector += Vector3.up * ability.Model.locationHeightOffset;
					this._sharedTargetLocation.Value = new Vector3?(vector);
				}
				break;
			}
			case AbilityModel.eInputMode.FriendlyTarget:
				this._sharedTargetObject.Value = this._enemyController.FindFriendInRadius(50f, true);
				if (!(this._sharedTargetObject.Value != null))
				{
					return false;
				}
				this._sharedTargetLocation.Value = new Vector3?(this._sharedTargetObject.Value.transform.position);
				break;
			}
			return true;
		}

		// Token: 0x04000C7B RID: 3195
		private EnemyController _enemyController;

		// Token: 0x04000C7C RID: 3196
		[SerializeField]
		private SharedSystemObject _sharedAbility;

		// Token: 0x04000C7D RID: 3197
		[SerializeField]
		private SharedGameObject _sharedTargetObject;

		// Token: 0x04000C7E RID: 3198
		[SerializeField]
		private SharedNullableVector3 _sharedTargetLocation;
	}
}
