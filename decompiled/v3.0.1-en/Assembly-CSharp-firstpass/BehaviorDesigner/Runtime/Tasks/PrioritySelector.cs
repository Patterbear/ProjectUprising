using System;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000213 RID: 531
	[TaskIcon("{SkinColor}PrioritySelectorIcon.png")]
	[TaskDescription("Similar to the selector task, the priority selector task will return success as soon as a child task returns success. Instead of running the tasks sequentially from left to right within the tree, the priority selector will ask the task what its priority is to determine the order. The higher priority tasks have a higher chance at being run first.")]
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=29")]
	public class PrioritySelector : Composite
	{
		// Token: 0x0600096D RID: 2413 RVA: 0x0001FF30 File Offset: 0x0001E130
		public override void OnStart()
		{
			this.childrenExecutionOrder.Clear();
			for (int i = 0; i < this.children.Count; i++)
			{
				float priority = this.children[i].GetPriority();
				int index = this.childrenExecutionOrder.Count;
				for (int j = 0; j < this.childrenExecutionOrder.Count; j++)
				{
					if (this.children[this.childrenExecutionOrder[j]].GetPriority() < priority)
					{
						index = j;
						break;
					}
				}
				this.childrenExecutionOrder.Insert(index, i);
			}
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x0001FFD4 File Offset: 0x0001E1D4
		public override int CurrentChildIndex()
		{
			return this.childrenExecutionOrder[this.currentChildIndex];
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x0001FFE8 File Offset: 0x0001E1E8
		public override bool CanExecute()
		{
			return this.currentChildIndex < this.children.Count && this.executionStatus != TaskStatus.Success;
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x00020010 File Offset: 0x0001E210
		public override void OnChildExecuted(TaskStatus childStatus)
		{
			this.currentChildIndex++;
			this.executionStatus = childStatus;
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x00020028 File Offset: 0x0001E228
		public override void OnConditionalAbort(int childIndex)
		{
			this.currentChildIndex = childIndex;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x00020038 File Offset: 0x0001E238
		public override void OnEnd()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.currentChildIndex = 0;
		}

		// Token: 0x0400074C RID: 1868
		private int currentChildIndex;

		// Token: 0x0400074D RID: 1869
		private TaskStatus executionStatus;

		// Token: 0x0400074E RID: 1870
		private List<int> childrenExecutionOrder = new List<int>();
	}
}
