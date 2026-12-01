using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityPlayerPrefs
{
	// Token: 0x02000135 RID: 309
	[TaskCategory("Basic/PlayerPrefs")]
	[TaskDescription("Sets the value with the specified key from the PlayerPrefs.")]
	public class SetFloat : Action
	{
		// Token: 0x060005A8 RID: 1448 RVA: 0x00012964 File Offset: 0x00010B64
		public override TaskStatus OnUpdate()
		{
			PlayerPrefs.SetFloat(this.key.Value, this.value.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x00012984 File Offset: 0x00010B84
		public override void OnReset()
		{
			this.key = string.Empty;
			this.value = 0f;
		}

		// Token: 0x04000444 RID: 1092
		[Tooltip("The key to store")]
		public SharedString key;

		// Token: 0x04000445 RID: 1093
		[Tooltip("The value to set")]
		public SharedFloat value;
	}
}
