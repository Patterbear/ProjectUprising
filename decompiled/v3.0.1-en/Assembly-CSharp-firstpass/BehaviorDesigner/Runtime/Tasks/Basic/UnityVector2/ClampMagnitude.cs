using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector2
{
	// Token: 0x020001D8 RID: 472
	[TaskDescription("Clamps the magnitude of the Vector2.")]
	[TaskCategory("Basic/Vector2")]
	public class ClampMagnitude : Action
	{
		// Token: 0x060007F7 RID: 2039 RVA: 0x0001864C File Offset: 0x0001684C
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector2.ClampMagnitude(this.vector2Variable.Value, this.maxLength.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x00018678 File Offset: 0x00016878
		public override void OnReset()
		{
			this.vector2Variable = (this.storeResult = Vector2.zero);
			this.maxLength = 0f;
		}

		// Token: 0x04000667 RID: 1639
		[Tooltip("The Vector2 to clamp the magnitude of")]
		public SharedVector2 vector2Variable;

		// Token: 0x04000668 RID: 1640
		[Tooltip("The max length of the magnitude")]
		public SharedFloat maxLength;

		// Token: 0x04000669 RID: 1641
		[Tooltip("The clamp magnitude resut")]
		[RequiredField]
		public SharedVector2 storeResult;
	}
}
