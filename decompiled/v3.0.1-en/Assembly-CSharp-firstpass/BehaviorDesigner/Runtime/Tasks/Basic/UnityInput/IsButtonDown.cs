using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityInput
{
	// Token: 0x020000D3 RID: 211
	[TaskDescription("Returns success when the specified button is pressed.")]
	[TaskCategory("Basic/Input")]
	public class IsButtonDown : Conditional
	{
		// Token: 0x06000464 RID: 1124 RVA: 0x0000F15C File Offset: 0x0000D35C
		public override TaskStatus OnUpdate()
		{
			return (!Input.GetButtonDown(this.buttonName.Value)) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x0000F17C File Offset: 0x0000D37C
		public override void OnReset()
		{
			this.buttonName = "Fire1";
		}

		// Token: 0x040002EC RID: 748
		[Tooltip("The name of the button")]
		public SharedString buttonName;
	}
}
