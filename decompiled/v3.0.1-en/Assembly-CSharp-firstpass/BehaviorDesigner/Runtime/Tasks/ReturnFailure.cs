using System;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x0200022B RID: 555
	[TaskIcon("{SkinColor}ReturnFailureIcon.png")]
	[TaskDescription("The return failure task will always return failure except when the child task is running.")]
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=38")]
	public class ReturnFailure : Decorator
	{
		// Token: 0x060009FA RID: 2554 RVA: 0x000213E8 File Offset: 0x0001F5E8
		public override bool CanExecute()
		{
			return this.executionStatus == TaskStatus.Inactive || this.executionStatus == TaskStatus.Running;
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x00021404 File Offset: 0x0001F604
		public override void OnChildExecuted(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x00021410 File Offset: 0x0001F610
		public override TaskStatus Decorate(TaskStatus status)
		{
			if (status == TaskStatus.Success)
			{
				return TaskStatus.Failure;
			}
			return status;
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x0002141C File Offset: 0x0001F61C
		public override void OnEnd()
		{
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x04000797 RID: 1943
		private TaskStatus executionStatus;
	}
}
