using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityInput
{
	// Token: 0x020000D1 RID: 209
	[TaskCategory("Basic/Input")]
	[TaskDescription("Stores the state of the specified mouse button.")]
	public class GetMouseButton : Action
	{
		// Token: 0x0600045E RID: 1118 RVA: 0x0000F0E4 File Offset: 0x0000D2E4
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Input.GetMouseButton(this.buttonIndex.Value);
			return TaskStatus.Success;
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x0000F104 File Offset: 0x0000D304
		public override void OnReset()
		{
			this.buttonIndex = 0;
			this.storeResult = false;
		}

		// Token: 0x040002E9 RID: 745
		[Tooltip("The index of the button")]
		public SharedInt buttonIndex;

		// Token: 0x040002EA RID: 746
		[RequiredField]
		[Tooltip("The stored result")]
		public SharedBool storeResult;
	}
}
