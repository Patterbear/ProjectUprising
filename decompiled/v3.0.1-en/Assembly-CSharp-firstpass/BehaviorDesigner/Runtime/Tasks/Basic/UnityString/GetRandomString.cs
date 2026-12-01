using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityString
{
	// Token: 0x020001AE RID: 430
	[TaskCategory("Basic/String")]
	[TaskDescription("Randomly selects a string from the array of strings.")]
	public class GetRandomString : Action
	{
		// Token: 0x06000759 RID: 1881 RVA: 0x00016C68 File Offset: 0x00014E68
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.source[UnityEngine.Random.Range(0, this.source.Length)].Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x00016C9C File Offset: 0x00014E9C
		public override void OnReset()
		{
			this.source = null;
			this.storeResult = null;
		}

		// Token: 0x040005CA RID: 1482
		[Tooltip("The array of strings")]
		public SharedString[] source;

		// Token: 0x040005CB RID: 1483
		[Tooltip("The stored result")]
		[RequiredField]
		public SharedString storeResult;
	}
}
