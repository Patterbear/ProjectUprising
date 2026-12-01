using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTime
{
	// Token: 0x020001B3 RID: 435
	[TaskDescription("Returns the time in seconds it took to complete the last frame.")]
	[TaskCategory("Basic/Time")]
	public class GetDeltaTime : Action
	{
		// Token: 0x06000768 RID: 1896 RVA: 0x00016EC0 File Offset: 0x000150C0
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Time.deltaTime;
			return TaskStatus.Success;
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x00016ED4 File Offset: 0x000150D4
		public override void OnReset()
		{
			this.storeResult.Value = 0f;
		}

		// Token: 0x040005D7 RID: 1495
		[Tooltip("The variable to store the result")]
		public SharedFloat storeResult;
	}
}
