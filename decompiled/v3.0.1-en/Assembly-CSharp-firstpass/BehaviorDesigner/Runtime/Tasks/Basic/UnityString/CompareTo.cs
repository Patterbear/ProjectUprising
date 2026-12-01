using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityString
{
	// Token: 0x020001AB RID: 427
	[TaskDescription("Compares the first string to the second string. Returns an int which indicates whether the first string precedes, matches, or follows the second string.")]
	[TaskCategory("Basic/String")]
	public class CompareTo : Action
	{
		// Token: 0x0600074F RID: 1871 RVA: 0x00016AC4 File Offset: 0x00014CC4
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.firstString.Value.CompareTo(this.secondString.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x00016AF8 File Offset: 0x00014CF8
		public override void OnReset()
		{
			this.firstString = string.Empty;
			this.secondString = string.Empty;
			this.storeResult = 0;
		}

		// Token: 0x040005C1 RID: 1473
		[Tooltip("The string to compare")]
		public SharedString firstString;

		// Token: 0x040005C2 RID: 1474
		[Tooltip("The string to compare to")]
		public SharedString secondString;

		// Token: 0x040005C3 RID: 1475
		[RequiredField]
		[Tooltip("The stored result")]
		public SharedInt storeResult;
	}
}
