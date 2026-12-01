using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityString
{
	// Token: 0x020001B1 RID: 433
	[TaskDescription("Replaces a string with the new string")]
	[TaskCategory("Basic/String")]
	public class Replace : Action
	{
		// Token: 0x06000762 RID: 1890 RVA: 0x00016DD4 File Offset: 0x00014FD4
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.targetString.Value.Replace(this.oldString.Value, this.newString.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00016E14 File Offset: 0x00015014
		public override void OnReset()
		{
			this.targetString = string.Empty;
			this.oldString = string.Empty;
			this.newString = string.Empty;
			this.storeResult = string.Empty;
		}

		// Token: 0x040005D1 RID: 1489
		[Tooltip("The target string")]
		public SharedString targetString;

		// Token: 0x040005D2 RID: 1490
		[Tooltip("The old replace")]
		public SharedString oldString;

		// Token: 0x040005D3 RID: 1491
		[Tooltip("The new string")]
		public SharedString newString;

		// Token: 0x040005D4 RID: 1492
		[RequiredField]
		[Tooltip("The stored result")]
		public SharedString storeResult;
	}
}
