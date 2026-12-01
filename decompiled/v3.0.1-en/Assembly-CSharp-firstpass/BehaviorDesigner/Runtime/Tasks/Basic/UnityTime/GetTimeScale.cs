using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTime
{
	// Token: 0x020001B6 RID: 438
	[TaskDescription("Returns the scale at which time is passing.")]
	[TaskCategory("Basic/Time")]
	public class GetTimeScale : Action
	{
		// Token: 0x06000771 RID: 1905 RVA: 0x00016F50 File Offset: 0x00015150
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Time.timeScale;
			return TaskStatus.Success;
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x00016F64 File Offset: 0x00015164
		public override void OnReset()
		{
			this.storeResult.Value = 0f;
		}

		// Token: 0x040005DA RID: 1498
		[Tooltip("The variable to store the result")]
		public SharedFloat storeResult;
	}
}
