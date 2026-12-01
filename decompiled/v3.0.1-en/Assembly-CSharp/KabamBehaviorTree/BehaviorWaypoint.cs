using System;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001AE RID: 430
	public class BehaviorWaypoint : BehaviorMoveTo
	{
		// Token: 0x06000F7C RID: 3964 RVA: 0x0008178C File Offset: 0x0007F98C
		public override void OnStart()
		{
			base.OnStart();
			this._hasReachedTarget = false;
			this._waypoint = this.GetNextValidWaypoint();
			if (this._waypoint != null)
			{
				base.MoveToPosition(this._waypoint.transform.position);
			}
		}

		// Token: 0x06000F7D RID: 3965 RVA: 0x000817DC File Offset: 0x0007F9DC
		public override TaskStatus OnUpdate()
		{
			if (this._enemyController.Targeting.AttackTarget != null || this._waypoint == null)
			{
				return TaskStatus.Success;
			}
			if (this._hasReachedTarget)
			{
				this._waypoint = this.GetNextValidWaypoint();
				if (this._waypoint != null)
				{
					this._hasReachedTarget = false;
					this._enemyController.MoveToPosition(new Vector3?(this._waypoint.transform.position), true, false);
				}
			}
			return TaskStatus.Running;
		}

		// Token: 0x06000F7E RID: 3966 RVA: 0x0008186C File Offset: 0x0007FA6C
		private GameObject GetNextValidWaypoint()
		{
			if (this._enemyController != null && this._enemyController.ParentSpawnerLoc != null)
			{
				return this._enemyController.ParentSpawnerLoc.SetIndexToNextWaypoint();
			}
			return null;
		}

		// Token: 0x04000C50 RID: 3152
		private GameObject _waypoint;
	}
}
