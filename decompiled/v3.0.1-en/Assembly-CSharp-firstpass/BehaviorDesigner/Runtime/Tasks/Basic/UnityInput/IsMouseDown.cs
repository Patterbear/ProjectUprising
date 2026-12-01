using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityInput
{
	// Token: 0x020000D7 RID: 215
	[TaskDescription("Returns success when the specified mouse button is pressed.")]
	[TaskCategory("Basic/Input")]
	public class IsMouseDown : Conditional
	{
		// Token: 0x06000470 RID: 1136 RVA: 0x0000F234 File Offset: 0x0000D434
		public override TaskStatus OnUpdate()
		{
			return (!Input.GetMouseButtonDown(this.buttonIndex.Value)) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x0000F254 File Offset: 0x0000D454
		public override void OnReset()
		{
			this.buttonIndex = 0;
		}

		// Token: 0x040002F0 RID: 752
		[Tooltip("The button index")]
		public SharedInt buttonIndex;
	}
}
