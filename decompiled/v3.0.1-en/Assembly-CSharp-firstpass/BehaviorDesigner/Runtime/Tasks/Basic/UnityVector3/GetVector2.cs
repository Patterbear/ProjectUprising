using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector3
{
	// Token: 0x020001F2 RID: 498
	[TaskCategory("Basic/Vector3")]
	[TaskDescription("Stores the Vector2 value of the Vector3.")]
	public class GetVector2 : Action
	{
		// Token: 0x06000842 RID: 2114 RVA: 0x0001906C File Offset: 0x0001726C
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.vector3Variable.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x0001908C File Offset: 0x0001728C
		public override void OnReset()
		{
			this.vector3Variable = Vector3.zero;
			this.storeResult = Vector2.zero;
		}

		// Token: 0x040006A8 RID: 1704
		[Tooltip("The Vector3 to get the Vector2 value of")]
		public SharedVector3 vector3Variable;

		// Token: 0x040006A9 RID: 1705
		[RequiredField]
		[Tooltip("The Vector2 value")]
		public SharedVector2 storeResult;
	}
}
