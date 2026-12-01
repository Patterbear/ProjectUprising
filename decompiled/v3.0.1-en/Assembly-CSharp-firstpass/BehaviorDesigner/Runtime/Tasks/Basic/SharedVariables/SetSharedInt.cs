using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x02000197 RID: 407
	[TaskCategory("Basic/SharedVariable")]
	[TaskDescription("Sets the SharedInt variable to the specified object. Returns Success.")]
	public class SetSharedInt : Action
	{
		// Token: 0x0600070D RID: 1805 RVA: 0x00016290 File Offset: 0x00014490
		public override TaskStatus OnUpdate()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x000162AC File Offset: 0x000144AC
		public override void OnReset()
		{
			this.targetValue = 0;
			this.targetVariable = 0;
		}

		// Token: 0x04000591 RID: 1425
		[Tooltip("The value to set the SharedInt to")]
		public SharedInt targetValue;

		// Token: 0x04000592 RID: 1426
		[RequiredField]
		[Tooltip("The SharedInt to set")]
		public SharedInt targetVariable;
	}
}
