using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector3
{
	// Token: 0x020001F5 RID: 501
	[TaskCategory("Basic/Vector3")]
	[TaskDescription("Move from the current position to the target position.")]
	public class MoveTowards : Action
	{
		// Token: 0x0600084B RID: 2123 RVA: 0x000191FC File Offset: 0x000173FC
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector3.MoveTowards(this.currentPosition.Value, this.targetPosition.Value, this.speed.Value * Time.deltaTime);
			return TaskStatus.Success;
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x00019244 File Offset: 0x00017444
		public override void OnReset()
		{
			this.currentPosition = (this.targetPosition = (this.storeResult = Vector3.zero));
			this.speed = 0f;
		}

		// Token: 0x040006B2 RID: 1714
		[Tooltip("The current position")]
		public SharedVector3 currentPosition;

		// Token: 0x040006B3 RID: 1715
		[Tooltip("The target position")]
		public SharedVector3 targetPosition;

		// Token: 0x040006B4 RID: 1716
		[Tooltip("The movement speed")]
		public SharedFloat speed;

		// Token: 0x040006B5 RID: 1717
		[Tooltip("The move resut")]
		[RequiredField]
		public SharedVector3 storeResult;
	}
}
