using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.Math
{
	// Token: 0x020000F8 RID: 248
	[TaskDescription("Clamps the int between two values.")]
	[TaskCategory("Basic/Math")]
	public class IntClamp : Action
	{
		// Token: 0x060004DC RID: 1244 RVA: 0x00010464 File Offset: 0x0000E664
		public override TaskStatus OnUpdate()
		{
			this.intVariable.Value = Mathf.Clamp(this.intVariable.Value, this.minValue.Value, this.maxValue.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x000104A4 File Offset: 0x0000E6A4
		public override void OnReset()
		{
			this.intVariable = (this.minValue = (this.maxValue = 0));
		}

		// Token: 0x04000364 RID: 868
		[Tooltip("The int to clamp")]
		public SharedInt intVariable;

		// Token: 0x04000365 RID: 869
		[Tooltip("The maximum value of the int")]
		public SharedInt minValue;

		// Token: 0x04000366 RID: 870
		[Tooltip("The maximum value of the int")]
		public SharedInt maxValue;
	}
}
