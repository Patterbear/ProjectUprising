using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.Math
{
	// Token: 0x02000106 RID: 262
	[TaskCategory("Basic/Math")]
	[TaskDescription("Sets an int value")]
	public class SetInt : Action
	{
		// Token: 0x06000500 RID: 1280 RVA: 0x00010B04 File Offset: 0x0000ED04
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.intValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00010B20 File Offset: 0x0000ED20
		public override void OnReset()
		{
			this.intValue.Value = 0;
			this.storeResult.Value = 0;
		}

		// Token: 0x04000393 RID: 915
		[Tooltip("The int value to set")]
		public SharedInt intValue;

		// Token: 0x04000394 RID: 916
		[Tooltip("The variable to store the result")]
		public SharedInt storeResult;
	}
}
