using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001A6 RID: 422
	public class BehaviorPositionBehind : BehaviorMoveTo
	{
		// Token: 0x06000F62 RID: 3938 RVA: 0x00080F1C File Offset: 0x0007F11C
		public override void OnStart()
		{
			base.OnStart();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
			this.locomotion = (LocomotionComponentAPP)this._enemyController.CharacterComponent.LocomotionComponent;
			this.locomotion.TurnOnAvoidance(false);
			List<GameObject> friends = AIUtils.FilterFriendsThatShareAI((!this._targetFiltering.useMyTargetClass) ? this._targetFiltering.targetClass : this._enemyController.CharacterModel.monsterClass, this._sharedFriends.Value, this._targetFiltering.targetSameClasses, this._targetFiltering.filterRanged);
			Vector3 pos;
			AIUtils.GetBestPositionBehindFriends(this._enemyController, this._enemyController.Targeting.AttackTarget.transform.position, friends, this._desiredOffsetBehind.Value, out pos);
			base.MoveToPosition(pos);
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x00080FFC File Offset: 0x0007F1FC
		public override void OnEnd()
		{
			this.locomotion.TurnOnAvoidance(true);
			base.OnEnd();
		}

		// Token: 0x04000C26 RID: 3110
		[SerializeField]
		private SharedGameObjectList _sharedFriends;

		// Token: 0x04000C27 RID: 3111
		[SerializeField]
		private SharedFloat _desiredOffsetBehind;

		// Token: 0x04000C28 RID: 3112
		private LocomotionComponentAPP locomotion;

		// Token: 0x04000C29 RID: 3113
		[SerializeField]
		private TargetFilteringData _targetFiltering;
	}
}
