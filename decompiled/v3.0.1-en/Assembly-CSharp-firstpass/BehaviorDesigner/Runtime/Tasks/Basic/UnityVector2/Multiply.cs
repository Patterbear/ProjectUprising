using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector2
{
	// Token: 0x020001E3 RID: 483
	[TaskCategory("Basic/Vector2")]
	[TaskDescription("Multiply the Vector2 by a float.")]
	public class Multiply : Action
	{
		// Token: 0x06000818 RID: 2072 RVA: 0x00018AB4 File Offset: 0x00016CB4
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.vector2Variable.Value * this.multiplyBy.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x00018AE0 File Offset: 0x00016CE0
		public override void OnReset()
		{
			this.vector2Variable = (this.storeResult = Vector2.zero);
			this.multiplyBy = 0f;
		}

		// Token: 0x04000683 RID: 1667
		[Tooltip("The Vector2 to multiply of")]
		public SharedVector2 vector2Variable;

		// Token: 0x04000684 RID: 1668
		[Tooltip("The value to multiply the Vector2 of")]
		public SharedFloat multiplyBy;

		// Token: 0x04000685 RID: 1669
		[RequiredField]
		[Tooltip("The multiplication resut")]
		public SharedVector2 storeResult;
	}
}
