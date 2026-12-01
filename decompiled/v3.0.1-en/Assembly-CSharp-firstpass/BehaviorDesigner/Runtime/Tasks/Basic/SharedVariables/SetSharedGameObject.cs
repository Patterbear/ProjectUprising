using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x02000195 RID: 405
	[TaskCategory("Basic/SharedVariable")]
	[TaskDescription("Sets the SharedGameObject variable to the specified object. Returns Success.")]
	public class SetSharedGameObject : Action
	{
		// Token: 0x06000707 RID: 1799 RVA: 0x000161FC File Offset: 0x000143FC
		public override TaskStatus OnUpdate()
		{
			this.targetVariable.Value = ((!(this.targetValue.Value != null)) ? this.gameObject : this.targetValue.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x00016244 File Offset: 0x00014444
		public override void OnReset()
		{
			this.targetValue = null;
			this.targetVariable = null;
		}

		// Token: 0x0400058D RID: 1421
		[Tooltip("The value to set the SharedGameObject to. If null the variable will be set to the current GameObject")]
		public SharedGameObject targetValue;

		// Token: 0x0400058E RID: 1422
		[Tooltip("The SharedGameObject to set")]
		[RequiredField]
		public SharedGameObject targetVariable;
	}
}
