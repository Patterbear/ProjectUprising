using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector2
{
	// Token: 0x020001E0 RID: 480
	[TaskCategory("Basic/Vector2")]
	[TaskDescription("Stores the X and Y values of the Vector2.")]
	public class GetXY : Action
	{
		// Token: 0x0600080F RID: 2063 RVA: 0x00018910 File Offset: 0x00016B10
		public override TaskStatus OnUpdate()
		{
			this.storeX.Value = this.vector2Variable.Value.x;
			this.storeY.Value = this.vector2Variable.Value.y;
			return TaskStatus.Success;
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x0001895C File Offset: 0x00016B5C
		public override void OnReset()
		{
			this.vector2Variable = Vector2.zero;
			this.storeX = (this.storeY = 0f);
		}

		// Token: 0x04000678 RID: 1656
		[Tooltip("The Vector2 to get the values of")]
		public SharedVector2 vector2Variable;

		// Token: 0x04000679 RID: 1657
		[RequiredField]
		[Tooltip("The X value")]
		public SharedFloat storeX;

		// Token: 0x0400067A RID: 1658
		[RequiredField]
		[Tooltip("The Y value")]
		public SharedFloat storeY;
	}
}
