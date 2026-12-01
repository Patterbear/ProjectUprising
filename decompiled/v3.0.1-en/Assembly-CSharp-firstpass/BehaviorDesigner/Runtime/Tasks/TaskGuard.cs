using System;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x0200022D RID: 557
	[TaskDescription("The task guard task is similar to a semaphore in multithreaded programming. The task guard task is there to ensure a limited resource is not being overused. \n\nFor example, you may place a task guard above a task that plays an animation. Elsewhere within your behavior tree you may also have another task that plays a different animation but uses the same bones for that animation. Because of this you don't want that animation to play twice at the same time. Placing a task guard will let you specify how many times a particular task can be accessed at the same time.\n\nIn the previous animation task example you would specify an access count of 1. With this setup the animation task can be only controlled by one task at a time. If the first task is playing the animation and a second task wants to control the animation as well, it will either have to wait or skip over the task completely.")]
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=40")]
	[TaskIcon("{SkinColor}TaskGuardIcon.png")]
	public class TaskGuard : Decorator
	{
		// Token: 0x06000A04 RID: 2564 RVA: 0x00021478 File Offset: 0x0001F678
		public override bool CanExecute()
		{
			return this.executingTasks < this.maxTaskAccessCount.Value && !this.executing;
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x000214A8 File Offset: 0x0001F6A8
		public override void OnChildStarted()
		{
			this.executingTasks++;
			this.executing = true;
			for (int i = 0; i < this.linkedTaskGuards.Length; i++)
			{
				this.linkedTaskGuards[i].taskExecuting(true);
			}
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x000214F4 File Offset: 0x0001F6F4
		public override TaskStatus OverrideStatus(TaskStatus status)
		{
			return (this.executing || !this.waitUntilTaskAvailable.Value) ? status : TaskStatus.Running;
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x00021524 File Offset: 0x0001F724
		public void taskExecuting(bool increase)
		{
			this.executingTasks += ((!increase) ? -1 : 1);
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x00021540 File Offset: 0x0001F740
		public override void OnEnd()
		{
			if (this.executing)
			{
				this.executingTasks--;
				for (int i = 0; i < this.linkedTaskGuards.Length; i++)
				{
					this.linkedTaskGuards[i].taskExecuting(false);
				}
				this.executing = false;
			}
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x00021594 File Offset: 0x0001F794
		public override void OnReset()
		{
			this.maxTaskAccessCount = null;
			this.linkedTaskGuards = null;
			this.waitUntilTaskAvailable = true;
		}

		// Token: 0x04000799 RID: 1945
		[Tooltip("The number of times the child tasks can be accessed by parallel tasks at once")]
		public SharedInt maxTaskAccessCount;

		// Token: 0x0400079A RID: 1946
		[LinkedTask]
		[Tooltip("The linked tasks that also guard a task. If the task guard is not linked against any other tasks it doesn't have much purpose. Marked as LinkedTask to ensure all tasks linked are linked to the same set of tasks")]
		public TaskGuard[] linkedTaskGuards;

		// Token: 0x0400079B RID: 1947
		[Tooltip("If true the task will wait until the child task is available. If false then any unavailable child tasks will be skipped over")]
		public SharedBool waitUntilTaskAvailable;

		// Token: 0x0400079C RID: 1948
		private int executingTasks;

		// Token: 0x0400079D RID: 1949
		private bool executing;
	}
}
