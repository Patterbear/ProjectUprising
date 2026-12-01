using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityPlayerPrefs
{
	// Token: 0x02000137 RID: 311
	[TaskDescription("Sets the value with the specified key from the PlayerPrefs.")]
	[TaskCategory("Basic/PlayerPrefs")]
	public class SetString : Action
	{
		// Token: 0x060005AE RID: 1454 RVA: 0x00012A04 File Offset: 0x00010C04
		public override TaskStatus OnUpdate()
		{
			PlayerPrefs.SetString(this.key.Value, this.value.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x00012A24 File Offset: 0x00010C24
		public override void OnReset()
		{
			this.key = string.Empty;
			this.value = string.Empty;
		}

		// Token: 0x04000448 RID: 1096
		[Tooltip("The key to store")]
		public SharedString key;

		// Token: 0x04000449 RID: 1097
		[Tooltip("The value to set")]
		public SharedString value;
	}
}
