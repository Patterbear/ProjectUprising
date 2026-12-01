using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityInput
{
	// Token: 0x020000CF RID: 207
	[TaskCategory("Basic/Input")]
	[TaskDescription("Stores the state of the specified button.")]
	public class GetButton : Action
	{
		// Token: 0x06000458 RID: 1112 RVA: 0x0000F060 File Offset: 0x0000D260
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Input.GetButton(this.buttonName.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x0000F080 File Offset: 0x0000D280
		public override void OnReset()
		{
			this.buttonName = "Fire1";
			this.storeResult = false;
		}

		// Token: 0x040002E5 RID: 741
		[Tooltip("The name of the button")]
		public SharedString buttonName;

		// Token: 0x040002E6 RID: 742
		[RequiredField]
		[Tooltip("The stored result")]
		public SharedBool storeResult;
	}
}
