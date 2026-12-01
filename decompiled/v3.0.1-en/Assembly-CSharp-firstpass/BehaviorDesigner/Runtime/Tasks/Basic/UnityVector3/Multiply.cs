using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector3
{
	// Token: 0x020001F6 RID: 502
	[TaskDescription("Multiply the Vector3 by a float.")]
	[TaskCategory("Basic/Vector3")]
	public class Multiply : Action
	{
		// Token: 0x0600084E RID: 2126 RVA: 0x0001928C File Offset: 0x0001748C
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.vector3Variable.Value * this.multiplyBy.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x000192B8 File Offset: 0x000174B8
		public override void OnReset()
		{
			this.vector3Variable = (this.storeResult = Vector3.zero);
			this.multiplyBy = 0f;
		}

		// Token: 0x040006B6 RID: 1718
		[Tooltip("The Vector3 to multiply of")]
		public SharedVector3 vector3Variable;

		// Token: 0x040006B7 RID: 1719
		[Tooltip("The value to multiply the Vector3 of")]
		public SharedFloat multiplyBy;

		// Token: 0x040006B8 RID: 1720
		[Tooltip("The multiplication resut")]
		[RequiredField]
		public SharedVector3 storeResult;
	}
}
