using System;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000214 RID: 532
	[TaskDescription("Similar to the selector task, the random selector task will return success as soon as a child task returns success.  The difference is that the random selector class will run its children in a random order. The selector task is deterministic in that it will always run the tasks from left to right within the tree. The random selector task shuffles the child tasks up and then begins execution in a random order. Other than that the random selector class is the same as the selector class. It will continue running tasks until a task completes successfully. If no child tasks return success then it will return failure.")]
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=30")]
	[TaskIcon("{SkinColor}RandomSelectorIcon.png")]
	public class RandomSelector : Composite
	{
		// Token: 0x06000974 RID: 2420 RVA: 0x00020068 File Offset: 0x0001E268
		public override void OnAwake()
		{
			if (this.useSeed)
			{
				UnityEngine.Random.seed = this.seed;
			}
			this.childIndexList.Clear();
			for (int i = 0; i < this.children.Count; i++)
			{
				this.childIndexList.Add(i);
			}
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x000200C0 File Offset: 0x0001E2C0
		public override void OnStart()
		{
			this.ShuffleChilden();
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x000200C8 File Offset: 0x0001E2C8
		public override int CurrentChildIndex()
		{
			return this.childrenExecutionOrder.Peek();
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x000200D8 File Offset: 0x0001E2D8
		public override bool CanExecute()
		{
			return this.childrenExecutionOrder.Count > 0 && this.executionStatus != TaskStatus.Success;
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x00020108 File Offset: 0x0001E308
		public override void OnChildExecuted(TaskStatus childStatus)
		{
			if (this.childrenExecutionOrder.Count > 0)
			{
				this.childrenExecutionOrder.Pop();
			}
			this.executionStatus = childStatus;
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x0002013C File Offset: 0x0001E33C
		public override void OnConditionalAbort(int childIndex)
		{
			this.childrenExecutionOrder.Clear();
			this.executionStatus = TaskStatus.Inactive;
			this.ShuffleChilden();
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x00020158 File Offset: 0x0001E358
		public override void OnEnd()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.childrenExecutionOrder.Clear();
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x0002016C File Offset: 0x0001E36C
		public override void OnReset()
		{
			this.seed = 0;
			this.useSeed = false;
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x0002017C File Offset: 0x0001E37C
		private void ShuffleChilden()
		{
			for (int i = this.childIndexList.Count; i > 0; i--)
			{
				int index = UnityEngine.Random.Range(0, i);
				int num = this.childIndexList[index];
				this.childrenExecutionOrder.Push(num);
				this.childIndexList[index] = this.childIndexList[i - 1];
				this.childIndexList[i - 1] = num;
			}
		}

		// Token: 0x0400074F RID: 1871
		[Tooltip("Seed the random number generator to make things easier to debug")]
		public int seed;

		// Token: 0x04000750 RID: 1872
		[Tooltip("Do we want to use the seed?")]
		public bool useSeed;

		// Token: 0x04000751 RID: 1873
		private List<int> childIndexList = new List<int>();

		// Token: 0x04000752 RID: 1874
		private Stack<int> childrenExecutionOrder = new Stack<int>();

		// Token: 0x04000753 RID: 1875
		private TaskStatus executionStatus;
	}
}
