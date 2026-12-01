using System;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x0200022F RID: 559
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=42")]
	[TaskIcon("{SkinColor}UntilSuccessIcon.png")]
	[TaskDescription("The until success task will keep executing its child task until the child task returns success.")]
	public class UntilSuccess : Decorator
	{
		// Token: 0x06000A0F RID: 2575 RVA: 0x000215F4 File Offset: 0x0001F7F4
		public override bool CanExecute()
		{
			return this.executionStatus == TaskStatus.Failure || this.executionStatus == TaskStatus.Inactive;
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x00021610 File Offset: 0x0001F810
		public override void OnChildExecuted(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x0002161C File Offset: 0x0001F81C
		public override void OnEnd()
		{
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x0400079F RID: 1951
		private TaskStatus executionStatus;
	}
}
