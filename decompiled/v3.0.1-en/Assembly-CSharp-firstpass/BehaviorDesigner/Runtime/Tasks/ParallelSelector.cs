using System;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000212 RID: 530
	[TaskDescription("Similar to the selector task, the parallel selector task will return success as soon as a child task returns success. The difference is that the parallel task will run all of its children tasks simultaneously versus running each task one at a time. If one tasks returns success the parallel selector task will end all of the child tasks and return success. If every child task returns failure then the parallel selector task will return failure.")]
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=28")]
	[TaskIcon("{SkinColor}ParallelSelectorIcon.png")]
	public class ParallelSelector : Composite
	{
		// Token: 0x06000963 RID: 2403 RVA: 0x0001FDEC File Offset: 0x0001DFEC
		public override void OnAwake()
		{
			this.executionStatus = new TaskStatus[this.children.Count];
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x0001FE04 File Offset: 0x0001E004
		public override void OnChildStarted(int childIndex)
		{
			this.currentChildIndex++;
			this.executionStatus[childIndex] = TaskStatus.Running;
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x0001FE20 File Offset: 0x0001E020
		public override bool CanRunParallelChildren()
		{
			return true;
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x0001FE24 File Offset: 0x0001E024
		public override int CurrentChildIndex()
		{
			return this.currentChildIndex;
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x0001FE2C File Offset: 0x0001E02C
		public override bool CanExecute()
		{
			return this.currentChildIndex < this.children.Count;
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x0001FE44 File Offset: 0x0001E044
		public override void OnChildExecuted(int childIndex, TaskStatus childStatus)
		{
			this.executionStatus[childIndex] = childStatus;
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x0001FE50 File Offset: 0x0001E050
		public override void OnConditionalAbort(int childIndex)
		{
			this.currentChildIndex = 0;
			for (int i = 0; i < this.executionStatus.Length; i++)
			{
				this.executionStatus[i] = TaskStatus.Inactive;
			}
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x0001FE88 File Offset: 0x0001E088
		public override TaskStatus OverrideStatus(TaskStatus status)
		{
			bool flag = true;
			for (int i = 0; i < this.executionStatus.Length; i++)
			{
				if (this.executionStatus[i] == TaskStatus.Running)
				{
					flag = false;
				}
				else if (this.executionStatus[i] == TaskStatus.Success)
				{
					return TaskStatus.Success;
				}
			}
			return (!flag) ? TaskStatus.Running : TaskStatus.Failure;
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x0001FEE4 File Offset: 0x0001E0E4
		public override void OnEnd()
		{
			for (int i = 0; i < this.executionStatus.Length; i++)
			{
				this.executionStatus[i] = TaskStatus.Inactive;
			}
			this.currentChildIndex = 0;
		}

		// Token: 0x0400074A RID: 1866
		private int currentChildIndex;

		// Token: 0x0400074B RID: 1867
		private TaskStatus[] executionStatus;
	}
}
