using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x0200019E RID: 414
	[TaskDescription("Sets the SharedTransformList variable to the specified object. Returns Success.")]
	[TaskCategory("Basic/SharedVariable")]
	public class SetSharedTransformList : Action
	{
		// Token: 0x06000722 RID: 1826 RVA: 0x0001649C File Offset: 0x0001469C
		public override TaskStatus OnUpdate()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x000164B8 File Offset: 0x000146B8
		public override void OnReset()
		{
			this.targetValue = null;
			this.targetVariable = null;
		}

		// Token: 0x0400059F RID: 1439
		[Tooltip("The value to set the SharedTransformList to.")]
		public SharedTransformList targetValue;

		// Token: 0x040005A0 RID: 1440
		[Tooltip("The SharedTransformList to set")]
		[RequiredField]
		public SharedTransformList targetVariable;
	}
}
