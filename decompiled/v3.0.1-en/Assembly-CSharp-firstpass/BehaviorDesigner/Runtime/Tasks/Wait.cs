using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x0200004C RID: 76
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=22")]
	[TaskDescription("Wait a specified amount of time. The task will return running until the task is done waiting. It will return success after the wait time has elapsed.")]
	[TaskIcon("{SkinColor}WaitIcon.png")]
	public class Wait : Action
	{
		// Token: 0x0600025F RID: 607 RVA: 0x00009C48 File Offset: 0x00007E48
		public override void OnStart()
		{
			this.startTime = Time.time;
			if (this.randomWait.Value)
			{
				this.waitDuration = UnityEngine.Random.Range(this.randomWaitMin.Value, this.randomWaitMax.Value);
			}
			else
			{
				this.waitDuration = this.waitTime.Value;
			}
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00009CA8 File Offset: 0x00007EA8
		public override TaskStatus OnUpdate()
		{
			if (this.startTime + this.waitDuration < Time.time)
			{
				return TaskStatus.Success;
			}
			return TaskStatus.Running;
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00009CC4 File Offset: 0x00007EC4
		public override void OnPause(bool paused)
		{
			if (paused)
			{
				this.pauseTime = Time.time;
			}
			else
			{
				this.startTime += Time.time - this.pauseTime;
			}
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00009CF8 File Offset: 0x00007EF8
		public override void OnReset()
		{
			this.waitTime = 1f;
			this.randomWait = false;
			this.randomWaitMin = 1f;
			this.randomWaitMax = 1f;
		}

		// Token: 0x040000E5 RID: 229
		[Tooltip("The amount of time to wait")]
		public SharedFloat waitTime = 1f;

		// Token: 0x040000E6 RID: 230
		[Tooltip("Should the wait be randomized?")]
		public SharedBool randomWait = false;

		// Token: 0x040000E7 RID: 231
		[Tooltip("The minimum wait time if random wait is enabled")]
		public SharedFloat randomWaitMin = 1f;

		// Token: 0x040000E8 RID: 232
		[Tooltip("The maximum wait time if random wait is enabled")]
		public SharedFloat randomWaitMax = 1f;

		// Token: 0x040000E9 RID: 233
		private float waitDuration;

		// Token: 0x040000EA RID: 234
		private float startTime;

		// Token: 0x040000EB RID: 235
		private float pauseTime;
	}
}
