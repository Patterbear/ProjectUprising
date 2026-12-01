using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001A4 RID: 420
	public class BehaviorMeetAbilityRequirements : BehaviorDesigner.Runtime.Tasks.Action
	{
		// Token: 0x06000F56 RID: 3926 RVA: 0x00080C10 File Offset: 0x0007EE10
		public override void OnStart()
		{
			base.OnStart();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
			this._timeStarted = Time.time;
			this._canSatisfyRequirements = true;
			Ability ability = this._sharedAbility.Value as Ability;
			List<AbilityRequirement> failedTargetRequirements = AIUtils.AbilityCasting.GetFailedTargetRequirements(ability, this._sharedTargetObject.Value, this._sharedTargetLocation.Value);
			if (failedTargetRequirements.Count > 0)
			{
				this._canSatisfyRequirements = this.ResolveFailedRequirements(ability, failedTargetRequirements);
			}
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x00080C90 File Offset: 0x0007EE90
		public override TaskStatus OnUpdate()
		{
			Ability ability = this._sharedAbility.Value as Ability;
			if (!this._canSatisfyRequirements || Time.time - this._timeStarted > this._tryToMeetRequirementsTime || ability.IsAvailable(this._sharedTargetObject.Value, this._sharedTargetLocation.Value) != Ability.eCastResult.ReadyToCast)
			{
				ability.ForceCooldown();
				return TaskStatus.Failure;
			}
			List<AbilityRequirement> failedTargetRequirements = AIUtils.AbilityCasting.GetFailedTargetRequirements(ability, this._sharedTargetObject.Value, this._sharedTargetLocation.Value);
			if (failedTargetRequirements.Count == 0)
			{
				return TaskStatus.Success;
			}
			return TaskStatus.Running;
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x00080D28 File Offset: 0x0007EF28
		private bool ResolveFailedRequirements(Ability ability, List<AbilityRequirement> requirements)
		{
			Vector3 value = AIUtils.AbilityCasting.GetAbilityTargetPosition(this._sharedTargetObject.Value, this._sharedTargetLocation.Value).Value;
			Vector3 value2;
			bool flag = AIUtils.AbilityCasting.VerifyTargetingRequirementsResolvable(ability, this.transform.position, value, requirements, out value2);
			if (flag)
			{
				this._enemyController.MoveToPosition(new Vector3?(value2), true, true);
				return true;
			}
			return false;
		}

		// Token: 0x04000C19 RID: 3097
		private EnemyController _enemyController;

		// Token: 0x04000C1A RID: 3098
		[SerializeField]
		private SharedSystemObject _sharedAbility;

		// Token: 0x04000C1B RID: 3099
		[SerializeField]
		private SharedGameObject _sharedTargetObject;

		// Token: 0x04000C1C RID: 3100
		[SerializeField]
		private SharedNullableVector3 _sharedTargetLocation;

		// Token: 0x04000C1D RID: 3101
		[SerializeField]
		private float _tryToMeetRequirementsTime = 2f;

		// Token: 0x04000C1E RID: 3102
		private float _timeStarted;

		// Token: 0x04000C1F RID: 3103
		private bool _canSatisfyRequirements;
	}
}
