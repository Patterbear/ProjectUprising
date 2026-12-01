using System;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001AC RID: 428
	public class BehaviorTetherToPlayer : BehaviorDesigner.Runtime.Tasks.Action
	{
		// Token: 0x06000F75 RID: 3957 RVA: 0x0008142C File Offset: 0x0007F62C
		public override void OnStart()
		{
			base.OnStart();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
			this._player = PlayerManager.LocalPlayerController();
			if (this._player != null)
			{
				this._enemyController.MoveToPosition(new Vector3?(this._player.transform.position), true, false);
				this._lastKnownPosition = this._player.transform.position;
			}
		}

		// Token: 0x06000F76 RID: 3958 RVA: 0x000814A4 File Offset: 0x0007F6A4
		public override TaskStatus OnUpdate()
		{
			if (this._player == null)
			{
				return TaskStatus.Failure;
			}
			if ((this._enemyController.transform.position - this._player.transform.position).sqrMagnitude < this._minRange * this._minRange)
			{
				this._enemyController.MoveToPosition(null, true, false);
				return TaskStatus.Success;
			}
			if ((this._player.transform.position - this._lastKnownPosition).sqrMagnitude > 16f)
			{
				this._enemyController.MoveToPosition(new Vector3?(this._player.transform.position), true, false);
				this._lastKnownPosition = this._player.transform.position;
			}
			return TaskStatus.Running;
		}

		// Token: 0x04000C3E RID: 3134
		private const float _minPathDistanceSq = 16f;

		// Token: 0x04000C3F RID: 3135
		private EnemyController _enemyController;

		// Token: 0x04000C40 RID: 3136
		private PlayerController _player;

		// Token: 0x04000C41 RID: 3137
		[SerializeField]
		private float _minRange = 8f;

		// Token: 0x04000C42 RID: 3138
		private Vector3 _lastKnownPosition;
	}
}
