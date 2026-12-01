using System;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x0200022C RID: 556
	[TaskDescription("The return success task will always return success except when the child task is running.")]
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=39")]
	[TaskIcon("{SkinColor}ReturnSuccessIcon.png")]
	public class ReturnSuccess : Decorator
	{
		// Token: 0x060009FF RID: 2559 RVA: 0x00021430 File Offset: 0x0001F630
		public override bool CanExecute()
		{
			return this.executionStatus == TaskStatus.Inactive || this.executionStatus == TaskStatus.Running;
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x0002144C File Offset: 0x0001F64C
		public override void OnChildExecuted(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x00021458 File Offset: 0x0001F658
		public override TaskStatus Decorate(TaskStatus status)
		{
			if (status == TaskStatus.Failure)
			{
				return TaskStatus.Success;
			}
			return status;
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x00021464 File Offset: 0x0001F664
		public override void OnEnd()
		{
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x04000798 RID: 1944
		private TaskStatus executionStatus;
	}
}
