using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector3
{
	// Token: 0x020001EB RID: 491
	[TaskCategory("Basic/Vector3")]
	[TaskDescription("Returns the distance between two Vector3s.")]
	public class Distance : Action
	{
		// Token: 0x0600082D RID: 2093 RVA: 0x00018E3C File Offset: 0x0001703C
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector3.Distance(this.firstVector3.Value, this.secondVector3.Value);
			return TaskStatus.Success;
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x00018E68 File Offset: 0x00017068
		public override void OnReset()
		{
			this.firstVector3 = (this.secondVector3 = Vector3.zero);
			this.storeResult = 0f;
		}

		// Token: 0x0400069B RID: 1691
		[Tooltip("The first Vector3")]
		public SharedVector3 firstVector3;

		// Token: 0x0400069C RID: 1692
		[Tooltip("The second Vector3")]
		public SharedVector3 secondVector3;

		// Token: 0x0400069D RID: 1693
		[Tooltip("The distance")]
		[RequiredField]
		public SharedFloat storeResult;
	}
}
