using System;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x0200022A RID: 554
	[TaskDescription("The repeater task will repeat execution of its child task until the child task has been run a specified number of times. It has the option of continuing to execute the child task even if the child task returns a failure.")]
	[TaskIcon("{SkinColor}RepeaterIcon.png")]
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=37")]
	public class Repeater : Decorator
	{
		// Token: 0x060009F5 RID: 2549 RVA: 0x00021334 File Offset: 0x0001F534
		public override bool CanExecute()
		{
			return (this.repeatForever.Value || this.executionCount < this.count.Value) && (!this.endOnFailure.Value || (this.endOnFailure.Value && this.executionStatus != TaskStatus.Failure));
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x0002139C File Offset: 0x0001F59C
		public override void OnChildExecuted(TaskStatus childStatus)
		{
			this.executionCount++;
			this.executionStatus = childStatus;
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x000213B4 File Offset: 0x0001F5B4
		public override void OnEnd()
		{
			this.executionCount = 0;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x000213C4 File Offset: 0x0001F5C4
		public override void OnReset()
		{
			this.count = 0;
			this.endOnFailure = true;
		}

		// Token: 0x04000792 RID: 1938
		[Tooltip("The number of times to repeat the execution of its child task")]
		public SharedInt count = 1;

		// Token: 0x04000793 RID: 1939
		[Tooltip("Allows the repeater to repeat forever")]
		public SharedBool repeatForever;

		// Token: 0x04000794 RID: 1940
		[Tooltip("Should the task return if the child task returns a failure")]
		public SharedBool endOnFailure;

		// Token: 0x04000795 RID: 1941
		private int executionCount;

		// Token: 0x04000796 RID: 1942
		private TaskStatus executionStatus;
	}
}
