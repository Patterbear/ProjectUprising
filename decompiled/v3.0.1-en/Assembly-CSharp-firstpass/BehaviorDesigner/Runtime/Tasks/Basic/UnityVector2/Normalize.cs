using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector2
{
	// Token: 0x020001E4 RID: 484
	[TaskDescription("Normalize the Vector2.")]
	[TaskCategory("Basic/Vector2")]
	public class Normalize : Action
	{
		// Token: 0x0600081B RID: 2075 RVA: 0x00018B20 File Offset: 0x00016D20
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.vector2Variable.Value.normalized;
			return TaskStatus.Success;
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x00018B4C File Offset: 0x00016D4C
		public override void OnReset()
		{
			this.vector2Variable = (this.storeResult = Vector2.zero);
		}

		// Token: 0x04000686 RID: 1670
		[Tooltip("The Vector2 to normalize")]
		public SharedVector2 vector2Variable;

		// Token: 0x04000687 RID: 1671
		[Tooltip("The normalized resut")]
		[RequiredField]
		public SharedVector2 storeResult;
	}
}
