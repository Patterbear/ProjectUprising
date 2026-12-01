using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityInput
{
	// Token: 0x020000D0 RID: 208
	[TaskCategory("Basic/Input")]
	[TaskDescription("Stores the pressed state of the specified key.")]
	public class GetKey : Action
	{
		// Token: 0x0600045B RID: 1115 RVA: 0x0000F0A8 File Offset: 0x0000D2A8
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Input.GetKey(this.key);
			return TaskStatus.Success;
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x0000F0C4 File Offset: 0x0000D2C4
		public override void OnReset()
		{
			this.key = KeyCode.None;
			this.storeResult = false;
		}

		// Token: 0x040002E7 RID: 743
		[Tooltip("The key to test.")]
		public KeyCode key;

		// Token: 0x040002E8 RID: 744
		[Tooltip("The stored result")]
		[RequiredField]
		public SharedBool storeResult;
	}
}
