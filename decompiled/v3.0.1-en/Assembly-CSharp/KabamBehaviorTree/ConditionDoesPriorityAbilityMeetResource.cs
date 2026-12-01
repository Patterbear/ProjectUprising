using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001B1 RID: 433
	public class ConditionDoesPriorityAbilityMeetResource : Conditional
	{
		// Token: 0x06000F87 RID: 3975 RVA: 0x00081AA8 File Offset: 0x0007FCA8
		public override void OnAwake()
		{
			base.OnAwake();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x00081AC4 File Offset: 0x0007FCC4
		public override TaskStatus OnUpdate()
		{
			if (!this._enemyController.GetComponent<ConditionComponent>().CanUseAbilities || this._sharedTarget.Value == null)
			{
				return TaskStatus.Failure;
			}
			int count = this._enemyController.CharacterModel.abilities.GetCurrent().abilities.Count;
			if (this.priorityAbilityIdx >= count)
			{
				return TaskStatus.Failure;
			}
			Ability ability = this._enemyController.GetAbility(this.priorityAbilityIdx);
			if (ability != null && ability.State != Ability.eState.OnCooldown)
			{
				List<AbilityRequirement> failedAvailabilityRequirements = AIUtils.AbilityCasting.GetFailedAvailabilityRequirements(ability, this._sharedTarget.Value, this._sharedTargetPos.Value);
				if (failedAvailabilityRequirements.Count == 0)
				{
					this._sharedAbility.Value = ability;
					return TaskStatus.Success;
				}
				if (failedAvailabilityRequirements.Count == 1 && failedAvailabilityRequirements[0] is ResourceRequirement)
				{
					if (this._fillResourceIfWrong)
					{
						switch (this._type)
						{
						case eResourceType.Health:
							this._enemyController.Stats.HealthResource.ForceSetValue(this._enemyController.Stats.HealthResource.MaxValue.Value);
							break;
						case eResourceType.Mana:
							this._enemyController.Stats.RefillMana();
							break;
						case eResourceType.Energy:
							this._enemyController.Stats.RefillEnergy();
							break;
						}
					}
					if (ability.IsAvailable(this._sharedTarget.Value, this._sharedTargetPos.Value) == Ability.eCastResult.ReadyToCast)
					{
						this._sharedAbility.Value = ability;
						return TaskStatus.Success;
					}
				}
			}
			return TaskStatus.Failure;
		}

		// Token: 0x04000C58 RID: 3160
		private EnemyController _enemyController;

		// Token: 0x04000C59 RID: 3161
		[SerializeField]
		private eResourceType _type;

		// Token: 0x04000C5A RID: 3162
		[SerializeField]
		private SharedGameObject _sharedTarget;

		// Token: 0x04000C5B RID: 3163
		[SerializeField]
		private SharedNullableVector3 _sharedTargetPos;

		// Token: 0x04000C5C RID: 3164
		[SerializeField]
		private SharedSystemObject _sharedAbility;

		// Token: 0x04000C5D RID: 3165
		[SerializeField]
		private bool _fillResourceIfWrong;

		// Token: 0x04000C5E RID: 3166
		[SerializeField]
		private int priorityAbilityIdx;
	}
}
