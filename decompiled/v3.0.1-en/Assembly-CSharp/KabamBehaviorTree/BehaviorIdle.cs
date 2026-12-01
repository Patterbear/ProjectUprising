using System;
using BehaviorDesigner.Runtime.Tasks;

namespace KabamBehaviorTree
{
	// Token: 0x020001A2 RID: 418
	public class BehaviorIdle : BehaviorDesigner.Runtime.Tasks.Action
	{
		// Token: 0x06000F50 RID: 3920 RVA: 0x00080B70 File Offset: 0x0007ED70
		public override void OnStart()
		{
			base.OnStart();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
			this._enemyController.IdleCharacter();
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x00080BA0 File Offset: 0x0007EDA0
		public override TaskStatus OnUpdate()
		{
			return TaskStatus.Success;
		}

		// Token: 0x04000C17 RID: 3095
		private EnemyController _enemyController;
	}
}
