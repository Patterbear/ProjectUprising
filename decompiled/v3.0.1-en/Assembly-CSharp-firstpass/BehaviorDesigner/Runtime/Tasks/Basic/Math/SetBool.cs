using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.Math
{
	// Token: 0x02000104 RID: 260
	[TaskCategory("Basic/Math")]
	[TaskDescription("Sets a bool value")]
	public class SetBool : Action
	{
		// Token: 0x060004FA RID: 1274 RVA: 0x00010A70 File Offset: 0x0000EC70
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.boolValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x00010A8C File Offset: 0x0000EC8C
		public override void OnReset()
		{
			this.boolValue.Value = false;
			this.storeResult.Value = false;
		}

		// Token: 0x0400038F RID: 911
		[Tooltip("The bool value to set")]
		public SharedBool boolValue;

		// Token: 0x04000390 RID: 912
		[Tooltip("The variable to store the result")]
		public SharedBool storeResult;
	}
}
