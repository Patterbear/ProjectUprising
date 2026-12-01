using System;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000228 RID: 552
	[TaskDescription("The interrupt task will stop all child tasks from running if it is interrupted. The interruption can be triggered by the perform interruption task. The interrupt task will keep running its child until this interruption is called. If no interruption happens and the child task completed its execution the interrupt task will return the value assigned by the child task.")]
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=35")]
	[TaskIcon("{SkinColor}InterruptIcon.png")]
	public class Interrupt : Decorator
	{
		// Token: 0x060009EA RID: 2538 RVA: 0x00021270 File Offset: 0x0001F470
		public override bool CanExecute()
		{
			return this.executionStatus == TaskStatus.Inactive || this.executionStatus == TaskStatus.Running;
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x0002128C File Offset: 0x0001F48C
		public override void OnChildExecuted(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x00021298 File Offset: 0x0001F498
		public void DoInterrupt(TaskStatus status)
		{
			this.interruptStatus = status;
			BehaviorManager.instance.Interrupt(base.Owner, this);
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x000212B4 File Offset: 0x0001F4B4
		public override TaskStatus OverrideStatus()
		{
			return this.interruptStatus;
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x000212BC File Offset: 0x0001F4BC
		public override void OnEnd()
		{
			this.interruptStatus = TaskStatus.Failure;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x0400078F RID: 1935
		private TaskStatus interruptStatus = TaskStatus.Failure;

		// Token: 0x04000790 RID: 1936
		private TaskStatus executionStatus;
	}
}
