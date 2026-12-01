using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTime
{
	// Token: 0x020001B4 RID: 436
	[TaskCategory("Basic/Time")]
	[TaskDescription("Returns the real time in seconds since the game started.")]
	public class GetRealtimeSinceStartup : Action
	{
		// Token: 0x0600076B RID: 1899 RVA: 0x00016EF0 File Offset: 0x000150F0
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Time.realtimeSinceStartup;
			return TaskStatus.Success;
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x00016F04 File Offset: 0x00015104
		public override void OnReset()
		{
			this.storeResult.Value = 0f;
		}

		// Token: 0x040005D8 RID: 1496
		[Tooltip("The variable to store the result")]
		public SharedFloat storeResult;
	}
}
