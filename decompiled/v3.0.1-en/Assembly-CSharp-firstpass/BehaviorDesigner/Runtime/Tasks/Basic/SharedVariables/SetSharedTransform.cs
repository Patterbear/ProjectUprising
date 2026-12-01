using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x0200019D RID: 413
	[TaskDescription("Sets the SharedTransform variable to the specified object. Returns Success.")]
	[TaskCategory("Basic/SharedVariable")]
	public class SetSharedTransform : Action
	{
		// Token: 0x0600071F RID: 1823 RVA: 0x0001643C File Offset: 0x0001463C
		public override TaskStatus OnUpdate()
		{
			this.targetVariable.Value = ((!(this.targetValue.Value != null)) ? this.transform : this.targetValue.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x00016484 File Offset: 0x00014684
		public override void OnReset()
		{
			this.targetValue = null;
			this.targetVariable = null;
		}

		// Token: 0x0400059D RID: 1437
		[Tooltip("The value to set the SharedTransform to. If null the variable will be set to the current Transform")]
		public SharedTransform targetValue;

		// Token: 0x0400059E RID: 1438
		[Tooltip("The SharedTransform to set")]
		[RequiredField]
		public SharedTransform targetVariable;
	}
}
