using System;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000211 RID: 529
	[TaskDescription("Similar to the sequence task, the parallel task will run each child task until a child task returns failure. The difference is that the parallel task will run all of its children tasks simultaneously versus running each task one at a time. Like the sequence class, the parallel task will return success once all of its children tasks have return success. If one tasks returns failure the parallel task will end all of the child tasks and return failure.")]
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=27")]
	[TaskIcon("{SkinColor}ParallelIcon.png")]
	public class Parallel : Composite
	{
		// Token: 0x06000959 RID: 2393 RVA: 0x0001FCB4 File Offset: 0x0001DEB4
		public override void OnAwake()
		{
			this.executionStatus = new TaskStatus[this.children.Count];
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x0001FCCC File Offset: 0x0001DECC
		public override void OnChildStarted(int childIndex)
		{
			this.currentChildIndex++;
			this.executionStatus[childIndex] = TaskStatus.Running;
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x0001FCE8 File Offset: 0x0001DEE8
		public override bool CanRunParallelChildren()
		{
			return true;
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x0001FCEC File Offset: 0x0001DEEC
		public override int CurrentChildIndex()
		{
			return this.currentChildIndex;
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x0001FCF4 File Offset: 0x0001DEF4
		public override bool CanExecute()
		{
			return this.currentChildIndex < this.children.Count;
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x0001FD0C File Offset: 0x0001DF0C
		public override void OnChildExecuted(int childIndex, TaskStatus childStatus)
		{
			this.executionStatus[childIndex] = childStatus;
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x0001FD18 File Offset: 0x0001DF18
		public override TaskStatus OverrideStatus(TaskStatus status)
		{
			bool flag = true;
			for (int i = 0; i < this.executionStatus.Length; i++)
			{
				if (this.executionStatus[i] == TaskStatus.Running)
				{
					flag = false;
				}
				else if (this.executionStatus[i] == TaskStatus.Failure)
				{
					return TaskStatus.Failure;
				}
			}
			return (!flag) ? TaskStatus.Running : TaskStatus.Success;
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x0001FD74 File Offset: 0x0001DF74
		public override void OnConditionalAbort(int childIndex)
		{
			this.currentChildIndex = 0;
			for (int i = 0; i < this.executionStatus.Length; i++)
			{
				this.executionStatus[i] = TaskStatus.Inactive;
			}
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x0001FDAC File Offset: 0x0001DFAC
		public override void OnEnd()
		{
			for (int i = 0; i < this.executionStatus.Length; i++)
			{
				this.executionStatus[i] = TaskStatus.Inactive;
			}
			this.currentChildIndex = 0;
		}

		// Token: 0x04000748 RID: 1864
		private int currentChildIndex;

		// Token: 0x04000749 RID: 1865
		private TaskStatus[] executionStatus;
	}
}
