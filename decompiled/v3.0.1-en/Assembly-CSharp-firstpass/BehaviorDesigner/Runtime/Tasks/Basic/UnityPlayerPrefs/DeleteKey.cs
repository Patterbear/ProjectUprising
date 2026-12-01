using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityPlayerPrefs
{
	// Token: 0x0200012F RID: 303
	[TaskCategory("Basic/PlayerPrefs")]
	[TaskDescription("Deletes the specified key from the PlayerPrefs.")]
	public class DeleteKey : Action
	{
		// Token: 0x06000597 RID: 1431 RVA: 0x00012794 File Offset: 0x00010994
		public override TaskStatus OnUpdate()
		{
			PlayerPrefs.DeleteKey(this.key.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x000127A8 File Offset: 0x000109A8
		public override void OnReset()
		{
			this.key = string.Empty;
		}

		// Token: 0x04000439 RID: 1081
		[Tooltip("The key to delete")]
		public SharedString key;
	}
}
