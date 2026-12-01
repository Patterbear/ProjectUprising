using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector3
{
	// Token: 0x020001F7 RID: 503
	[TaskCategory("Basic/Vector3")]
	[TaskDescription("Normalize the Vector3.")]
	public class Normalize : Action
	{
		// Token: 0x06000851 RID: 2129 RVA: 0x000192F8 File Offset: 0x000174F8
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector3.Normalize(this.vector3Variable.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x00019318 File Offset: 0x00017518
		public override void OnReset()
		{
			this.vector3Variable = (this.storeResult = Vector3.zero);
		}

		// Token: 0x040006B9 RID: 1721
		[Tooltip("The Vector3 to normalize")]
		public SharedVector3 vector3Variable;

		// Token: 0x040006BA RID: 1722
		[RequiredField]
		[Tooltip("The normalized resut")]
		public SharedVector3 storeResult;
	}
}
