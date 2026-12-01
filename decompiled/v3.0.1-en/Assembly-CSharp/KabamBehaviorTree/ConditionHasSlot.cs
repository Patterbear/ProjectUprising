using System;
using BehaviorDesigner.Runtime.Tasks;

namespace KabamBehaviorTree
{
	// Token: 0x020001B6 RID: 438
	public class ConditionHasSlot : Conditional
	{
		// Token: 0x06000F99 RID: 3993 RVA: 0x00081F10 File Offset: 0x00080110
		public override void OnAwake()
		{
			base.OnAwake();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
		}

		// Token: 0x06000F9A RID: 3994 RVA: 0x00081F2C File Offset: 0x0008012C
		public override void OnStart()
		{
			base.OnStart();
			if (this._enemyController.Targeting.AttackTarget != null && !this._enemyController.HasRequestedSlotForTarget(this._enemyController.Targeting.AttackTarget))
			{
				this._enemyController.RequestSlot(this._enemyController.Targeting.AttackTarget);
			}
		}

		// Token: 0x06000F9B RID: 3995 RVA: 0x00081F98 File Offset: 0x00080198
		public override TaskStatus OnUpdate()
		{
			return (!(this._enemyController.Targeting.AttackTarget != null) || !this._enemyController.HasSlotForTarget(this._enemyController.Targeting.AttackTarget) || this._enemyController.GetCurrentSlotPosition(this._enemyController.Targeting.AttackTarget) == null) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x04000C67 RID: 3175
		private EnemyController _enemyController;
	}
}
