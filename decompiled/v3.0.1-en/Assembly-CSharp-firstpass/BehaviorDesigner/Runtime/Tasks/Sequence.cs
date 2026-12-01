using System;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000218 RID: 536
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=25")]
	[TaskDescription("The sequence task is similar to an \"and\" operation. It will return failure as soon as one of its child tasks return failure. If a child task returns success then it will sequentially run the next task. If all child tasks return success then it will return success.")]
	[TaskIcon("{SkinColor}SequenceIcon.png")]
	public class Sequence : Composite
	{
		// Token: 0x0600099A RID: 2458 RVA: 0x00020598 File Offset: 0x0001E798
		public override int CurrentChildIndex()
		{
			return this.currentChildIndex;
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x000205A0 File Offset: 0x0001E7A0
		public override bool CanExecute()
		{
			return this.currentChildIndex < this.children.Count && this.executionStatus != TaskStatus.Failure;
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x000205C8 File Offset: 0x0001E7C8
		public override void OnChildExecuted(TaskStatus childStatus)
		{
			this.currentChildIndex++;
			this.executionStatus = childStatus;
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x000205E0 File Offset: 0x0001E7E0
		public override void OnConditionalAbort(int childIndex)
		{
			this.currentChildIndex = childIndex;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x000205F0 File Offset: 0x0001E7F0
		public override void OnEnd()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.currentChildIndex = 0;
		}

		// Token: 0x0400075F RID: 1887
		private int currentChildIndex;

		// Token: 0x04000760 RID: 1888
		private TaskStatus executionStatus;
	}
}
