using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector2
{
	// Token: 0x020001DC RID: 476
	[TaskDescription("Stores the right vector value.")]
	[TaskCategory("Basic/Vector2")]
	public class GetRightVector : Action
	{
		// Token: 0x06000803 RID: 2051 RVA: 0x000187F4 File Offset: 0x000169F4
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector2.right;
			return TaskStatus.Success;
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x00018808 File Offset: 0x00016A08
		public override void OnReset()
		{
			this.storeResult = Vector2.zero;
		}

		// Token: 0x04000672 RID: 1650
		[Tooltip("The stored result")]
		[RequiredField]
		public SharedVector2 storeResult;
	}
}
