using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.Math
{
	// Token: 0x020000FF RID: 255
	[TaskDescription("Lerp the float by an amount.")]
	[TaskCategory("Basic/Math")]
	public class Lerp : Action
	{
		// Token: 0x060004EB RID: 1259 RVA: 0x000107E4 File Offset: 0x0000E9E4
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Mathf.Lerp(this.fromValue.Value, this.toValue.Value, this.lerpAmount.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00010824 File Offset: 0x0000EA24
		public override void OnReset()
		{
			this.fromValue = (this.toValue = (this.lerpAmount = (this.storeResult = 0f)));
		}

		// Token: 0x0400037E RID: 894
		[Tooltip("The from value")]
		public SharedFloat fromValue;

		// Token: 0x0400037F RID: 895
		[Tooltip("The to value")]
		public SharedFloat toValue;

		// Token: 0x04000380 RID: 896
		[Tooltip("The amount to lerp")]
		public SharedFloat lerpAmount;

		// Token: 0x04000381 RID: 897
		[Tooltip("The lerp resut")]
		[RequiredField]
		public SharedFloat storeResult;
	}
}
