using System;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001B4 RID: 436
	public class ConditionHasNearbyFriends : Conditional
	{
		// Token: 0x06000F93 RID: 3987 RVA: 0x00081E94 File Offset: 0x00080094
		public override void OnStart()
		{
			base.OnStart();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
			this._sharedFriends.Value = this._enemyController.FindAllFriendsInRadius(this._friendSearchRadius, false);
		}

		// Token: 0x06000F94 RID: 3988 RVA: 0x00081ED8 File Offset: 0x000800D8
		public override TaskStatus OnUpdate()
		{
			if (this._sharedFriends.Value.Count > 0)
			{
				return TaskStatus.Success;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x04000C64 RID: 3172
		private EnemyController _enemyController;

		// Token: 0x04000C65 RID: 3173
		[SerializeField]
		private SharedGameObjectList _sharedFriends;

		// Token: 0x04000C66 RID: 3174
		[SerializeField]
		private float _friendSearchRadius = 5f;
	}
}
