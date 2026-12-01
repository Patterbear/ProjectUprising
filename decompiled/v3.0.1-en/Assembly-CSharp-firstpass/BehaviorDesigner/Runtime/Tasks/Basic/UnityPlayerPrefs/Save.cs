using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityPlayerPrefs
{
	// Token: 0x02000134 RID: 308
	[TaskDescription("Saves the PlayerPrefs.")]
	[TaskCategory("Basic/PlayerPrefs")]
	public class Save : Action
	{
		// Token: 0x060005A6 RID: 1446 RVA: 0x00012954 File Offset: 0x00010B54
		public override TaskStatus OnUpdate()
		{
			PlayerPrefs.Save();
			return TaskStatus.Success;
		}
	}
}
