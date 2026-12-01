using System;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001AA RID: 426
	public class BehaviorAdjustMoveToDistance : BehaviorDesigner.Runtime.Tasks.Action
	{
		// Token: 0x06000F6F RID: 3951 RVA: 0x0008131C File Offset: 0x0007F51C
		public override void OnAwake()
		{
			base.OnAwake();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
		}

		// Token: 0x06000F70 RID: 3952 RVA: 0x00081338 File Offset: 0x0007F538
		public override void OnStart()
		{
			base.OnStart();
			float d = UnityEngine.Random.Range(this._shortenAmountMinRange, this._shortenAmountMaxRange);
			if (this._sharedTargetPos != null && this._sharedTargetPos.Value != null)
			{
				Vector3 a = this._sharedTargetPos.Value.Value - this._enemyController.transform.position;
				a -= a.normalized * d;
				this._sharedTargetPos.Value = new Vector3?(a + this._enemyController.transform.position);
			}
		}

		// Token: 0x06000F71 RID: 3953 RVA: 0x000813E4 File Offset: 0x0007F5E4
		public override TaskStatus OnUpdate()
		{
			return TaskStatus.Success;
		}

		// Token: 0x04000C37 RID: 3127
		[SerializeField]
		private float _shortenAmountMinRange;

		// Token: 0x04000C38 RID: 3128
		[SerializeField]
		private float _shortenAmountMaxRange;

		// Token: 0x04000C39 RID: 3129
		[SerializeField]
		private SharedNullableVector3 _sharedTargetPos;

		// Token: 0x04000C3A RID: 3130
		[SerializeField]
		private EnemyController _enemyController;
	}
}
