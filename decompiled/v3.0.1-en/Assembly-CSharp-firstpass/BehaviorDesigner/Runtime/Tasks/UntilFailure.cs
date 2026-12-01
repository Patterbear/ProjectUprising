using System;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x0200022E RID: 558
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=41")]
	[TaskIcon("{SkinColor}UntilFailureIcon.png")]
	[TaskDescription("The until failure task will keep executing its child task until the child task returns failure.")]
	public class UntilFailure : Decorator
	{
		// Token: 0x06000A0B RID: 2571 RVA: 0x000215B8 File Offset: 0x0001F7B8
		public override bool CanExecute()
		{
			return this.executionStatus == TaskStatus.Success || this.executionStatus == TaskStatus.Inactive;
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x000215D4 File Offset: 0x0001F7D4
		public override void OnChildExecuted(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x000215E0 File Offset: 0x0001F7E0
		public override void OnEnd()
		{
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x0400079E RID: 1950
		private TaskStatus executionStatus;
	}
}
