using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.Math
{
	// Token: 0x02000101 RID: 257
	[TaskDescription("Sets a random bool value")]
	[TaskCategory("Basic/Math")]
	public class RandomBool : Action
	{
		// Token: 0x060004F1 RID: 1265 RVA: 0x000108E4 File Offset: 0x0000EAE4
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = (UnityEngine.Random.value < 0.5f);
			return TaskStatus.Success;
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x00010900 File Offset: 0x0000EB00
		public override void OnReset()
		{
			this.storeResult.Value = false;
		}

		// Token: 0x04000386 RID: 902
		[Tooltip("The variable to store the result")]
		public SharedBool storeResult;
	}
}
