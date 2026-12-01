using System;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001A5 RID: 421
	public class BehaviorMoveTo : BehaviorDesigner.Runtime.Tasks.Action
	{
		// Token: 0x06000F5A RID: 3930 RVA: 0x00080DA4 File Offset: 0x0007EFA4
		public override void OnAwake()
		{
			base.OnAwake();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x00080DC0 File Offset: 0x0007EFC0
		public override void OnStart()
		{
			base.OnStart();
			this._hasReachedTarget = false;
			this._hasMovementTarget = false;
			this._currentBehaviorStartTime = Time.time;
			if (this._sharedTargetPos != null && this._sharedTargetPos.Value != null)
			{
				this.MoveToPosition(this._sharedTargetPos.Value.Value);
			}
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x00080E28 File Offset: 0x0007F028
		protected void MoveToPosition(Vector3 pos)
		{
			this._enemyController.MoveToPosition(new Vector3?(pos), true, false);
			this.RegisterForMovement();
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x00080E44 File Offset: 0x0007F044
		protected void RegisterForMovement()
		{
			this._hasMovementTarget = true;
			EventManager.instance.AddListener<MovementCompleteEvent>(new EventManager.EventDelegate<MovementCompleteEvent>(this.OnMovementComplete), true);
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x00080E64 File Offset: 0x0007F064
		public override TaskStatus OnUpdate()
		{
			if (!this._hasMovementTarget || this._hasReachedTarget || (Time.time - this._currentBehaviorStartTime > this._maxTimeAllowed && this._maxTimeAllowed > 0.001f))
			{
				return TaskStatus.Success;
			}
			return TaskStatus.Running;
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x00080EB4 File Offset: 0x0007F0B4
		public override void OnEnd()
		{
			base.OnEnd();
			this._enemyController.MoveToPosition(null, true, false);
			EventManager.instance.RemoveListener<MovementCompleteEvent>(new EventManager.EventDelegate<MovementCompleteEvent>(this.OnMovementComplete));
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x00080EF4 File Offset: 0x0007F0F4
		protected void OnMovementComplete(MovementCompleteEvent evt)
		{
			if (evt.character == this._enemyController)
			{
				this._hasReachedTarget = true;
			}
		}

		// Token: 0x04000C20 RID: 3104
		protected EnemyController _enemyController;

		// Token: 0x04000C21 RID: 3105
		[SerializeField]
		private float _maxTimeAllowed = -1f;

		// Token: 0x04000C22 RID: 3106
		[SerializeField]
		private SharedNullableVector3 _sharedTargetPos;

		// Token: 0x04000C23 RID: 3107
		protected float _currentBehaviorStartTime;

		// Token: 0x04000C24 RID: 3108
		protected bool _hasReachedTarget;

		// Token: 0x04000C25 RID: 3109
		private bool _hasMovementTarget;
	}
}
