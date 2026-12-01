using System;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001BE RID: 446
	public class ConditionIsNearSlot : Conditional
	{
		// Token: 0x06000FB5 RID: 4021 RVA: 0x00082408 File Offset: 0x00080608
		public override void OnAwake()
		{
			base.OnAwake();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
		}

		// Token: 0x06000FB6 RID: 4022 RVA: 0x00082424 File Offset: 0x00080624
		public override TaskStatus OnUpdate()
		{
			if (this._enemyController.Targeting.AttackTarget == null)
			{
				return TaskStatus.Failure;
			}
			Vector3? currentSlotPosition = this._enemyController.GetCurrentSlotPosition(this._enemyController.Targeting.AttackTarget);
			if (currentSlotPosition == null)
			{
				return TaskStatus.Failure;
			}
			return ((this._enemyController.transform.position - currentSlotPosition.Value).sqrMagnitude >= this.distSqToSuccess) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x04000C75 RID: 3189
		private EnemyController _enemyController;

		// Token: 0x04000C76 RID: 3190
		[SerializeField]
		private float distSqToSuccess = 2f;
	}
}
