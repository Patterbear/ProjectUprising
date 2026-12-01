using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x02000196 RID: 406
	public class BehaviorAssignLineFormation : BehaviorDesigner.Runtime.Tasks.Action
	{
		// Token: 0x06000F27 RID: 3879 RVA: 0x000803D8 File Offset: 0x0007E5D8
		public override void OnAwake()
		{
			base.OnAwake();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x000803F4 File Offset: 0x0007E5F4
		public override void OnStart()
		{
			base.OnStart();
			List<GameObject> list = AIUtils.FilterFriendsThatShareAI((!this._filteringData.useMyTargetClass) ? this._filteringData.targetClass : this._enemyController.CharacterModel.monsterClass, this._sharedFriends.Value, this._filteringData.targetSameClasses, this._filteringData.filterRanged);
			Vector3 origin;
			Vector3[] friendPoints;
			if (AIUtils.GetBestPositionForFormation(this._enemyController, this._enemyController.Targeting.AttackTarget.transform.position, list, this._sharedDesiredLineSpacing.Value, out origin, out friendPoints))
			{
				this.DispatchEvents(list, origin, friendPoints);
			}
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x000804A4 File Offset: 0x0007E6A4
		private void DispatchEvents(List<GameObject> formationFriends, Vector3 origin, Vector3[] friendPoints)
		{
			EventManager.instance.Raise(new FormationDestinationEvent(origin, this._enemyController.gameObject));
			for (int i = 0; i < formationFriends.Count; i++)
			{
				EventManager.instance.Raise(new FormationDestinationEvent(friendPoints[i], formationFriends[i]));
			}
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x00080508 File Offset: 0x0007E708
		public override TaskStatus OnUpdate()
		{
			return TaskStatus.Success;
		}

		// Token: 0x04000BFD RID: 3069
		private EnemyController _enemyController;

		// Token: 0x04000BFE RID: 3070
		[SerializeField]
		private SharedGameObjectList _sharedFriends;

		// Token: 0x04000BFF RID: 3071
		[SerializeField]
		private SharedFloat _sharedDesiredLineSpacing;

		// Token: 0x04000C00 RID: 3072
		[SerializeField]
		private TargetFilteringData _filteringData;
	}
}
