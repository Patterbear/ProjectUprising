using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityInput
{
	// Token: 0x020000D6 RID: 214
	[TaskCategory("Basic/Input")]
	[TaskDescription("Returns success when the specified key is released.")]
	public class IsKeyUp : Conditional
	{
		// Token: 0x0600046D RID: 1133 RVA: 0x0000F204 File Offset: 0x0000D404
		public override TaskStatus OnUpdate()
		{
			return (!Input.GetKeyUp(this.key)) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x0000F220 File Offset: 0x0000D420
		public override void OnReset()
		{
			this.key = KeyCode.None;
		}

		// Token: 0x040002EF RID: 751
		[Tooltip("The key to test")]
		public KeyCode key;
	}
}
