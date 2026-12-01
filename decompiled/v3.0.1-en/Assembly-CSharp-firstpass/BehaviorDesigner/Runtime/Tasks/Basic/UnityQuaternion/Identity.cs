using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityQuaternion
{
	// Token: 0x0200013D RID: 317
	[TaskCategory("Basic/Quaternion")]
	[TaskDescription("Stores the quaternion identity.")]
	public class Identity : Action
	{
		// Token: 0x060005C0 RID: 1472 RVA: 0x00012C6C File Offset: 0x00010E6C
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Quaternion.identity;
			return TaskStatus.Success;
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x00012C80 File Offset: 0x00010E80
		public override void OnReset()
		{
			this.storeResult = Quaternion.identity;
		}

		// Token: 0x04000458 RID: 1112
		[Tooltip("The identity")]
		[RequiredField]
		public SharedQuaternion storeResult;
	}
}
