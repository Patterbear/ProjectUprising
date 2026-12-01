using System;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001C3 RID: 451
	public class ConditionShouldDelay : Conditional
	{
		// Token: 0x06000FC5 RID: 4037 RVA: 0x00082984 File Offset: 0x00080B84
		public override void OnAwake()
		{
			base.OnAwake();
			this._sharedNumFramesToDelay.Value = this._numFramesToDelay;
		}

		// Token: 0x06000FC6 RID: 4038 RVA: 0x000829A0 File Offset: 0x00080BA0
		public override void OnStart()
		{
			base.OnStart();
			if (!this._runOnce)
			{
				this._sharedNumFramesToDelay.Value = this._numFramesToDelay;
			}
		}

		// Token: 0x06000FC7 RID: 4039 RVA: 0x000829D0 File Offset: 0x00080BD0
		public override TaskStatus OnUpdate()
		{
			return (this._sharedNumFramesToDelay.Value <= 0) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x04000C80 RID: 3200
		[SerializeField]
		private int _numFramesToDelay;

		// Token: 0x04000C81 RID: 3201
		[SerializeField]
		private SharedInt _sharedNumFramesToDelay;

		// Token: 0x04000C82 RID: 3202
		[SerializeField]
		private bool _runOnce = true;
	}
}
