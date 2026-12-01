using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x02000196 RID: 406
	[TaskDescription("Sets the SharedGameObjectList variable to the specified object. Returns Success.")]
	[TaskCategory("Basic/SharedVariable")]
	public class SetSharedGameObjectList : Action
	{
		// Token: 0x0600070A RID: 1802 RVA: 0x0001625C File Offset: 0x0001445C
		public override TaskStatus OnUpdate()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x00016278 File Offset: 0x00014478
		public override void OnReset()
		{
			this.targetValue = null;
			this.targetVariable = null;
		}

		// Token: 0x0400058F RID: 1423
		[Tooltip("The value to set the SharedGameObjectList to.")]
		public SharedGameObjectList targetValue;

		// Token: 0x04000590 RID: 1424
		[Tooltip("The SharedGameObjectList to set")]
		[RequiredField]
		public SharedGameObjectList targetVariable;
	}
}
