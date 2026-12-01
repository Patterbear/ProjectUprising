using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001AD RID: 429
	public class BehaviorWander : BehaviorDesigner.Runtime.Tasks.Action
	{
		// Token: 0x06000F78 RID: 3960 RVA: 0x000815C0 File Offset: 0x0007F7C0
		public override void OnAwake()
		{
			base.OnAwake();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
		}

		// Token: 0x06000F79 RID: 3961 RVA: 0x000815DC File Offset: 0x0007F7DC
		public override void OnStart()
		{
			base.OnStart();
			this._behaviorStartTime = Time.time;
			if (!this._timedOut || (this.transform.position - this._startingPosition).sqrMagnitude > 36f)
			{
				this._startingPosition = this.transform.position;
				if (this._enemyController.Targeting.AttackTarget != null && this._wanderAroundTarget)
				{
					this._startingPosition = this._enemyController.Targeting.AttackTarget.transform.position;
				}
				this._timeToWait = UnityEngine.Random.Range(this._minTimeBetweenEachMove, this._maxTimeBetweenEachMove);
			}
			this._timedOut = false;
		}

		// Token: 0x06000F7A RID: 3962 RVA: 0x000816A4 File Offset: 0x0007F8A4
		public override TaskStatus OnUpdate()
		{
			if (this._interruptOnTarget && this._enemyController.Targeting.AttackTarget != null)
			{
				return TaskStatus.Success;
			}
			this._timeToWait -= Time.deltaTime;
			if (this._timeToWait <= 0f)
			{
				List<Vector3> randomPointsOnNavmesh = AStarPathfindingUtils.GetRandomPointsOnNavmesh(this._startingPosition, 1, this._maxWanderRadius, this._minWanderRadius, 0f);
				if (randomPointsOnNavmesh.Count == 0)
				{
					return TaskStatus.Failure;
				}
				this._latestDestination = randomPointsOnNavmesh[0];
				this._enemyController.MoveToPosition(new Vector3?(this._latestDestination), true, false);
				this._timeToWait = UnityEngine.Random.Range(this._minTimeBetweenEachMove, this._maxTimeBetweenEachMove);
			}
			if (Time.time - this._behaviorStartTime > this._wanderTime)
			{
				this._timedOut = true;
				return TaskStatus.Success;
			}
			return TaskStatus.Running;
		}

		// Token: 0x04000C43 RID: 3139
		[SerializeField]
		private float _minTimeBetweenEachMove = 3f;

		// Token: 0x04000C44 RID: 3140
		[SerializeField]
		private float _maxTimeBetweenEachMove = 5f;

		// Token: 0x04000C45 RID: 3141
		[SerializeField]
		private float _minWanderRadius;

		// Token: 0x04000C46 RID: 3142
		[SerializeField]
		private float _maxWanderRadius = 5f;

		// Token: 0x04000C47 RID: 3143
		[SerializeField]
		private float _wanderTime = 1f;

		// Token: 0x04000C48 RID: 3144
		[SerializeField]
		private bool _interruptOnTarget = true;

		// Token: 0x04000C49 RID: 3145
		[SerializeField]
		private bool _wanderAroundTarget;

		// Token: 0x04000C4A RID: 3146
		private EnemyController _enemyController;

		// Token: 0x04000C4B RID: 3147
		private float _timeToWait;

		// Token: 0x04000C4C RID: 3148
		private Vector3 _latestDestination;

		// Token: 0x04000C4D RID: 3149
		private Vector3 _startingPosition;

		// Token: 0x04000C4E RID: 3150
		private float _behaviorStartTime;

		// Token: 0x04000C4F RID: 3151
		private bool _timedOut;
	}
}
