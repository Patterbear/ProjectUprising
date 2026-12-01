using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector3
{
	// Token: 0x020001ED RID: 493
	[TaskCategory("Basic/Vector3")]
	[TaskDescription("Stores the forward vector value.")]
	public class GetForwardVector : Action
	{
		// Token: 0x06000833 RID: 2099 RVA: 0x00018F14 File Offset: 0x00017114
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector3.forward;
			return TaskStatus.Success;
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x00018F28 File Offset: 0x00017128
		public override void OnReset()
		{
			this.storeResult = Vector3.zero;
		}

		// Token: 0x040006A1 RID: 1697
		[RequiredField]
		[Tooltip("The stored result")]
		public SharedVector3 storeResult;
	}
}
