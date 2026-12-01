using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector2
{
	// Token: 0x020001DB RID: 475
	[TaskDescription("Stores the magnitude of the Vector2.")]
	[TaskCategory("Basic/Vector2")]
	public class GetMagnitude : Action
	{
		// Token: 0x06000800 RID: 2048 RVA: 0x00018790 File Offset: 0x00016990
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.vector2Variable.Value.magnitude;
			return TaskStatus.Success;
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x000187BC File Offset: 0x000169BC
		public override void OnReset()
		{
			this.vector2Variable = Vector2.zero;
			this.storeResult = 0f;
		}

		// Token: 0x04000670 RID: 1648
		[Tooltip("The Vector2 to get the magnitude of")]
		public SharedVector2 vector2Variable;

		// Token: 0x04000671 RID: 1649
		[RequiredField]
		[Tooltip("The magnitude of the vector")]
		public SharedFloat storeResult;
	}
}
