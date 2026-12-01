using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityInput
{
	// Token: 0x020000CC RID: 204
	[TaskDescription("Stores the acceleration value.")]
	[TaskCategory("Basic/Input")]
	public class GetAcceleration : Action
	{
		// Token: 0x0600044F RID: 1103 RVA: 0x0000EF08 File Offset: 0x0000D108
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Input.acceleration;
			return TaskStatus.Success;
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x0000EF1C File Offset: 0x0000D11C
		public override void OnReset()
		{
			this.storeResult = Vector3.zero;
		}

		// Token: 0x040002DE RID: 734
		[RequiredField]
		[Tooltip("The stored result")]
		public SharedVector3 storeResult;
	}
}
