using System;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x02000199 RID: 409
	public class BehaviorDelay : BehaviorDesigner.Runtime.Tasks.Action
	{
		// Token: 0x06000F32 RID: 3890 RVA: 0x000806EC File Offset: 0x0007E8EC
		public override void OnStart()
		{
			base.OnStart();
			this._framesToDelay = this._sharedFramesToDelay.Value;
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x00080708 File Offset: 0x0007E908
		public override TaskStatus OnUpdate()
		{
			if (this._framesToDelay > 0)
			{
				this._framesToDelay--;
				this._sharedFramesToDelay.Value = this._framesToDelay;
				return TaskStatus.Running;
			}
			return TaskStatus.Success;
		}

		// Token: 0x04000C09 RID: 3081
		private int _framesToDelay;

		// Token: 0x04000C0A RID: 3082
		[SerializeField]
		private SharedInt _sharedFramesToDelay;
	}
}
