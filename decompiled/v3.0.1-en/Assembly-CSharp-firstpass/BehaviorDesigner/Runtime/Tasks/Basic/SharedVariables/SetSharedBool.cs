using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x02000192 RID: 402
	[TaskCategory("Basic/SharedVariable")]
	[TaskDescription("Sets the SharedBool variable to the specified object. Returns Success.")]
	public class SetSharedBool : Action
	{
		// Token: 0x060006FE RID: 1790 RVA: 0x00016114 File Offset: 0x00014314
		public override TaskStatus OnUpdate()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x00016130 File Offset: 0x00014330
		public override void OnReset()
		{
			this.targetValue = false;
			this.targetVariable = false;
		}

		// Token: 0x04000587 RID: 1415
		[Tooltip("The value to set the SharedBool to")]
		public SharedBool targetValue;

		// Token: 0x04000588 RID: 1416
		[Tooltip("The SharedBool to set")]
		[RequiredField]
		public SharedBool targetVariable;
	}
}
