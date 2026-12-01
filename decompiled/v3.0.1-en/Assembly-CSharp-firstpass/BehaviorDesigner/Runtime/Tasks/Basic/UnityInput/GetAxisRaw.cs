using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityInput
{
	// Token: 0x020000CE RID: 206
	[TaskCategory("Basic/Input")]
	[TaskDescription("Stores the raw value of the specified axis and stores it in a float.")]
	public class GetAxisRaw : Action
	{
		// Token: 0x06000455 RID: 1109 RVA: 0x0000EFCC File Offset: 0x0000D1CC
		public override TaskStatus OnUpdate()
		{
			float num = Input.GetAxisRaw(this.axisName.Value);
			if (!this.multiplier.IsNone)
			{
				num *= this.multiplier.Value;
			}
			this.storeResult.Value = num;
			return TaskStatus.Success;
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x0000F018 File Offset: 0x0000D218
		public override void OnReset()
		{
			this.axisName = string.Empty;
			this.multiplier = 1f;
			this.storeResult = 0f;
		}

		// Token: 0x040002E2 RID: 738
		[Tooltip("The name of the axis")]
		public SharedString axisName;

		// Token: 0x040002E3 RID: 739
		[Tooltip("Axis values are in the range -1 to 1. Use the multiplier to set a larger range")]
		public SharedFloat multiplier;

		// Token: 0x040002E4 RID: 740
		[Tooltip("The stored result")]
		[RequiredField]
		public SharedFloat storeResult;
	}
}
