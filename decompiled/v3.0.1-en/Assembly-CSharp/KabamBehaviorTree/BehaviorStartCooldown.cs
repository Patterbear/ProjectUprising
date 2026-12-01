using System;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001AB RID: 427
	public class BehaviorStartCooldown : BehaviorDesigner.Runtime.Tasks.Action
	{
		// Token: 0x06000F73 RID: 3955 RVA: 0x000813F0 File Offset: 0x0007F5F0
		public override TaskStatus OnUpdate()
		{
			this._sharedTimeOfLastSuccess.Value = Time.time - UnityEngine.Random.Range(this._cooldownStartMinRange, this._cooldownStartMaxRange);
			return TaskStatus.Success;
		}

		// Token: 0x04000C3B RID: 3131
		[SerializeField]
		private float _cooldownStartMinRange;

		// Token: 0x04000C3C RID: 3132
		[SerializeField]
		private float _cooldownStartMaxRange;

		// Token: 0x04000C3D RID: 3133
		[SerializeField]
		private SharedFloat _sharedTimeOfLastSuccess;
	}
}
