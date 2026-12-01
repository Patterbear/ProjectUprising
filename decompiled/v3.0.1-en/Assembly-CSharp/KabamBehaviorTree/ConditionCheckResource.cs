using System;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001B0 RID: 432
	public class ConditionCheckResource : Conditional
	{
		// Token: 0x06000F84 RID: 3972 RVA: 0x000819F4 File Offset: 0x0007FBF4
		public override void OnAwake()
		{
			base.OnAwake();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
		}

		// Token: 0x06000F85 RID: 3973 RVA: 0x00081A10 File Offset: 0x0007FC10
		public override TaskStatus OnUpdate()
		{
			eResourceRequirementType direction = this._direction;
			bool flag;
			if (direction != eResourceRequirementType.GreaterThanOrEqual)
			{
				flag = (direction == eResourceRequirementType.LessThanOrEqual && this._enemyController.Stats.HasLessThanOrEqual(this._type, this._amount, this._treatAmountAsPercent));
			}
			else
			{
				flag = this._enemyController.Stats.HasGreaterThanOrEqual(this._type, this._amount, this._treatAmountAsPercent);
			}
			return (!flag) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x04000C53 RID: 3155
		[SerializeField]
		private eResourceType _type;

		// Token: 0x04000C54 RID: 3156
		[SerializeField]
		private eResourceRequirementType _direction;

		// Token: 0x04000C55 RID: 3157
		[SerializeField]
		private float _amount;

		// Token: 0x04000C56 RID: 3158
		[SerializeField]
		private bool _treatAmountAsPercent;

		// Token: 0x04000C57 RID: 3159
		private EnemyController _enemyController;
	}
}
