using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityInput
{
	// Token: 0x020000D8 RID: 216
	[TaskCategory("Basic/Input")]
	[TaskDescription("Returns success when the specified mouse button is pressed.")]
	public class IsMouseUp : Conditional
	{
		// Token: 0x06000473 RID: 1139 RVA: 0x0000F26C File Offset: 0x0000D46C
		public override TaskStatus OnUpdate()
		{
			return (!Input.GetMouseButtonUp(this.buttonIndex.Value)) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x0000F28C File Offset: 0x0000D48C
		public override void OnReset()
		{
			this.buttonIndex = 0;
		}

		// Token: 0x040002F1 RID: 753
		[Tooltip("The button index")]
		public SharedInt buttonIndex;
	}
}
