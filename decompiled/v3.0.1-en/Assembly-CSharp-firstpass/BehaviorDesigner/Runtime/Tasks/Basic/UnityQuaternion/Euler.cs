using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityQuaternion
{
	// Token: 0x0200013B RID: 315
	[TaskCategory("Basic/Quaternion")]
	[TaskDescription("Stores the quaternion of a euler vector.")]
	public class Euler : Action
	{
		// Token: 0x060005BA RID: 1466 RVA: 0x00012BA8 File Offset: 0x00010DA8
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Quaternion.Euler(this.eulerVector.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x00012BC8 File Offset: 0x00010DC8
		public override void OnReset()
		{
			this.eulerVector = Vector3.zero;
			this.storeResult = Quaternion.identity;
		}

		// Token: 0x04000453 RID: 1107
		[Tooltip("The euler vector")]
		public SharedVector3 eulerVector;

		// Token: 0x04000454 RID: 1108
		[RequiredField]
		[Tooltip("The stored quaternion")]
		public SharedQuaternion storeResult;
	}
}
