using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001BB RID: 443
	public class ConditionIsInLineFormation : Conditional
	{
		// Token: 0x06000FAA RID: 4010 RVA: 0x000821EC File Offset: 0x000803EC
		public override void OnAwake()
		{
			base.OnAwake();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x00082208 File Offset: 0x00080408
		public override void OnStart()
		{
			base.OnStart();
			this._isInFormation = false;
			List<GameObject> list = AIUtils.FilterFriendsThatShareAI((!this._targetFiltering.useMyTargetClass) ? this._targetFiltering.targetClass : this._enemyController.CharacterModel.monsterClass, this._sharedFriends.Value, this._targetFiltering.targetSameClasses, this._targetFiltering.filterRanged);
			Vector3 point;
			Vector3[] friendPoints;
			if (AIUtils.GetBestPositionForFormation(this._enemyController, this._enemyController.Targeting.AttackTarget.transform.position, list, this._sharedDesiredLineSpacing.Value, out point, out friendPoints))
			{
				this._isInFormation = this.VerifyFormation(list, point, friendPoints);
			}
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x000822C4 File Offset: 0x000804C4
		public override TaskStatus OnUpdate()
		{
			return (!this._isInFormation) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x000822D8 File Offset: 0x000804D8
		private bool VerifyFormation(List<GameObject> formationFriends, Vector3 point, Vector3[] friendPoints)
		{
			if (AIUtils.Get2DDistanceSquared(point, this._enemyController.transform.position) > this._outOfFormationThreshold * this._outOfFormationThreshold)
			{
				return false;
			}
			for (int i = 0; i < formationFriends.Count; i++)
			{
				if (AIUtils.Get2DDistanceSquared(formationFriends[i].transform.position, friendPoints[i]) > this._outOfFormationThreshold * this._outOfFormationThreshold)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04000C6D RID: 3181
		private EnemyController _enemyController;

		// Token: 0x04000C6E RID: 3182
		[SerializeField]
		private SharedGameObjectList _sharedFriends;

		// Token: 0x04000C6F RID: 3183
		[SerializeField]
		private SharedFloat _sharedDesiredLineSpacing;

		// Token: 0x04000C70 RID: 3184
		[SerializeField]
		private TargetFilteringData _targetFiltering;

		// Token: 0x04000C71 RID: 3185
		private bool _isInFormation;

		// Token: 0x04000C72 RID: 3186
		private float _outOfFormationThreshold = 1f;
	}
}
