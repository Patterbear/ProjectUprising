using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityGameObject
{
	// Token: 0x020000C2 RID: 194
	[TaskDescription("Destorys the specified GameObject immediately. Returns Success.")]
	[TaskCategory("Basic/GameObject")]
	public class DestroyImmediate : Action
	{
		// Token: 0x06000431 RID: 1073 RVA: 0x0000EB58 File Offset: 0x0000CD58
		public override TaskStatus OnUpdate()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			UnityEngine.Object.DestroyImmediate(defaultGameObject);
			return TaskStatus.Success;
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0000EB80 File Offset: 0x0000CD80
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x040002C7 RID: 711
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;
	}
}
