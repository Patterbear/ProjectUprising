using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTime
{
	// Token: 0x020001B7 RID: 439
	[TaskCategory("Basic/Time")]
	[TaskDescription("Sets the scale at which time is passing.")]
	public class SetTimeScale : Action
	{
		// Token: 0x06000774 RID: 1908 RVA: 0x00016F80 File Offset: 0x00015180
		public override TaskStatus OnUpdate()
		{
			Time.timeScale = this.timeScale.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x00016F94 File Offset: 0x00015194
		public override void OnReset()
		{
			this.timeScale.Value = 0f;
		}

		// Token: 0x040005DB RID: 1499
		[Tooltip("The timescale")]
		public SharedFloat timeScale;
	}
}
