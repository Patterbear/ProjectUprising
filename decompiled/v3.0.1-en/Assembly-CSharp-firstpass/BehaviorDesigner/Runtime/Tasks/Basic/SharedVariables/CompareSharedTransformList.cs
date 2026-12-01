using System;
using System.Linq;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x0200018E RID: 398
	[TaskCategory("Basic/SharedVariable")]
	[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
	public class CompareSharedTransformList : Conditional
	{
		// Token: 0x060006F2 RID: 1778 RVA: 0x00015EF8 File Offset: 0x000140F8
		public override TaskStatus OnUpdate()
		{
			if (this.variable.Value == null && this.compareTo.Value != null)
			{
				return TaskStatus.Failure;
			}
			if (this.variable.Value == null && this.compareTo.Value == null)
			{
				return TaskStatus.Success;
			}
			if (this.variable.Value.Count != this.compareTo.Value.Count)
			{
				return TaskStatus.Failure;
			}
			return (this.variable.Value.Except(this.compareTo.Value).Count<Transform>() <= 0) ? TaskStatus.Success : TaskStatus.Failure;
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x00015FA0 File Offset: 0x000141A0
		public override void OnReset()
		{
			this.variable = null;
			this.compareTo = null;
		}

		// Token: 0x0400057F RID: 1407
		[Tooltip("The first variable to compare")]
		public SharedTransformList variable;

		// Token: 0x04000580 RID: 1408
		[Tooltip("The variable to compare to")]
		public SharedTransformList compareTo;
	}
}
