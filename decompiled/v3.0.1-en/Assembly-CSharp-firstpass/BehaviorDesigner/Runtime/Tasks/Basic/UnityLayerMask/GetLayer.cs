using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityLayerMask
{
	// Token: 0x020000D9 RID: 217
	[TaskDescription("Gets the layer of a GameObject.")]
	[TaskCategory("Basic/LayerMask")]
	public class GetLayer : Action
	{
		// Token: 0x06000476 RID: 1142 RVA: 0x0000F2A4 File Offset: 0x0000D4A4
		public override TaskStatus OnUpdate()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			this.storeResult = LayerMask.LayerToName(defaultGameObject.layer);
			return TaskStatus.Success;
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x0000F2DC File Offset: 0x0000D4DC
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeResult = string.Empty;
		}

		// Token: 0x040002F2 RID: 754
		[Tooltip("The GameObject to set the layer of")]
		public SharedGameObject targetGameObject;

		// Token: 0x040002F3 RID: 755
		[RequiredField]
		[Tooltip("The name of the layer to get")]
		public SharedString storeResult;
	}
}
