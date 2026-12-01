using System;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001C0 RID: 448
	public class ConditionIsOffCooldown : Conditional
	{
		// Token: 0x06000FBB RID: 4027 RVA: 0x00082558 File Offset: 0x00080758
		public override TaskStatus OnUpdate()
		{
			if (Time.time - this._sharedTimeOfLastSuccess.Value > this._behaviorCooldown)
			{
				return TaskStatus.Success;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x04000C79 RID: 3193
		[SerializeField]
		private float _behaviorCooldown = 5f;

		// Token: 0x04000C7A RID: 3194
		[SerializeField]
		private SharedFloat _sharedTimeOfLastSuccess;
	}
}
