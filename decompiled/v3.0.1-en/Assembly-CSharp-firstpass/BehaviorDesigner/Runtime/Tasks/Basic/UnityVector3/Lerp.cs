using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector3
{
	// Token: 0x020001F4 RID: 500
	[TaskDescription("Lerp the Vector3 by an amount.")]
	[TaskCategory("Basic/Vector3")]
	public class Lerp : Action
	{
		// Token: 0x06000848 RID: 2120 RVA: 0x00019174 File Offset: 0x00017374
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector3.Lerp(this.fromVector3.Value, this.toVector3.Value, this.lerpAmount.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x000191B4 File Offset: 0x000173B4
		public override void OnReset()
		{
			this.fromVector3 = (this.toVector3 = (this.storeResult = Vector3.zero));
			this.lerpAmount = 0f;
		}

		// Token: 0x040006AE RID: 1710
		[Tooltip("The from value")]
		public SharedVector3 fromVector3;

		// Token: 0x040006AF RID: 1711
		[Tooltip("The to value")]
		public SharedVector3 toVector3;

		// Token: 0x040006B0 RID: 1712
		[Tooltip("The amount to lerp")]
		public SharedFloat lerpAmount;

		// Token: 0x040006B1 RID: 1713
		[Tooltip("The lerp resut")]
		[RequiredField]
		public SharedVector3 storeResult;
	}
}
