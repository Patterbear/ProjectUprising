using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityGameObject
{
	// Token: 0x020000C3 RID: 195
	[TaskCategory("Basic/GameObject")]
	[TaskDescription("Finds a GameObject by name. Returns Success.")]
	public class Find : Action
	{
		// Token: 0x06000434 RID: 1076 RVA: 0x0000EB94 File Offset: 0x0000CD94
		public override TaskStatus OnUpdate()
		{
			this.storeValue.Value = GameObject.Find(this.gameObjectName.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0000EBB4 File Offset: 0x0000CDB4
		public override void OnReset()
		{
			this.gameObjectName = null;
			this.storeValue = null;
		}

		// Token: 0x040002C8 RID: 712
		[Tooltip("The GameObject name to find")]
		public SharedString gameObjectName;

		// Token: 0x040002C9 RID: 713
		[RequiredField]
		[Tooltip("The object found by name")]
		public SharedGameObject storeValue;
	}
}
