using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector2
{
	// Token: 0x020001E2 RID: 482
	[TaskDescription("Move from the current position to the target position.")]
	[TaskCategory("Basic/Vector2")]
	public class MoveTowards : Action
	{
		// Token: 0x06000815 RID: 2069 RVA: 0x00018A24 File Offset: 0x00016C24
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector2.MoveTowards(this.currentPosition.Value, this.targetPosition.Value, this.speed.Value * Time.deltaTime);
			return TaskStatus.Success;
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x00018A6C File Offset: 0x00016C6C
		public override void OnReset()
		{
			this.currentPosition = (this.targetPosition = (this.storeResult = Vector2.zero));
			this.speed = 0f;
		}

		// Token: 0x0400067F RID: 1663
		[Tooltip("The current position")]
		public SharedVector2 currentPosition;

		// Token: 0x04000680 RID: 1664
		[Tooltip("The target position")]
		public SharedVector2 targetPosition;

		// Token: 0x04000681 RID: 1665
		[Tooltip("The movement speed")]
		public SharedFloat speed;

		// Token: 0x04000682 RID: 1666
		[Tooltip("The move resut")]
		[RequiredField]
		public SharedVector2 storeResult;
	}
}
