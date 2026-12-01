using System;
using BehaviorDesigner.Runtime.Tasks;

namespace KabamBehaviorTree
{
	// Token: 0x020001B9 RID: 441
	public class ConditionIsAggroed : Conditional
	{
		// Token: 0x06000FA3 RID: 4003 RVA: 0x000820D4 File Offset: 0x000802D4
		public override void OnAwake()
		{
			base.OnAwake();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
		}

		// Token: 0x06000FA4 RID: 4004 RVA: 0x000820F0 File Offset: 0x000802F0
		public override TaskStatus OnUpdate()
		{
			if (this._enemyController.CombatController.EnemiesAttackingMe > 0)
			{
				return TaskStatus.Success;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x04000C6A RID: 3178
		private EnemyController _enemyController;
	}
}
