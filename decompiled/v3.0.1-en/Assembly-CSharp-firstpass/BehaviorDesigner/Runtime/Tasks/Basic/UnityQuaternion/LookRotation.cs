using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityQuaternion
{
	// Token: 0x02000140 RID: 320
	[TaskDescription("Stores the quaternion of a forward vector.")]
	[TaskCategory("Basic/Quaternion")]
	public class LookRotation : Action
	{
		// Token: 0x060005C9 RID: 1481 RVA: 0x00012D74 File Offset: 0x00010F74
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Quaternion.LookRotation(this.forwardVector.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00012D94 File Offset: 0x00010F94
		public override void OnReset()
		{
			this.forwardVector = Vector3.zero;
			this.storeResult = Quaternion.identity;
		}

		// Token: 0x0400045F RID: 1119
		[Tooltip("The forward vector")]
		public SharedVector3 forwardVector;

		// Token: 0x04000460 RID: 1120
		[Tooltip("The second Vector3")]
		public SharedVector3 secondVector3;

		// Token: 0x04000461 RID: 1121
		[RequiredField]
		[Tooltip("The stored quaternion")]
		public SharedQuaternion storeResult;
	}
}
