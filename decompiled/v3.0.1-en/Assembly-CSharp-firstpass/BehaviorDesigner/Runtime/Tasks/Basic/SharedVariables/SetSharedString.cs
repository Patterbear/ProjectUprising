using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x0200019C RID: 412
	[TaskDescription("Sets the SharedString variable to the specified object. Returns Success.")]
	[TaskCategory("Basic/SharedVariable")]
	public class SetSharedString : Action
	{
		// Token: 0x0600071C RID: 1820 RVA: 0x000163E8 File Offset: 0x000145E8
		public override TaskStatus OnUpdate()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00016404 File Offset: 0x00014604
		public override void OnReset()
		{
			this.targetValue = string.Empty;
			this.targetVariable = string.Empty;
		}

		// Token: 0x0400059B RID: 1435
		[Tooltip("The value to set the SharedString to")]
		public SharedString targetValue;

		// Token: 0x0400059C RID: 1436
		[Tooltip("The SharedString to set")]
		[RequiredField]
		public SharedString targetVariable;
	}
}
