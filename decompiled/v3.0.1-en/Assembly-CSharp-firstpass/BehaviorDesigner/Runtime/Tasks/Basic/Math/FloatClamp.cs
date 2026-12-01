using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.Math
{
	// Token: 0x020000F2 RID: 242
	[TaskCategory("Basic/Math")]
	[TaskDescription("Clamps the float between two values.")]
	public class FloatClamp : Action
	{
		// Token: 0x060004D0 RID: 1232 RVA: 0x00010104 File Offset: 0x0000E304
		public override TaskStatus OnUpdate()
		{
			this.floatVariable.Value = Mathf.Clamp(this.floatVariable.Value, this.minValue.Value, this.maxValue.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x00010144 File Offset: 0x0000E344
		public override void OnReset()
		{
			this.floatVariable = (this.minValue = (this.maxValue = 0f));
		}

		// Token: 0x0400034B RID: 843
		[Tooltip("The float to clamp")]
		public SharedFloat floatVariable;

		// Token: 0x0400034C RID: 844
		[Tooltip("The maximum value of the float")]
		public SharedFloat minValue;

		// Token: 0x0400034D RID: 845
		[Tooltip("The maximum value of the float")]
		public SharedFloat maxValue;
	}
}
