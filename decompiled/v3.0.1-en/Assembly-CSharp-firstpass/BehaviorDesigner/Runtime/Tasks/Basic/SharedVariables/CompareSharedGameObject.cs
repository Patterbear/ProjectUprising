using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x02000185 RID: 389
	[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
	[TaskCategory("Basic/SharedVariable")]
	public class CompareSharedGameObject : Conditional
	{
		// Token: 0x060006D7 RID: 1751 RVA: 0x000159D0 File Offset: 0x00013BD0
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

		// Token: 0x060006D8 RID: 1752 RVA: 0x00015A60 File Offset: 0x00013C60
		public override void OnReset()
		{
			this.variable = null;
			this.compareTo = null;
		}

		// Token: 0x0400056D RID: 1389
		[Tooltip("The first variable to compare")]
		public SharedGameObject variable;

		// Token: 0x0400056E RID: 1390
		[Tooltip("The variable to compare to")]
		public SharedGameObject compareTo;
	}
}
