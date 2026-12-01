using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.Math
{
	// Token: 0x02000100 RID: 256
	[TaskDescription("Lerp the angle by an amount.")]
	[TaskCategory("Basic/Math")]
	public class LerpAngle : Action
	{
		// Token: 0x060004EE RID: 1262 RVA: 0x00010864 File Offset: 0x0000EA64
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Mathf.LerpAngle(this.fromValue.Value, this.toValue.Value, this.lerpAmount.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x000108A4 File Offset: 0x0000EAA4
		public override void OnReset()
		{
			this.fromValue = (this.toValue = (this.lerpAmount = (this.storeResult = 0f)));
		}

		// Token: 0x04000382 RID: 898
		[Tooltip("The from value")]
		public SharedFloat fromValue;

		// Token: 0x04000383 RID: 899
		[Tooltip("The to value")]
		public SharedFloat toValue;

		// Token: 0x04000384 RID: 900
		[Tooltip("The amount to lerp")]
		public SharedFloat lerpAmount;

		// Token: 0x04000385 RID: 901
		[RequiredField]
		[Tooltip("The lerp resut")]
		public SharedFloat storeResult;
	}
}
