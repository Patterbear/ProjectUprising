using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x02000187 RID: 391
	[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
	[TaskCategory("Basic/SharedVariable")]
	public class CompareSharedInt : Conditional
	{
		// Token: 0x060006DD RID: 1757 RVA: 0x00015B38 File Offset: 0x00013D38
		public override TaskStatus OnUpdate()
		{
			return (!this.variable.Value.Equals(this.compareTo.Value)) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x00015B70 File Offset: 0x00013D70
		public override void OnReset()
		{
			this.variable = 0;
			this.compareTo = 0;
		}

		// Token: 0x04000571 RID: 1393
		[Tooltip("The first variable to compare")]
		public SharedInt variable;

		// Token: 0x04000572 RID: 1394
		[Tooltip("The variable to compare to")]
		public SharedInt compareTo;
	}
}
