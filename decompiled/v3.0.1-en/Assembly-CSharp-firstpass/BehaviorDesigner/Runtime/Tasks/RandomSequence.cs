using System;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000215 RID: 533
	[TaskDescription("Similar to the sequence task, the random sequence task will return success as soon as every child task returns success.  The difference is that the random sequence class will run its children in a random order. The sequence task is deterministic in that it will always run the tasks from left to right within the tree. The random sequence task shuffles the child tasks up and then begins execution in a random order. Other than that the random sequence class is the same as the sequence class. It will stop running tasks as soon as a single task ends in failure. On a task failure it will stop executing all of the child tasks and return failure. If no child returns failure then it will return success.")]
	[TaskIcon("{SkinColor}RandomSequenceIcon.png")]
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=31")]
	public class RandomSequence : Composite
	{
		// Token: 0x0600097E RID: 2430 RVA: 0x00020210 File Offset: 0x0001E410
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

		// Token: 0x0600097F RID: 2431 RVA: 0x00020268 File Offset: 0x0001E468
		public override void OnStart()
		{
			this.ShuffleChilden();
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x00020270 File Offset: 0x0001E470
		public override int CurrentChildIndex()
		{
			return this.childrenExecutionOrder.Peek();
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x00020280 File Offset: 0x0001E480
		public override bool CanExecute()
		{
			return this.childrenExecutionOrder.Count > 0 && this.executionStatus != TaskStatus.Failure;
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x000202B0 File Offset: 0x0001E4B0
		public override void OnChildExecuted(TaskStatus childStatus)
		{
			if (this.childrenExecutionOrder.Count > 0)
			{
				this.childrenExecutionOrder.Pop();
			}
			this.executionStatus = childStatus;
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x000202E4 File Offset: 0x0001E4E4
		public override void OnConditionalAbort(int childIndex)
		{
			this.childrenExecutionOrder.Clear();
			this.executionStatus = TaskStatus.Inactive;
			this.ShuffleChilden();
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x00020300 File Offset: 0x0001E500
		public override void OnEnd()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.childrenExecutionOrder.Clear();
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x00020314 File Offset: 0x0001E514
		public override void OnReset()
		{
			this.seed = 0;
			this.useSeed = false;
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x00020324 File Offset: 0x0001E524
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

		// Token: 0x04000754 RID: 1876
		[Tooltip("Seed the random number generator to make things easier to debug")]
		public int seed;

		// Token: 0x04000755 RID: 1877
		[Tooltip("Do we want to use the seed?")]
		public bool useSeed;

		// Token: 0x04000756 RID: 1878
		private List<int> childIndexList = new List<int>();

		// Token: 0x04000757 RID: 1879
		private Stack<int> childrenExecutionOrder = new Stack<int>();

		// Token: 0x04000758 RID: 1880
		private TaskStatus executionStatus;
	}
}
