using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityInput
{
	// Token: 0x020000CD RID: 205
	[TaskDescription("Stores the value of the specified axis and stores it in a float.")]
	[TaskCategory("Basic/Input")]
	public class GetAxis : Action
	{
		// Token: 0x06000452 RID: 1106 RVA: 0x0000EF38 File Offset: 0x0000D138
		public override TaskStatus OnUpdate()
		{
			float num = Input.GetAxis(this.axisName.Value);
			if (!this.multiplier.IsNone)
			{
				num *= this.multiplier.Value;
			}
			this.storeResult.Value = num;
			return TaskStatus.Success;
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x0000EF84 File Offset: 0x0000D184
		public override void OnReset()
		{
			this.axisName = string.Empty;
			this.multiplier = 1f;
			this.storeResult = 0f;
		}

		// Token: 0x040002DF RID: 735
		[Tooltip("The name of the axis")]
		public SharedString axisName;

		// Token: 0x040002E0 RID: 736
		[Tooltip("Axis values are in the range -1 to 1. Use the multiplier to set a larger range")]
		public SharedFloat multiplier;

		// Token: 0x040002E1 RID: 737
		[Tooltip("The stored result")]
		[RequiredField]
		public SharedFloat storeResult;
	}
}
