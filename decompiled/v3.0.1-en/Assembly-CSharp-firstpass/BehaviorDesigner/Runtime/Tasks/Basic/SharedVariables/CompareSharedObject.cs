using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x02000188 RID: 392
	[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
	[TaskCategory("Basic/SharedVariable")]
	public class CompareSharedObject : Conditional
	{
		// Token: 0x060006E0 RID: 1760 RVA: 0x00015B94 File Offset: 0x00013D94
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

		// Token: 0x060006E1 RID: 1761 RVA: 0x00015C24 File Offset: 0x00013E24
		public override void OnReset()
		{
			this.variable = null;
			this.compareTo = null;
		}

		// Token: 0x04000573 RID: 1395
		[Tooltip("The first variable to compare")]
		public SharedObject variable;

		// Token: 0x04000574 RID: 1396
		[Tooltip("The variable to compare to")]
		public SharedObject compareTo;
	}
}
