using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityInput
{
	// Token: 0x020000D4 RID: 212
	[TaskCategory("Basic/Input")]
	[TaskDescription("Returns success when the specified button is released.")]
	public class IsButtonUp : Conditional
	{
		// Token: 0x06000467 RID: 1127 RVA: 0x0000F198 File Offset: 0x0000D398
		public override TaskStatus OnUpdate()
		{
			return (!Input.GetButtonUp(this.buttonName.Value)) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x0000F1B8 File Offset: 0x0000D3B8
		public override void OnReset()
		{
			this.buttonName = "Fire1";
		}

		// Token: 0x040002ED RID: 749
		[Tooltip("The name of the button")]
		public SharedString buttonName;
	}
}
