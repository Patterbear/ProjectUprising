using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector2
{
	// Token: 0x020001E1 RID: 481
	[TaskCategory("Basic/Vector2")]
	[TaskDescription("Lerp the Vector2 by an amount.")]
	public class Lerp : Action
	{
		// Token: 0x06000812 RID: 2066 RVA: 0x0001899C File Offset: 0x00016B9C
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector2.Lerp(this.fromVector2.Value, this.toVector2.Value, this.lerpAmount.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x000189DC File Offset: 0x00016BDC
		public override void OnReset()
		{
			this.fromVector2 = (this.toVector2 = (this.storeResult = Vector2.zero));
			this.lerpAmount = 0f;
		}

		// Token: 0x0400067B RID: 1659
		[Tooltip("The from value")]
		public SharedVector2 fromVector2;

		// Token: 0x0400067C RID: 1660
		[Tooltip("The to value")]
		public SharedVector2 toVector2;

		// Token: 0x0400067D RID: 1661
		[Tooltip("The amount to lerp")]
		public SharedFloat lerpAmount;

		// Token: 0x0400067E RID: 1662
		[Tooltip("The lerp resut")]
		[RequiredField]
		public SharedVector2 storeResult;
	}
}
