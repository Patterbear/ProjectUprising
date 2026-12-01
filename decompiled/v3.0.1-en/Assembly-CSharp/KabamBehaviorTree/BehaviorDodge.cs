using System;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x0200019A RID: 410
	public abstract class BehaviorDodge : BehaviorMoveTo
	{
		// Token: 0x06000F35 RID: 3893 RVA: 0x00080764 File Offset: 0x0007E964
		public override void OnStart()
		{
			base.OnStart();
			this._sharedFriends.Value = this._enemyController.FindAllFriendsInRadius(this._dodgeDistance, false);
			Vector3 dodgeDirection = this.GetDodgeDirection();
			Vector3 b = dodgeDirection * this._dodgeDistance;
			Vector3 position;
			this._canDodge = AIUtils.GetBestSideStepPosition(this._enemyController, this.transform.position + b, this._sharedFriends.Value, this._minDistanceToFriend, out position);
			if (this._canDodge)
			{
				this._enemyController.DodgeToPosition(position, this.GetDodgeAnim());
				base.RegisterForMovement();
			}
		}

		// Token: 0x06000F36 RID: 3894
		protected abstract eCharacterStateCommand GetDodgeAnim();

		// Token: 0x06000F37 RID: 3895
		protected abstract Vector3 GetDodgeDirection();

		// Token: 0x06000F38 RID: 3896 RVA: 0x00080800 File Offset: 0x0007EA00
		public override TaskStatus OnUpdate()
		{
			TaskStatus result = base.OnUpdate();
			if (!this._canDodge)
			{
				return TaskStatus.Failure;
			}
			return result;
		}

		// Token: 0x04000C0B RID: 3083
		[SerializeField]
		private float _dodgeDistance = 3f;

		// Token: 0x04000C0C RID: 3084
		[SerializeField]
		private SharedGameObjectList _sharedFriends;

		// Token: 0x04000C0D RID: 3085
		[SerializeField]
		private float _minDistanceToFriend = 2f;

		// Token: 0x04000C0E RID: 3086
		private bool _canDodge;
	}
}
