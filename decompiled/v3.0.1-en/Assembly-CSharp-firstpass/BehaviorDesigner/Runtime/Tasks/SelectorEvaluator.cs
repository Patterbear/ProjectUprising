using System;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000217 RID: 535
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=109")]
	[TaskIcon("{SkinColor}SelectorEvaluatorIcon.png")]
	[TaskDescription("The selector evaluator is a selector task which reevaluates its children every tick. It will run the lowest priority child which returns a task status of running. This is done each tick. If a higher priority child is running and the next frame a lower priority child wants to run it will interrupt the higher priority child. The selector evaluator will return success as soon as the first child returns success otherwise it will keep trying higher priority children. This task mimics the conditional abort functionality except the child tasks don't always have to be conditional tasks.")]
	public class SelectorEvaluator : Composite
	{
		// Token: 0x0600098E RID: 2446 RVA: 0x00020418 File Offset: 0x0001E618
		public override int CurrentChildIndex()
		{
			return this.currentChildIndex;
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x00020420 File Offset: 0x0001E620
		public override void OnChildStarted(int childIndex)
		{
			this.currentChildIndex++;
			this.executionStatus = TaskStatus.Running;
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x00020438 File Offset: 0x0001E638
		public override bool CanExecute()
		{
			if (this.executionStatus == TaskStatus.Success || this.executionStatus == TaskStatus.Running)
			{
				return false;
			}
			if (this.storedCurrentChildIndex != -1)
			{
				return this.currentChildIndex < this.storedCurrentChildIndex - 1;
			}
			return this.currentChildIndex < this.children.Count;
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x00020490 File Offset: 0x0001E690
		public override void OnChildExecuted(int childIndex, TaskStatus childStatus)
		{
			if (childStatus != TaskStatus.Inactive && childStatus != TaskStatus.Running)
			{
				this.executionStatus = childStatus;
			}
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x000204A8 File Offset: 0x0001E6A8
		public override void OnConditionalAbort(int childIndex)
		{
			this.currentChildIndex = childIndex;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x000204B8 File Offset: 0x0001E6B8
		public override void OnEnd()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.currentChildIndex = 0;
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x000204C8 File Offset: 0x0001E6C8
		public override TaskStatus OverrideStatus(TaskStatus status)
		{
			return this.executionStatus;
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x000204D0 File Offset: 0x0001E6D0
		public override bool CanRunParallelChildren()
		{
			return true;
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x000204D4 File Offset: 0x0001E6D4
		public override bool CanReevaluate()
		{
			return true;
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x000204D8 File Offset: 0x0001E6D8
		public override bool OnReevaluationStarted()
		{
			if (this.executionStatus == TaskStatus.Inactive)
			{
				return false;
			}
			this.storedCurrentChildIndex = this.currentChildIndex;
			this.storedExecutionStatus = this.executionStatus;
			this.currentChildIndex = 0;
			this.executionStatus = TaskStatus.Inactive;
			return true;
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x0002051C File Offset: 0x0001E71C
		public override void OnReevaluationEnded(TaskStatus status)
		{
			if (this.executionStatus != TaskStatus.Failure && this.executionStatus != TaskStatus.Inactive)
			{
				BehaviorManager.instance.Interrupt(base.Owner, this.children[this.storedCurrentChildIndex - 1], this);
			}
			else
			{
				this.currentChildIndex = this.storedCurrentChildIndex;
				this.executionStatus = this.storedExecutionStatus;
			}
			this.storedCurrentChildIndex = -1;
			this.storedExecutionStatus = TaskStatus.Inactive;
		}

		// Token: 0x0400075B RID: 1883
		private int currentChildIndex;

		// Token: 0x0400075C RID: 1884
		private TaskStatus executionStatus;

		// Token: 0x0400075D RID: 1885
		private int storedCurrentChildIndex = -1;

		// Token: 0x0400075E RID: 1886
		private TaskStatus storedExecutionStatus;
	}
}
