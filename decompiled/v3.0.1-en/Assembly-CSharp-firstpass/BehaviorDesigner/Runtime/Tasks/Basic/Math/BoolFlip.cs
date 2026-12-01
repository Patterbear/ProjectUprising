using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.Math
{
	// Token: 0x020000EE RID: 238
	[TaskCategory("Basic/Math")]
	[TaskDescription("Flips the value of the bool.")]
	public class BoolFlip : Action
	{
		// Token: 0x060004C7 RID: 1223 RVA: 0x0000FF78 File Offset: 0x0000E178
		public override TaskStatus OnUpdate()
		{
			this.boolVariable.Value = !this.boolVariable.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x0000FF94 File Offset: 0x0000E194
		public override void OnReset()
		{
			this.boolVariable.Value = false;
		}

		// Token: 0x04000340 RID: 832
		[Tooltip("The bool to flip the value of")]
		public SharedBool boolVariable;
	}
}
