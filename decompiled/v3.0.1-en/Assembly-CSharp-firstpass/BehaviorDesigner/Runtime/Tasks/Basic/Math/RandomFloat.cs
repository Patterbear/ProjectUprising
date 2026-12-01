using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.Math
{
	// Token: 0x02000102 RID: 258
	[TaskDescription("Sets a random float value")]
	[TaskCategory("Basic/Math")]
	public class RandomFloat : Action
	{
		// Token: 0x060004F4 RID: 1268 RVA: 0x00010918 File Offset: 0x0000EB18
		public override TaskStatus OnUpdate()
		{
			if (this.inclusive)
			{
				this.storeResult.Value = UnityEngine.Random.Range(this.min.Value, this.max.Value + 1f);
			}
			else
			{
				this.storeResult.Value = UnityEngine.Random.Range(this.min.Value, this.max.Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x00010988 File Offset: 0x0000EB88
		public override void OnReset()
		{
			this.min.Value = 0f;
			this.max.Value = 0f;
			this.inclusive = false;
			this.storeResult.Value = 0f;
		}

		// Token: 0x04000387 RID: 903
		[Tooltip("The minimum amount")]
		public SharedFloat min;

		// Token: 0x04000388 RID: 904
		[Tooltip("The maximum amount")]
		public SharedFloat max;

		// Token: 0x04000389 RID: 905
		[Tooltip("Is the maximum value inclusive?")]
		public bool inclusive;

		// Token: 0x0400038A RID: 906
		[Tooltip("The variable to store the result")]
		public SharedFloat storeResult;
	}
}
