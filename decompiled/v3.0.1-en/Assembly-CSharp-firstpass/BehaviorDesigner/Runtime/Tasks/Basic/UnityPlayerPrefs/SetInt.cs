using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityPlayerPrefs
{
	// Token: 0x02000136 RID: 310
	[TaskDescription("Sets the value with the specified key from the PlayerPrefs.")]
	[TaskCategory("Basic/PlayerPrefs")]
	public class SetInt : Action
	{
		// Token: 0x060005AB RID: 1451 RVA: 0x000129BC File Offset: 0x00010BBC
		public override TaskStatus OnUpdate()
		{
			PlayerPrefs.SetInt(this.key.Value, this.value.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x000129DC File Offset: 0x00010BDC
		public override void OnReset()
		{
			this.key = string.Empty;
			this.value = 0;
		}

		// Token: 0x04000446 RID: 1094
		[Tooltip("The key to store")]
		public SharedString key;

		// Token: 0x04000447 RID: 1095
		[Tooltip("The value to set")]
		public SharedInt value;
	}
}
