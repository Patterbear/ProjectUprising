using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x02000198 RID: 408
	[TaskDescription("Sets the SharedObject variable to the specified object. Returns Success.")]
	[TaskCategory("Basic/SharedVariable")]
	public class SetSharedObject : Action
	{
		// Token: 0x06000710 RID: 1808 RVA: 0x000162D0 File Offset: 0x000144D0
		public override TaskStatus OnUpdate()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x000162EC File Offset: 0x000144EC
		public override void OnReset()
		{
			this.targetValue = null;
			this.targetVariable = null;
		}

		// Token: 0x04000593 RID: 1427
		[Tooltip("The value to set the SharedObject to")]
		public SharedObject targetValue;

		// Token: 0x04000594 RID: 1428
		[RequiredField]
		[Tooltip("The SharedTransform to set")]
		public SharedObject targetVariable;
	}
}
