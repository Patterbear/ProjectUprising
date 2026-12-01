using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.Math
{
	// Token: 0x020000F1 RID: 241
	[TaskCategory("Basic/Math")]
	[TaskDescription("Stores the absolute value of the float.")]
	public class FloatAbs : Action
	{
		// Token: 0x060004CD RID: 1229 RVA: 0x000100C8 File Offset: 0x0000E2C8
		public override TaskStatus OnUpdate()
		{
			this.floatVariable.Value = Mathf.Abs(this.floatVariable.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x000100E8 File Offset: 0x0000E2E8
		public override void OnReset()
		{
			this.floatVariable = 0f;
		}

		// Token: 0x0400034A RID: 842
		[Tooltip("The float to return the absolute value of")]
		public SharedFloat floatVariable;
	}
}
