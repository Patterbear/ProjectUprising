using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityPlayerPrefs
{
	// Token: 0x02000132 RID: 306
	[TaskDescription("Stores the value with the specified key from the PlayerPrefs.")]
	[TaskCategory("Basic/PlayerPrefs")]
	public class GetString : Action
	{
		// Token: 0x060005A0 RID: 1440 RVA: 0x000128A4 File Offset: 0x00010AA4
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = PlayerPrefs.GetString(this.key.Value, this.defaultValue.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x000128D0 File Offset: 0x00010AD0
		public override void OnReset()
		{
			this.key = string.Empty;
			this.defaultValue = string.Empty;
			this.storeResult = string.Empty;
		}

		// Token: 0x04000440 RID: 1088
		[Tooltip("The key to store")]
		public SharedString key;

		// Token: 0x04000441 RID: 1089
		[Tooltip("The default value")]
		public SharedString defaultValue;

		// Token: 0x04000442 RID: 1090
		[Tooltip("The value retrieved from the PlayerPrefs")]
		[RequiredField]
		public SharedString storeResult;
	}
}
