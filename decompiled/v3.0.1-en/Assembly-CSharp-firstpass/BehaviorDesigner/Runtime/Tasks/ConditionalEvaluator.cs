using System;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000226 RID: 550
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=146")]
	[TaskIcon("{SkinColor}ConditionalEvaluatorIcon.png")]
	[TaskDescription("Evaluates the specified conditional task. If the conditional task returns success then the child task is run and the child status is returned. If the conditional task does not return success then the child task is not run and a failure status is immediately returned. The conditional task is only evaluated once at the start.")]
	public class ConditionalEvaluator : Decorator
	{
		// Token: 0x060009DD RID: 2525 RVA: 0x00021104 File Offset: 0x0001F304
		public override void OnAwake()
		{
			if (this.conditionalTask != null)
			{
				this.conditionalTask.Owner = base.Owner;
				this.conditionalTask.GameObject = this.gameObject;
				this.conditionalTask.Transform = this.transform;
				this.conditionalTask.OnAwake();
			}
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x0002115C File Offset: 0x0001F35C
		public override void OnStart()
		{
			if (this.conditionalTask != null)
			{
				this.conditionalTask.OnStart();
			}
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x00021174 File Offset: 0x0001F374
		public override bool CanExecute()
		{
			if (this.checkConditionalTask)
			{
				this.checkConditionalTask = false;
				this.OnUpdate();
			}
			return !this.conditionalTaskFailed && (this.executionStatus == TaskStatus.Inactive || this.executionStatus == TaskStatus.Running);
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x000211B4 File Offset: 0x0001F3B4
		public override bool CanReevaluate()
		{
			return this.reevaluate.Value;
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x000211C4 File Offset: 0x0001F3C4
		public override TaskStatus OnUpdate()
		{
			TaskStatus taskStatus = this.conditionalTask.OnUpdate();
			this.conditionalTaskFailed = (this.conditionalTask == null || taskStatus == TaskStatus.Failure);
			return taskStatus;
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x000211F8 File Offset: 0x0001F3F8
		public override void OnChildExecuted(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x00021204 File Offset: 0x0001F404
		public override TaskStatus OverrideStatus()
		{
			return TaskStatus.Failure;
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x00021208 File Offset: 0x0001F408
		public override TaskStatus OverrideStatus(TaskStatus status)
		{
			if (this.conditionalTaskFailed)
			{
				return TaskStatus.Failure;
			}
			return status;
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x00021218 File Offset: 0x0001F418
		public override void OnEnd()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.checkConditionalTask = true;
			this.conditionalTaskFailed = false;
			if (this.conditionalTask != null)
			{
				this.conditionalTask.OnEnd();
			}
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x00021248 File Offset: 0x0001F448
		public override void OnReset()
		{
			this.conditionalTask = null;
		}

		// Token: 0x0400078A RID: 1930
		[Tooltip("Should the conditional task be reevaluated every tick?")]
		public SharedBool reevaluate;

		// Token: 0x0400078B RID: 1931
		[InspectTask]
		[Tooltip("The conditional task to evaluate")]
		public Conditional conditionalTask;

		// Token: 0x0400078C RID: 1932
		private TaskStatus executionStatus;

		// Token: 0x0400078D RID: 1933
		private bool checkConditionalTask = true;

		// Token: 0x0400078E RID: 1934
		private bool conditionalTaskFailed;
	}
}
