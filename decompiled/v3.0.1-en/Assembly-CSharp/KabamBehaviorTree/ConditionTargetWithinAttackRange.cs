using System;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001C6 RID: 454
	public class ConditionTargetWithinAttackRange : Conditional
	{
		// Token: 0x06000FD0 RID: 4048 RVA: 0x00082BE0 File Offset: 0x00080DE0
		public override void OnAwake()
		{
			base.OnAwake();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
		}

		// Token: 0x06000FD1 RID: 4049 RVA: 0x00082BFC File Offset: 0x00080DFC
		public override void OnStart()
		{
			base.OnStart();
			this.rangeToBeWithin = this.maxRangePercent.Value * this._enemyController.CombatController.AttackRangeSq;
		}

		// Token: 0x06000FD2 RID: 4050 RVA: 0x00082C34 File Offset: 0x00080E34
		public override TaskStatus OnUpdate()
		{
			float sqrMagnitude = (this._enemyController.Targeting.AttackTarget.transform.position - this._enemyController.transform.position).sqrMagnitude;
			if (sqrMagnitude <= this.rangeToBeWithin)
			{
				return TaskStatus.Success;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x04000C8B RID: 3211
		private EnemyController _enemyController;

		// Token: 0x04000C8C RID: 3212
		[SerializeField]
		private SharedFloat maxRangePercent = 1f;

		// Token: 0x04000C8D RID: 3213
		private float rangeToBeWithin;
	}
}
