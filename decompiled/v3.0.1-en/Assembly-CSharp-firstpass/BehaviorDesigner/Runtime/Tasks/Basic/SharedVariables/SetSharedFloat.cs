using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x02000194 RID: 404
	[TaskCategory("Basic/SharedVariable")]
	[TaskDescription("Sets the SharedFloat variable to the specified object. Returns Success.")]
	public class SetSharedFloat : Action
	{
		// Token: 0x06000704 RID: 1796 RVA: 0x000161A8 File Offset: 0x000143A8
		public override TaskStatus OnUpdate()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x000161C4 File Offset: 0x000143C4
		public override void OnReset()
		{
			this.targetValue = 0f;
			this.targetVariable = 0f;
		}

		// Token: 0x0400058B RID: 1419
		[Tooltip("The value to set the SharedFloat to")]
		public SharedFloat targetValue;

		// Token: 0x0400058C RID: 1420
		[Tooltip("The SharedFloat to set")]
		[RequiredField]
		public SharedFloat targetVariable;
	}
}
