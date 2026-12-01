using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector2
{
	// Token: 0x020001DF RID: 479
	[TaskDescription("Stores the Vector3 value of the Vector2.")]
	[TaskCategory("Basic/Vector2")]
	public class GetVector3 : Action
	{
		// Token: 0x0600080C RID: 2060 RVA: 0x000188B8 File Offset: 0x00016AB8
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.vector3Variable.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x000188D8 File Offset: 0x00016AD8
		public override void OnReset()
		{
			this.vector3Variable = Vector2.zero;
			this.storeResult = Vector3.zero;
		}

		// Token: 0x04000676 RID: 1654
		[Tooltip("The Vector2 to get the Vector3 value of")]
		public SharedVector2 vector3Variable;

		// Token: 0x04000677 RID: 1655
		[Tooltip("The Vector3 value")]
		[RequiredField]
		public SharedVector3 storeResult;
	}
}
