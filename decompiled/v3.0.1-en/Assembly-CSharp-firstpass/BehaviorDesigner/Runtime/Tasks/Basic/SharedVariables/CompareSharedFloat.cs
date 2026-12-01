using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x02000184 RID: 388
	[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
	[TaskCategory("Basic/SharedVariable")]
	public class CompareSharedFloat : Conditional
	{
		// Token: 0x060006D4 RID: 1748 RVA: 0x00015960 File Offset: 0x00013B60
		public override TaskStatus OnUpdate()
		{
			return (!this.variable.Value.Equals(this.compareTo.Value)) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x00015998 File Offset: 0x00013B98
		public override void OnReset()
		{
			this.variable = 0f;
			this.compareTo = 0f;
		}

		// Token: 0x0400056B RID: 1387
		[Tooltip("The first variable to compare")]
		public SharedFloat variable;

		// Token: 0x0400056C RID: 1388
		[Tooltip("The variable to compare to")]
		public SharedFloat compareTo;
	}
}
