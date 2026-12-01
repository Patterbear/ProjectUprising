using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector2
{
	// Token: 0x020001DE RID: 478
	[TaskCategory("Basic/Vector2")]
	[TaskDescription("Stores the up vector value.")]
	public class GetUpVector : Action
	{
		// Token: 0x06000809 RID: 2057 RVA: 0x00018888 File Offset: 0x00016A88
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector2.up;
			return TaskStatus.Success;
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x0001889C File Offset: 0x00016A9C
		public override void OnReset()
		{
			this.storeResult = Vector2.zero;
		}

		// Token: 0x04000675 RID: 1653
		[Tooltip("The stored result")]
		[RequiredField]
		public SharedVector2 storeResult;
	}
}
