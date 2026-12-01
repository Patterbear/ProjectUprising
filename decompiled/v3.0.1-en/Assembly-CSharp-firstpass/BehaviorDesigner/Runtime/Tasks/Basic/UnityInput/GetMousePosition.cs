using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityInput
{
	// Token: 0x020000D2 RID: 210
	[TaskCategory("Basic/Input")]
	[TaskDescription("Stores the mouse position.")]
	public class GetMousePosition : Action
	{
		// Token: 0x06000461 RID: 1121 RVA: 0x0000F128 File Offset: 0x0000D328
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Input.mousePosition;
			return TaskStatus.Success;
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x0000F140 File Offset: 0x0000D340
		public override void OnReset()
		{
			this.storeResult = Vector2.zero;
		}

		// Token: 0x040002EB RID: 747
		[RequiredField]
		[Tooltip("The stored result")]
		public SharedVector2 storeResult;
	}
}
