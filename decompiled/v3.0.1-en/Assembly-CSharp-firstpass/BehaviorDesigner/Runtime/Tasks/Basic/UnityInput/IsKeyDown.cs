using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityInput
{
	// Token: 0x020000D5 RID: 213
	[TaskCategory("Basic/Input")]
	[TaskDescription("Returns success when the specified key is pressed.")]
	public class IsKeyDown : Conditional
	{
		// Token: 0x0600046A RID: 1130 RVA: 0x0000F1D4 File Offset: 0x0000D3D4
		public override TaskStatus OnUpdate()
		{
			return (!Input.GetKeyDown(this.key)) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0000F1F0 File Offset: 0x0000D3F0
		public override void OnReset()
		{
			this.key = KeyCode.None;
		}

		// Token: 0x040002EE RID: 750
		[Tooltip("The key to test")]
		public KeyCode key;
	}
}
