using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x0200018D RID: 397
	[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
	[TaskCategory("Basic/SharedVariable")]
	public class CompareSharedTransform : Conditional
	{
		// Token: 0x060006EF RID: 1775 RVA: 0x00015E50 File Offset: 0x00014050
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
			return (!this.variable.Value.Equals(this.compareTo.Value)) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x00015EE0 File Offset: 0x000140E0
		public override void OnReset()
		{
			this.variable = null;
			this.compareTo = null;
		}

		// Token: 0x0400057D RID: 1405
		[Tooltip("The first variable to compare")]
		public SharedTransform variable;

		// Token: 0x0400057E RID: 1406
		[Tooltip("The variable to compare to")]
		public SharedTransform compareTo;
	}
}
