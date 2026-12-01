using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTime
{
	// Token: 0x020001B5 RID: 437
	[TaskDescription("Returns the time in second since the start of the game.")]
	[TaskCategory("Basic/Time")]
	public class GetTime : Action
	{
		// Token: 0x0600076E RID: 1902 RVA: 0x00016F20 File Offset: 0x00015120
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Time.time;
			return TaskStatus.Success;
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x00016F34 File Offset: 0x00015134
		public override void OnReset()
		{
			this.storeResult.Value = 0f;
		}

		// Token: 0x040005D9 RID: 1497
		[Tooltip("The variable to store the result")]
		public SharedFloat storeResult;
	}
}
