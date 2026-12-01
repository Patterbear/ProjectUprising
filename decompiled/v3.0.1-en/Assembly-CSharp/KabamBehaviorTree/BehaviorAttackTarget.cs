using System;
using BehaviorDesigner.Runtime.Tasks;

namespace KabamBehaviorTree
{
	// Token: 0x02000197 RID: 407
	public class BehaviorAttackTarget : BehaviorDesigner.Runtime.Tasks.Action
	{
		// Token: 0x06000F2C RID: 3884 RVA: 0x00080514 File Offset: 0x0007E714
		public override void OnStart()
		{
			base.OnStart();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
			this._enemyController.AttackOurTarget();
			this._combatController = this.gameObject.GetComponent<CombatController>();
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x00080554 File Offset: 0x0007E754
		public override TaskStatus OnUpdate()
		{
			if (this._enemyController.Targeting.AttackTarget == null || !this._enemyController.Targeting.AttackTarget.GetComponent<BaseStatsComponent>().IsAlive)
			{
				return TaskStatus.Success;
			}
			if (!this._combatController.IsInRangeOfTarget() || (this._enemyController.CombatController.IsMelee && !this._enemyController.IsInRangeOfSlot(this._enemyController.Targeting.AttackTarget, 4f)))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Running;
		}

		// Token: 0x04000C01 RID: 3073
		private EnemyController _enemyController;

		// Token: 0x04000C02 RID: 3074
		private CombatController _combatController;
	}
}
