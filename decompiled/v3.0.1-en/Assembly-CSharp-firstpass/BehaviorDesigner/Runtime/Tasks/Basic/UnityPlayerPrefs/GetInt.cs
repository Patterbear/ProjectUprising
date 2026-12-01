using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityPlayerPrefs
{
	// Token: 0x02000131 RID: 305
	[TaskDescription("Stores the value with the specified key from the PlayerPrefs.")]
	[TaskCategory("Basic/PlayerPrefs")]
	public class GetInt : Action
	{
		// Token: 0x0600059D RID: 1437 RVA: 0x00012838 File Offset: 0x00010A38
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = PlayerPrefs.GetInt(this.key.Value, this.defaultValue.Value);
			return TaskStatus.Success;
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x00012864 File Offset: 0x00010A64
		public override void OnReset()
		{
			this.key = string.Empty;
			this.defaultValue = 0;
			this.storeResult = 0;
		}

		// Token: 0x0400043D RID: 1085
		[Tooltip("The key to store")]
		public SharedString key;

		// Token: 0x0400043E RID: 1086
		[Tooltip("The default value")]
		public SharedInt defaultValue;

		// Token: 0x0400043F RID: 1087
		[RequiredField]
		[Tooltip("The value retrieved from the PlayerPrefs")]
		public SharedInt storeResult;
	}
}
