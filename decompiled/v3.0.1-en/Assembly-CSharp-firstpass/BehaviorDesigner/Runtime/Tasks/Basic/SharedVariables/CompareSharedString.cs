using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x0200018C RID: 396
	[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
	[TaskCategory("Basic/SharedVariable")]
	public class CompareSharedString : Conditional
	{
		// Token: 0x060006EC RID: 1772 RVA: 0x00015DEC File Offset: 0x00013FEC
		public override TaskStatus OnUpdate()
		{
			return (!this.variable.Value.Equals(this.compareTo.Value)) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x00015E18 File Offset: 0x00014018
		public override void OnReset()
		{
			this.variable = string.Empty;
			this.compareTo = string.Empty;
		}

		// Token: 0x0400057B RID: 1403
		[Tooltip("The first variable to compare")]
		public SharedString variable;

		// Token: 0x0400057C RID: 1404
		[Tooltip("The variable to compare to")]
		public SharedString compareTo;
	}
}
