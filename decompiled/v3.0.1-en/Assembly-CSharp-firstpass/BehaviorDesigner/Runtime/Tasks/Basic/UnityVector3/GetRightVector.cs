using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector3
{
	// Token: 0x020001EF RID: 495
	[TaskDescription("Stores the right vector value.")]
	[TaskCategory("Basic/Vector3")]
	public class GetRightVector : Action
	{
		// Token: 0x06000839 RID: 2105 RVA: 0x00018FA8 File Offset: 0x000171A8
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector3.right;
			return TaskStatus.Success;
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x00018FBC File Offset: 0x000171BC
		public override void OnReset()
		{
			this.storeResult = Vector3.zero;
		}

		// Token: 0x040006A4 RID: 1700
		[Tooltip("The stored result")]
		[RequiredField]
		public SharedVector3 storeResult;
	}
}
