using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityDebug
{
	// Token: 0x020000BB RID: 187
	[TaskCategory("Basic/Debug")]
	[TaskDescription("Draws a debug line")]
	public class DrawLine : Action
	{
		// Token: 0x0600041C RID: 1052 RVA: 0x0000E8D0 File Offset: 0x0000CAD0
		public override TaskStatus OnUpdate()
		{
			Debug.DrawLine(this.start.Value, this.end.Value, this.color.Value);
			return TaskStatus.Success;
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x0000E904 File Offset: 0x0000CB04
		public override void OnReset()
		{
			this.start = Vector3.zero;
			this.end = Vector3.zero;
			this.color = Color.white;
		}

		// Token: 0x040002BA RID: 698
		[Tooltip("The start position")]
		public SharedVector3 start;

		// Token: 0x040002BB RID: 699
		[Tooltip("The end position")]
		public SharedVector3 end;

		// Token: 0x040002BC RID: 700
		[Tooltip("The color")]
		public SharedColor color = Color.white;
	}
}
