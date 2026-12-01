using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector3
{
	// Token: 0x020001F1 RID: 497
	[TaskCategory("Basic/Vector3")]
	[TaskDescription("Stores the up vector value.")]
	public class GetUpVector : Action
	{
		// Token: 0x0600083F RID: 2111 RVA: 0x0001903C File Offset: 0x0001723C
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector3.up;
			return TaskStatus.Success;
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x00019050 File Offset: 0x00017250
		public override void OnReset()
		{
			this.storeResult = Vector3.zero;
		}

		// Token: 0x040006A7 RID: 1703
		[Tooltip("The stored result")]
		[RequiredField]
		public SharedVector3 storeResult;
	}
}
