using System;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001C5 RID: 453
	public class ConditionTargetHasNumberAggroed : Conditional
	{
		// Token: 0x06000FCC RID: 4044 RVA: 0x00082AFC File Offset: 0x00080CFC
		public override void OnAwake()
		{
			base.OnAwake();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
		}

		// Token: 0x06000FCD RID: 4045 RVA: 0x00082B18 File Offset: 0x00080D18
		private bool MeetsRequirement()
		{
			bool result = false;
			if (this._enemyController.Targeting.AttackTarget == null)
			{
				return false;
			}
			CombatController component = this._enemyController.Targeting.AttackTarget.GetComponent<CombatController>();
			if (component == null)
			{
				return false;
			}
			eResourceRequirementType eResourceRequirementType = this.direction;
			if (eResourceRequirementType != eResourceRequirementType.GreaterThanOrEqual)
			{
				if (eResourceRequirementType == eResourceRequirementType.LessThanOrEqual)
				{
					result = (component.EnemiesAttackingMe <= this._numberAggroed);
				}
			}
			else
			{
				result = (component.EnemiesAttackingMe >= this._numberAggroed);
			}
			return result;
		}

		// Token: 0x06000FCE RID: 4046 RVA: 0x00082BB4 File Offset: 0x00080DB4
		public override TaskStatus OnUpdate()
		{
			return (!this.MeetsRequirement()) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x04000C88 RID: 3208
		private EnemyController _enemyController;

		// Token: 0x04000C89 RID: 3209
		[SerializeField]
		private int _numberAggroed = 1;

		// Token: 0x04000C8A RID: 3210
		[SerializeField]
		public eResourceRequirementType direction;
	}
}
