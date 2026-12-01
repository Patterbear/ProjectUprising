using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector2
{
	// Token: 0x020001D9 RID: 473
	[TaskDescription("Returns the distance between two Vector2s.")]
	[TaskCategory("Basic/Vector2")]
	public class Distance : Action
	{
		// Token: 0x060007FA RID: 2042 RVA: 0x000186B8 File Offset: 0x000168B8
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector2.Distance(this.firstVector2.Value, this.secondVector2.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x000186E4 File Offset: 0x000168E4
		public override void OnReset()
		{
			this.firstVector2 = (this.secondVector2 = Vector2.zero);
			this.storeResult = 0f;
		}

		// Token: 0x0400066A RID: 1642
		[Tooltip("The first Vector2")]
		public SharedVector2 firstVector2;

		// Token: 0x0400066B RID: 1643
		[Tooltip("The second Vector2")]
		public SharedVector2 secondVector2;

		// Token: 0x0400066C RID: 1644
		[Tooltip("The distance")]
		[RequiredField]
		public SharedFloat storeResult;
	}
}
