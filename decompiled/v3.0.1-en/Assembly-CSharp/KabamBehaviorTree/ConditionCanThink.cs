using System;
using BehaviorDesigner.Runtime.Tasks;

namespace KabamBehaviorTree
{
	// Token: 0x020001AF RID: 431
	public class ConditionCanThink : Conditional
	{
		// Token: 0x06000F80 RID: 3968 RVA: 0x000818BC File Offset: 0x0007FABC
		public override void OnAwake()
		{
			base.OnAwake();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
			this._conditionComponent = this.gameObject.GetComponent<ConditionComponent>();
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x000818F4 File Offset: 0x0007FAF4
		private bool CanThink()
		{
			if (this._enemyController.Stats == null)
			{
				return false;
			}
			bool flag = this._enemyController.Stats.IsAlive && this._enemyController.IsLocallyOwned && this._enemyController.CharacterComponent.State != eCharacterState.Fear && this._enemyController.CharacterComponent.State != eCharacterState.Spawn && this._enemyController.CharacterComponent.State != eCharacterState.Interrupt && this._enemyController.CharacterComponent.State != eCharacterState.Transform && this._enemyController.CharacterComponent.State != eCharacterState.Spawn && base.Owner.enabled;
			if (this._conditionComponent != null)
			{
				flag &= this._conditionComponent.CanUseCombat;
			}
			return flag;
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x000819DC File Offset: 0x0007FBDC
		public override TaskStatus OnUpdate()
		{
			if (this.CanThink())
			{
				return TaskStatus.Success;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x04000C51 RID: 3153
		private EnemyController _enemyController;

		// Token: 0x04000C52 RID: 3154
		private ConditionComponent _conditionComponent;
	}
}
