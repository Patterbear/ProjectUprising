using System;
using BehaviorDesigner.Runtime.Tasks;

namespace KabamBehaviorTree
{
	// Token: 0x020001A3 RID: 419
	public class BehaviorInterruptCurrentCast : BehaviorDesigner.Runtime.Tasks.Action
	{
		// Token: 0x06000F53 RID: 3923 RVA: 0x00080BAC File Offset: 0x0007EDAC
		public override void OnAwake()
		{
			base.OnAwake();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
		}

		// Token: 0x06000F54 RID: 3924 RVA: 0x00080BC8 File Offset: 0x0007EDC8
		public override TaskStatus OnUpdate()
		{
			if (this._enemyController.CharacterComponent.State != eCharacterState.Casting)
			{
				return TaskStatus.Success;
			}
			this._enemyController.IdleCharacter();
			return TaskStatus.Success;
		}

		// Token: 0x04000C18 RID: 3096
		private EnemyController _enemyController;
	}
}
