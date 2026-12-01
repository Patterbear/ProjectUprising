using System;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001BA RID: 442
	public class ConditionIsFacingTarget : Conditional
	{
		// Token: 0x06000FA6 RID: 4006 RVA: 0x00082114 File Offset: 0x00080314
		public override void OnAwake()
		{
			base.OnAwake();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x00082130 File Offset: 0x00080330
		private bool IsFacingTarget()
		{
			if (this._enemyController.Targeting.AttackTarget == null)
			{
				return false;
			}
			Vector3 forward = this._enemyController.transform.forward;
			Vector3 normalized = (this._enemyController.Targeting.AttackTarget.transform.position - this._enemyController.transform.position).normalized;
			float num = 0.017453292f * this._facingAngle;
			float f = Vector3.Dot(forward, normalized);
			return Mathf.Acos(f) < num;
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x000821C4 File Offset: 0x000803C4
		public override TaskStatus OnUpdate()
		{
			return (!this.IsFacingTarget()) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x04000C6B RID: 3179
		private EnemyController _enemyController;

		// Token: 0x04000C6C RID: 3180
		[SerializeField]
		private float _facingAngle;
	}
}
