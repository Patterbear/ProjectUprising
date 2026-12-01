using System;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000040 RID: 64
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=112")]
	[TaskIcon("{SkinColor}IdleIcon.png")]
	[TaskDescription("Returns a TaskStatus of running. Will only stop when interrupted or a conditional abort is triggered.")]
	public class Idle : Action
	{
		// Token: 0x06000236 RID: 566 RVA: 0x00009004 File Offset: 0x00007204
		public override TaskStatus OnUpdate()
		{
			return TaskStatus.Running;
		}
	}
}
