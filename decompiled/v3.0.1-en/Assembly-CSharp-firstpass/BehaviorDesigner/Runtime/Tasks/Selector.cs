using System;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000216 RID: 534
	[TaskIcon("{SkinColor}SelectorIcon.png")]
	[TaskDescription("The selector task is similar to an \"or\" operation. It will return success as soon as one of its child tasks return success. If a child task returns failure then it will sequentially run the next task. If no child task returns success then it will return failure.")]
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=26")]
	public class Selector : Composite
	{
		// Token: 0x06000988 RID: 2440 RVA: 0x000203A0 File Offset: 0x0001E5A0
		public override int CurrentChildIndex()
		{
			return this.currentChildIndex;
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x000203A8 File Offset: 0x0001E5A8
		public override bool CanExecute()
		{
			return this.currentChildIndex < this.children.Count && this.executionStatus != TaskStatus.Success;
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x000203D0 File Offset: 0x0001E5D0
		public override void OnChildExecuted(TaskStatus childStatus)
		{
			this.currentChildIndex++;
			this.executionStatus = childStatus;
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x000203E8 File Offset: 0x0001E5E8
		public override void OnConditionalAbort(int childIndex)
		{
			this.currentChildIndex = childIndex;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x000203F8 File Offset: 0x0001E5F8
		public override void OnEnd()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.currentChildIndex = 0;
		}

		// Token: 0x04000759 RID: 1881
		private int currentChildIndex;

		// Token: 0x0400075A RID: 1882
		private TaskStatus executionStatus;
	}
}
