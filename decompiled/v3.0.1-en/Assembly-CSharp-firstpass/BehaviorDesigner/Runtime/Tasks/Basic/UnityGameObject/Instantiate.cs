using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityGameObject
{
	// Token: 0x020000C8 RID: 200
	[TaskCategory("Basic/GameObject")]
	[TaskDescription("Instantiates a new GameObject. Returns Success.")]
	public class Instantiate : Action
	{
		// Token: 0x06000443 RID: 1091 RVA: 0x0000ED4C File Offset: 0x0000CF4C
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = (UnityEngine.Object.Instantiate(this.targetGameObject.Value, this.position.Value, this.rotation.Value) as GameObject);
			return TaskStatus.Success;
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x0000ED90 File Offset: 0x0000CF90
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
			this.rotation = Quaternion.identity;
		}

		// Token: 0x040002D3 RID: 723
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040002D4 RID: 724
		[Tooltip("The position of the new GameObject")]
		public SharedVector3 position;

		// Token: 0x040002D5 RID: 725
		[Tooltip("The rotation of the new GameObject")]
		public SharedQuaternion rotation = Quaternion.identity;

		// Token: 0x040002D6 RID: 726
		[SharedRequired]
		[Tooltip("The instantiated GameObject")]
		public SharedGameObject storeResult;
	}
}
