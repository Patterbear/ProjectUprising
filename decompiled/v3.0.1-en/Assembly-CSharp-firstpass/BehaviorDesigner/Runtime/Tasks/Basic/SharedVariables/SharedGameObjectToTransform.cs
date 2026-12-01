using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x020001A2 RID: 418
	[TaskDescription("Gets the Transform from the GameObject. Returns Success.")]
	[TaskCategory("Basic/SharedVariable")]
	public class SharedGameObjectToTransform : Action
	{
		// Token: 0x0600072E RID: 1838 RVA: 0x000165CC File Offset: 0x000147CC
		public override TaskStatus OnUpdate()
		{
			if (this.sharedGameObject.Value == null)
			{
				return TaskStatus.Failure;
			}
			this.sharedTransform.Value = this.sharedGameObject.Value.GetComponent<Transform>();
			return TaskStatus.Success;
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x00016610 File Offset: 0x00014810
		public override void OnReset()
		{
			this.sharedGameObject = null;
			this.sharedTransform = null;
		}

		// Token: 0x040005A7 RID: 1447
		[Tooltip("The GameObject to get the Transform of")]
		public SharedGameObject sharedGameObject;

		// Token: 0x040005A8 RID: 1448
		[Tooltip("The Transform to set")]
		[RequiredField]
		public SharedTransform sharedTransform;
	}
}
