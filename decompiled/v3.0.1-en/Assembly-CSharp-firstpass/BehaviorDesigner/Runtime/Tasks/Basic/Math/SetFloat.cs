using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.Math
{
	// Token: 0x02000105 RID: 261
	[TaskCategory("Basic/Math")]
	[TaskDescription("Sets a float value")]
	public class SetFloat : Action
	{
		// Token: 0x060004FD RID: 1277 RVA: 0x00010AB0 File Offset: 0x0000ECB0
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.floatValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x00010ACC File Offset: 0x0000ECCC
		public override void OnReset()
		{
			this.floatValue.Value = 0f;
			this.storeResult.Value = 0f;
		}

		// Token: 0x04000391 RID: 913
		[Tooltip("The float value to set")]
		public SharedFloat floatValue;

		// Token: 0x04000392 RID: 914
		[Tooltip("The variable to store the result")]
		public SharedFloat storeResult;
	}
}
