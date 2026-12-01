using System;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x02000198 RID: 408
	public class BehaviorCastAbility : BehaviorDesigner.Runtime.Tasks.Action
	{
		// Token: 0x06000F2F RID: 3887 RVA: 0x000805FC File Offset: 0x0007E7FC
		public override void OnStart()
		{
			base.OnStart();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
			this._ability = (this._sharedAbility.Value as Ability);
			if (this._ability.IsAvailable() == Ability.eCastResult.ReadyToCast && this._ability.IsValidTarget(this._sharedTargetObject.Value, this._sharedTargetLocation.Value) == Ability.eCastResult.ReadyToCast)
			{
				this._requirementsMet = true;
				this._enemyController.CastAbility(this._ability.Index, this._sharedTargetObject.Value, this._sharedTargetLocation.Value);
			}
			else
			{
				this._requirementsMet = false;
			}
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x000806B0 File Offset: 0x0007E8B0
		public override TaskStatus OnUpdate()
		{
			if (!this._requirementsMet)
			{
				return TaskStatus.Failure;
			}
			if (this._ability.State == Ability.eState.Inactive || this._ability.State == Ability.eState.OnCooldown)
			{
				return TaskStatus.Success;
			}
			return TaskStatus.Running;
		}

		// Token: 0x04000C03 RID: 3075
		[SerializeField]
		private SharedSystemObject _sharedAbility;

		// Token: 0x04000C04 RID: 3076
		[SerializeField]
		private SharedGameObject _sharedTargetObject;

		// Token: 0x04000C05 RID: 3077
		[SerializeField]
		private SharedNullableVector3 _sharedTargetLocation;

		// Token: 0x04000C06 RID: 3078
		private EnemyController _enemyController;

		// Token: 0x04000C07 RID: 3079
		private Ability _ability;

		// Token: 0x04000C08 RID: 3080
		private bool _requirementsMet = true;
	}
}
