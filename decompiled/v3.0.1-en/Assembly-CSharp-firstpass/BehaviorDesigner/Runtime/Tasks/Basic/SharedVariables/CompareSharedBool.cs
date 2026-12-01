using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x02000182 RID: 386
	[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
	[TaskCategory("Basic/SharedVariable")]
	public class CompareSharedBool : Conditional
	{
		// Token: 0x060006CE RID: 1742 RVA: 0x00015890 File Offset: 0x00013A90
		public override TaskStatus OnUpdate()
		{
			return (!this.variable.Value.Equals(this.compareTo.Value)) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x000158C8 File Offset: 0x00013AC8
		public override void OnReset()
		{
			this.variable = false;
			this.compareTo = false;
		}

		// Token: 0x04000567 RID: 1383
		[Tooltip("The first variable to compare")]
		public SharedBool variable;

		// Token: 0x04000568 RID: 1384
		[Tooltip("The variable to compare to")]
		public SharedBool compareTo;
	}
}
