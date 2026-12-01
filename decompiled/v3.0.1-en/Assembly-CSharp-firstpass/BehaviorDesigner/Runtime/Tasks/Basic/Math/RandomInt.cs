using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.Math
{
	// Token: 0x02000103 RID: 259
	[TaskDescription("Sets a random int value")]
	[TaskCategory("Basic/Math")]
	public class RandomInt : Action
	{
		// Token: 0x060004F7 RID: 1271 RVA: 0x000109CC File Offset: 0x0000EBCC
		public override TaskStatus OnUpdate()
		{
			if (this.inclusive)
			{
				this.storeResult.Value = UnityEngine.Random.Range(this.min.Value, this.max.Value + 1);
			}
			else
			{
				this.storeResult.Value = UnityEngine.Random.Range(this.min.Value, this.max.Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x00010A38 File Offset: 0x0000EC38
		public override void OnReset()
		{
			this.min.Value = 0;
			this.max.Value = 0;
			this.inclusive = false;
			this.storeResult.Value = 0;
		}

		// Token: 0x0400038B RID: 907
		[Tooltip("The minimum amount")]
		public SharedInt min;

		// Token: 0x0400038C RID: 908
		[Tooltip("The maximum amount")]
		public SharedInt max;

		// Token: 0x0400038D RID: 909
		[Tooltip("Is the maximum value inclusive?")]
		public bool inclusive;

		// Token: 0x0400038E RID: 910
		[Tooltip("The variable to store the result")]
		public SharedInt storeResult;
	}
}
