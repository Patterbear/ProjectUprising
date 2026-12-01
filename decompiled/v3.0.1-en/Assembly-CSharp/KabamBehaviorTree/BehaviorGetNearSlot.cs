using System;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001A0 RID: 416
	public class BehaviorGetNearSlot : BehaviorDesigner.Runtime.Tasks.Action
	{
		// Token: 0x06000F49 RID: 3913 RVA: 0x00080A00 File Offset: 0x0007EC00
		public override void OnAwake()
		{
			base.OnAwake();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x00080A1C File Offset: 0x0007EC1C
		public override TaskStatus OnUpdate()
		{
			if (!this._enemyController.CombatController.IsMelee)
			{
				Debug.LogWarning("Slot behavior run on an AI that is ranged!");
				return TaskStatus.Failure;
			}
			if (this._enemyController.Targeting.AttackTarget == null)
			{
				return TaskStatus.Failure;
			}
			if (this._enemyController.IsInRangeOfSlot(this._enemyController.Targeting.AttackTarget, 1f))
			{
				return TaskStatus.Success;
			}
			if (this._enemyController.CharacterComponent.State != eCharacterState.ChaseTargetSlot)
			{
				this._enemyController.IdleCharacter();
				this._enemyController.ChaseTarget();
			}
			return TaskStatus.Running;
		}

		// Token: 0x04000C14 RID: 3092
		private EnemyController _enemyController;
	}
}
