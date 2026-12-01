using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityGameObject
{
	// Token: 0x020000C1 RID: 193
	[TaskCategory("Basic/GameObject")]
	[TaskDescription("Destorys the specified GameObject. Returns Success.")]
	public class Destroy : Action
	{
		// Token: 0x0600042E RID: 1070 RVA: 0x0000EAF4 File Offset: 0x0000CCF4
		public override TaskStatus OnUpdate()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (this.time == 0f)
			{
				UnityEngine.Object.Destroy(defaultGameObject);
			}
			else
			{
				UnityEngine.Object.Destroy(defaultGameObject, this.time);
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0000EB3C File Offset: 0x0000CD3C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.time = 0f;
		}

		// Token: 0x040002C5 RID: 709
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040002C6 RID: 710
		[Tooltip("Time to destroy the GameObject in")]
		public float time;
	}
}
