using System;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x0200019F RID: 415
	public class BehaviorGetInAttackRange : BehaviorDesigner.Runtime.Tasks.Action
	{
		// Token: 0x06000F46 RID: 3910 RVA: 0x000808B4 File Offset: 0x0007EAB4
		public override void OnStart()
		{
			base.OnStart();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
			this._combatController = this.gameObject.GetComponent<CombatController>();
			this.startedInRange = this._combatController.IsInRangeOfTarget();
			if (!this.startedInRange)
			{
				this._enemyController.ChaseTarget();
				this.rangeToBeWithin = this.maxRangePercent.Value * this._enemyController.CombatController.AttackRangeSq;
			}
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x00080934 File Offset: 0x0007EB34
		public override TaskStatus OnUpdate()
		{
			float sqrMagnitude = (this._enemyController.Targeting.AttackTarget.transform.position - this._enemyController.transform.position).sqrMagnitude;
			if (this.startedInRange)
			{
				return TaskStatus.Success;
			}
			if ((this._combatController.IsMelee || sqrMagnitude <= this.rangeToBeWithin) && this._combatController.IsInRangeOfTarget())
			{
				this._enemyController.IdleCharacter();
				return TaskStatus.Success;
			}
			if (this._enemyController.CharacterComponent.State != eCharacterState.ChaseTarget || this._enemyController.CharacterComponent.State != eCharacterState.ChaseTargetSlot)
			{
				this._enemyController.ChaseTarget();
			}
			return TaskStatus.Running;
		}

		// Token: 0x04000C0F RID: 3087
		private EnemyController _enemyController;

		// Token: 0x04000C10 RID: 3088
		private CombatController _combatController;

		// Token: 0x04000C11 RID: 3089
		[SerializeField]
		private SharedFloat maxRangePercent = 1f;

		// Token: 0x04000C12 RID: 3090
		private float rangeToBeWithin;

		// Token: 0x04000C13 RID: 3091
		private bool startedInRange;
	}
}
