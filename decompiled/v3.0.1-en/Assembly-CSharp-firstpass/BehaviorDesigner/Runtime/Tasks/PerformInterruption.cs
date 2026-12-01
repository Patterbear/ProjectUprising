using System;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000042 RID: 66
	[TaskIcon("{SkinColor}PerformInterruptionIcon.png")]
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=17")]
	[TaskDescription("Perform the actual interruption. This will immediately stop the specified tasks from running and will return success or failure depending on the value of interrupt success.")]
	public class PerformInterruption : Action
	{
		// Token: 0x0600023B RID: 571 RVA: 0x00009074 File Offset: 0x00007274
		public override TaskStatus OnUpdate()
		{
			for (int i = 0; i < this.interruptTasks.Length; i++)
			{
				this.interruptTasks[i].DoInterrupt((!this.interruptSuccess.Value) ? TaskStatus.Failure : TaskStatus.Success);
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x000090C0 File Offset: 0x000072C0
		public override void OnReset()
		{
			this.interruptTasks = null;
			this.interruptSuccess = false;
		}

		// Token: 0x040000B8 RID: 184
		[Tooltip("The list of tasks to interrupt. Can be any number of tasks")]
		public Interrupt[] interruptTasks;

		// Token: 0x040000B9 RID: 185
		[Tooltip("When we interrupt the task should we return a task status of success?")]
		public SharedBool interruptSuccess;
	}
}
