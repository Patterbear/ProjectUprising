using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityDebug
{
	// Token: 0x020000BC RID: 188
	[TaskDescription("Draws a debug ray")]
	[TaskCategory("Basic/Debug")]
	public class DrawRay : Action
	{
		// Token: 0x0600041F RID: 1055 RVA: 0x0000E95C File Offset: 0x0000CB5C
		public override TaskStatus OnUpdate()
		{
			Debug.DrawRay(this.start.Value, this.direction.Value, this.color.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x0000E990 File Offset: 0x0000CB90
		public override void OnReset()
		{
			this.start = Vector3.zero;
			this.direction = Vector3.zero;
			this.color = Color.white;
		}

		// Token: 0x040002BD RID: 701
		[Tooltip("The position")]
		public SharedVector3 start;

		// Token: 0x040002BE RID: 702
		[Tooltip("The direction")]
		public SharedVector3 direction;

		// Token: 0x040002BF RID: 703
		[Tooltip("The color")]
		public SharedColor color = Color.white;
	}
}
