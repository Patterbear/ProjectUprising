using System;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000229 RID: 553
	[TaskIcon("{SkinColor}InverterIcon.png")]
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=36")]
	[TaskDescription("The inverter task will invert the return value of the child task after it has finished executing. If the child returns success, the inverter task will return failure. If the child returns failure, the inverter task will return success.")]
	public class Inverter : Decorator
	{
		// Token: 0x060009F0 RID: 2544 RVA: 0x000212D4 File Offset: 0x0001F4D4
		public override bool CanExecute()
		{
			return this.executionStatus == TaskStatus.Inactive || this.executionStatus == TaskStatus.Running;
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x000212F0 File Offset: 0x0001F4F0
		public override void OnChildExecuted(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x000212FC File Offset: 0x0001F4FC
		public override TaskStatus Decorate(TaskStatus status)
		{
			if (status == TaskStatus.Success)
			{
				return TaskStatus.Failure;
			}
			if (status == TaskStatus.Failure)
			{
				return TaskStatus.Success;
			}
			return status;
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x00021314 File Offset: 0x0001F514
		public override void OnEnd()
		{
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x04000791 RID: 1937
		private TaskStatus executionStatus;
	}
}
