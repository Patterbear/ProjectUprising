using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityPlayerPrefs
{
	// Token: 0x02000133 RID: 307
	[TaskDescription("Retruns success if the specified key exists.")]
	[TaskCategory("Basic/PlayerPrefs")]
	public class HasKey : Conditional
	{
		// Token: 0x060005A3 RID: 1443 RVA: 0x00012918 File Offset: 0x00010B18
		public override TaskStatus OnUpdate()
		{
			return (!PlayerPrefs.HasKey(this.key.Value)) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x00012938 File Offset: 0x00010B38
		public override void OnReset()
		{
			this.key = string.Empty;
		}

		// Token: 0x04000443 RID: 1091
		[Tooltip("The key to check")]
		public SharedString key;
	}
}
