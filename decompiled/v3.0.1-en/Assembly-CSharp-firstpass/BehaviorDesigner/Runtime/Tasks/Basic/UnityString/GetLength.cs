using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityString
{
	// Token: 0x020001AD RID: 429
	[TaskDescription("Stores the length of the string")]
	[TaskCategory("Basic/String")]
	public class GetLength : Action
	{
		// Token: 0x06000756 RID: 1878 RVA: 0x00016C20 File Offset: 0x00014E20
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.targetString.Value.Length;
			return TaskStatus.Success;
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x00016C40 File Offset: 0x00014E40
		public override void OnReset()
		{
			this.targetString = string.Empty;
			this.storeResult = 0;
		}

		// Token: 0x040005C8 RID: 1480
		[Tooltip("The target string")]
		public SharedString targetString;

		// Token: 0x040005C9 RID: 1481
		[Tooltip("The stored result")]
		[RequiredField]
		public SharedInt storeResult;
	}
}
