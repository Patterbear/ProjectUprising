using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001C4 RID: 452
	public class ConditionShouldPositionBehind : Conditional
	{
		// Token: 0x06000FC9 RID: 4041 RVA: 0x00082A00 File Offset: 0x00080C00
		public override void OnStart()
		{
			base.OnStart();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
		}

		// Token: 0x06000FCA RID: 4042 RVA: 0x00082A1C File Offset: 0x00080C1C
		public override TaskStatus OnUpdate()
		{
			base.OnUpdate();
			List<GameObject> friends = AIUtils.FilterFriendsThatShareAI((!this._targetFiltering.useMyTargetClass) ? this._targetFiltering.targetClass : this._enemyController.CharacterModel.monsterClass, this._sharedFriends.Value, this._targetFiltering.targetSameClasses, this._targetFiltering.filterRanged);
			Vector3 pos;
			bool bestPositionBehindFriends = AIUtils.GetBestPositionBehindFriends(this._enemyController, this._enemyController.Targeting.AttackTarget.transform.position, friends, this._desiredOffsetBehind.Value, out pos);
			if (!bestPositionBehindFriends || AIUtils.Get2DDistanceSquared(this._enemyController.transform.position, pos) < this._minDistance * this._minDistance)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x04000C83 RID: 3203
		private EnemyController _enemyController;

		// Token: 0x04000C84 RID: 3204
		[SerializeField]
		private SharedGameObjectList _sharedFriends;

		// Token: 0x04000C85 RID: 3205
		[SerializeField]
		private SharedFloat _desiredOffsetBehind;

		// Token: 0x04000C86 RID: 3206
		[SerializeField]
		private float _minDistance = 3f;

		// Token: 0x04000C87 RID: 3207
		[SerializeField]
		private TargetFilteringData _targetFiltering;
	}
}
