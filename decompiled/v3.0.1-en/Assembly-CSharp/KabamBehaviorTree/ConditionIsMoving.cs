using System;
using BehaviorDesigner.Runtime.Tasks;

namespace KabamBehaviorTree
{
	// Token: 0x020001BD RID: 445
	public class ConditionIsMoving : Conditional
	{
		// Token: 0x06000FB2 RID: 4018 RVA: 0x000823A8 File Offset: 0x000805A8
		public override void OnAwake()
		{
			base.OnAwake();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x000823C4 File Offset: 0x000805C4
		public override TaskStatus OnUpdate()
		{
			if (this._enemyController.CharacterComponent.LocomotionComponent.RemainingDistance > 0f)
			{
				return TaskStatus.Success;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x04000C74 RID: 3188
		private EnemyController _enemyController;
	}
}
