using System;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001A9 RID: 425
	public class BehaviorSeparateInRange : BehaviorMoveTo
	{
		// Token: 0x06000F6C RID: 3948 RVA: 0x00081244 File Offset: 0x0007F444
		public override void OnStart()
		{
			base.OnStart();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
			this._canSeparate = (this._sharedFriends.Value.Count > 0);
			if (this._sharedFriends.Value.Count > 0)
			{
				Vector3 pos;
				this._canSeparate = AIUtils.GetBestSeparationSeekPositionForEnemy(this._enemyController, this._enemyController.Targeting.AttackTarget.transform.position, this._sharedFriends.Value, this._travelDistance, out pos, this._minTravelDistance);
				if (this._canSeparate)
				{
					base.MoveToPosition(pos);
				}
			}
		}

		// Token: 0x06000F6D RID: 3949 RVA: 0x000812F0 File Offset: 0x0007F4F0
		public override TaskStatus OnUpdate()
		{
			TaskStatus result = base.OnUpdate();
			if (!this._canSeparate)
			{
				return TaskStatus.Failure;
			}
			return result;
		}

		// Token: 0x04000C33 RID: 3123
		[SerializeField]
		private float _travelDistance = 5f;

		// Token: 0x04000C34 RID: 3124
		[SerializeField]
		private float _minTravelDistance = 2f;

		// Token: 0x04000C35 RID: 3125
		[SerializeField]
		private SharedGameObjectList _sharedFriends;

		// Token: 0x04000C36 RID: 3126
		private bool _canSeparate;
	}
}
