using System;
using BehaviorDesigner.Runtime.Tasks;

namespace KabamBehaviorTree
{
	// Token: 0x020001B8 RID: 440
	public class ConditionHasWaypoint : Conditional
	{
		// Token: 0x06000FA0 RID: 4000 RVA: 0x0008205C File Offset: 0x0008025C
		public override void OnAwake()
		{
			base.OnAwake();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
		}

		// Token: 0x06000FA1 RID: 4001 RVA: 0x00082078 File Offset: 0x00080278
		public override TaskStatus OnUpdate()
		{
			if (this._enemyController != null && this._enemyController.ParentSpawnerLoc != null)
			{
				return (!this._enemyController.ParentSpawnerLoc.HasValidWaypoint) ? TaskStatus.Failure : TaskStatus.Success;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x04000C69 RID: 3177
		private EnemyController _enemyController;
	}
}
