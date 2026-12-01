using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityPlayerPrefs
{
	// Token: 0x0200012E RID: 302
	[TaskDescription("Deletes all entries from the PlayerPrefs.")]
	[TaskCategory("Basic/PlayerPrefs")]
	public class DeleteAll : Action
	{
		// Token: 0x06000595 RID: 1429 RVA: 0x00012784 File Offset: 0x00010984
		public override TaskStatus OnUpdate()
		{
			PlayerPrefs.DeleteAll();
			return TaskStatus.Success;
		}
	}
}
