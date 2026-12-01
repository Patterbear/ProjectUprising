using System;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001A8 RID: 424
	public class BehaviorRetreat : BehaviorDesigner.Runtime.Tasks.Action
	{
		// Token: 0x06000F67 RID: 3943 RVA: 0x000810B0 File Offset: 0x0007F2B0
		public override void OnStart()
		{
			base.OnStart();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
			this._currentRetreatStartTime = Time.time;
			this._hasFleeEnded = false;
			Vector3 value;
			this._hasRetreatPoint = AIUtils.GetBestRetreatPosition(this.transform.position, this._enemyController.Targeting.AttackTarget.transform.position, this._retreatDistance, out value, this._minRetreatDistance);
			if (this._hasRetreatPoint)
			{
				this._enemyController.MoveToPosition(new Vector3?(value), true, false);
			}
			EventManager.instance.AddListener<MovementCompleteEvent>(new EventManager.EventDelegate<MovementCompleteEvent>(this.OnMovementComplete), true);
		}

		// Token: 0x06000F68 RID: 3944 RVA: 0x0008115C File Offset: 0x0007F35C
		public override TaskStatus OnUpdate()
		{
			if (!this._hasRetreatPoint)
			{
				return TaskStatus.Failure;
			}
			float num = Time.time - this._currentRetreatStartTime;
			if ((this._enemyController.CombatController.EnemiesAttackingMe == 0 && num > this._retreatTime / 2f) || num > this._retreatTime || this._hasFleeEnded)
			{
				return TaskStatus.Success;
			}
			return TaskStatus.Running;
		}

		// Token: 0x06000F69 RID: 3945 RVA: 0x000811C4 File Offset: 0x0007F3C4
		public override void OnEnd()
		{
			base.OnEnd();
			this._enemyController.MoveToPosition(null, true, false);
			EventManager.instance.RemoveListener<MovementCompleteEvent>(new EventManager.EventDelegate<MovementCompleteEvent>(this.OnMovementComplete));
		}

		// Token: 0x06000F6A RID: 3946 RVA: 0x00081204 File Offset: 0x0007F404
		private void OnMovementComplete(MovementCompleteEvent evt)
		{
			if (evt.character == this._enemyController)
			{
				this._hasFleeEnded = true;
			}
		}

		// Token: 0x04000C2C RID: 3116
		[SerializeField]
		private float _retreatTime = 2f;

		// Token: 0x04000C2D RID: 3117
		[SerializeField]
		private float _retreatDistance = 15f;

		// Token: 0x04000C2E RID: 3118
		[SerializeField]
		private float _minRetreatDistance = 3f;

		// Token: 0x04000C2F RID: 3119
		private EnemyController _enemyController;

		// Token: 0x04000C30 RID: 3120
		private float _currentRetreatStartTime;

		// Token: 0x04000C31 RID: 3121
		private bool _hasFleeEnded;

		// Token: 0x04000C32 RID: 3122
		private bool _hasRetreatPoint;
	}
}
