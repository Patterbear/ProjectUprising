using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector2
{
	// Token: 0x020001DD RID: 477
	[TaskDescription("Stores the square magnitude of the Vector2.")]
	[TaskCategory("Basic/Vector2")]
	public class GetSqrMagnitude : Action
	{
		// Token: 0x06000806 RID: 2054 RVA: 0x00018824 File Offset: 0x00016A24
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.vector2Variable.Value.sqrMagnitude;
			return TaskStatus.Success;
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x00018850 File Offset: 0x00016A50
		public override void OnReset()
		{
			this.vector2Variable = Vector2.zero;
			this.storeResult = 0f;
		}

		// Token: 0x04000673 RID: 1651
		[Tooltip("The Vector2 to get the square magnitude of")]
		public SharedVector2 vector2Variable;

		// Token: 0x04000674 RID: 1652
		[RequiredField]
		[Tooltip("The square magnitude of the vector")]
		public SharedFloat storeResult;
	}
}
