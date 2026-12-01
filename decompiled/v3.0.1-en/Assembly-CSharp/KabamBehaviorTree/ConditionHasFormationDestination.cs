using System;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001B3 RID: 435
	public class ConditionHasFormationDestination : Conditional
	{
		// Token: 0x06000F8E RID: 3982 RVA: 0x00081D98 File Offset: 0x0007FF98
		public override void OnAwake()
		{
			base.OnAwake();
			this._sharedFormationDestination.Value = null;
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
			EventManager.instance.AddListener<FormationDestinationEvent>(new EventManager.EventDelegate<FormationDestinationEvent>(this.OnFormationDestination), true);
		}

		// Token: 0x06000F8F RID: 3983 RVA: 0x00081DE8 File Offset: 0x0007FFE8
		public override TaskStatus OnUpdate()
		{
			if (this._sharedFormationDestination.Value != null)
			{
				return TaskStatus.Success;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x06000F90 RID: 3984 RVA: 0x00081E10 File Offset: 0x00080010
		private void OnFormationDestination(FormationDestinationEvent evt)
		{
			if (this._enemyController != null && evt.target == this._enemyController.gameObject)
			{
				this._sharedFormationDestination.Value = new Vector3?(evt.destination);
			}
		}

		// Token: 0x06000F91 RID: 3985 RVA: 0x00081E60 File Offset: 0x00080060
		public override void OnBehaviorComplete()
		{
			base.OnBehaviorComplete();
			EventManager.instance.RemoveListener<FormationDestinationEvent>(new EventManager.EventDelegate<FormationDestinationEvent>(this.OnFormationDestination));
		}

		// Token: 0x04000C62 RID: 3170
		private EnemyController _enemyController;

		// Token: 0x04000C63 RID: 3171
		[SerializeField]
		private SharedNullableVector3 _sharedFormationDestination;
	}
}
