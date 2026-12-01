using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector2
{
	// Token: 0x020001DA RID: 474
	[TaskDescription("Stores the dot product of two Vector2 values.")]
	[TaskCategory("Basic/Vector2")]
	public class Dot : Action
	{
		// Token: 0x060007FD RID: 2045 RVA: 0x00018724 File Offset: 0x00016924
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector2.Dot(this.leftHandSide.Value, this.rightHandSide.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x00018750 File Offset: 0x00016950
		public override void OnReset()
		{
			this.leftHandSide = (this.rightHandSide = Vector2.zero);
			this.storeResult = 0f;
		}

		// Token: 0x0400066D RID: 1645
		[Tooltip("The left hand side of the dot product")]
		public SharedVector2 leftHandSide;

		// Token: 0x0400066E RID: 1646
		[Tooltip("The right hand side of the dot product")]
		public SharedVector2 rightHandSide;

		// Token: 0x0400066F RID: 1647
		[Tooltip("The dot product result")]
		[RequiredField]
		public SharedFloat storeResult;
	}
}
