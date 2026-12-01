using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityPlayerPrefs
{
	// Token: 0x02000130 RID: 304
	[TaskDescription("Stores the value with the specified key from the PlayerPrefs.")]
	[TaskCategory("Basic/PlayerPrefs")]
	public class GetFloat : Action
	{
		// Token: 0x0600059A RID: 1434 RVA: 0x000127C4 File Offset: 0x000109C4
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = PlayerPrefs.GetFloat(this.key.Value, this.defaultValue.Value);
			return TaskStatus.Success;
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x000127F0 File Offset: 0x000109F0
		public override void OnReset()
		{
			this.key = string.Empty;
			this.defaultValue = 0f;
			this.storeResult = 0f;
		}

		// Token: 0x0400043A RID: 1082
		[Tooltip("The key to store")]
		public SharedString key;

		// Token: 0x0400043B RID: 1083
		[Tooltip("The default value")]
		public SharedFloat defaultValue;

		// Token: 0x0400043C RID: 1084
		[RequiredField]
		[Tooltip("The value retrieved from the PlayerPrefs")]
		public SharedFloat storeResult;
	}
}
