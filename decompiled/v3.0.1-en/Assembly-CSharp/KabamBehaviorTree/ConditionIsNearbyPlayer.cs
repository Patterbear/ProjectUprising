using System;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001BF RID: 447
	public class ConditionIsNearbyPlayer : Conditional
	{
		// Token: 0x06000FB8 RID: 4024 RVA: 0x000824C8 File Offset: 0x000806C8
		public override void OnAwake()
		{
			base.OnAwake();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
		}

		// Token: 0x06000FB9 RID: 4025 RVA: 0x000824E4 File Offset: 0x000806E4
		public override TaskStatus OnUpdate()
		{
			if (PlayerManager.LocalPlayerController() != null && (PlayerManager.LocalPlayerController().transform.position - this._enemyController.transform.position).sqrMagnitude < this._range * this._range)
			{
				return TaskStatus.Success;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x04000C77 RID: 3191
		private EnemyController _enemyController;

		// Token: 0x04000C78 RID: 3192
		[SerializeField]
		private float _range = 10f;
	}
}
