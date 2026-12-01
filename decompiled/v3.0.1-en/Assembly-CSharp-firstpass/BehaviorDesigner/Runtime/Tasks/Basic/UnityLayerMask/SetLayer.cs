using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityLayerMask
{
	// Token: 0x020000DA RID: 218
	[TaskDescription("Sets the layer of a GameObject.")]
	[TaskCategory("Basic/LayerMask")]
	public class SetLayer : Action
	{
		// Token: 0x06000479 RID: 1145 RVA: 0x0000F310 File Offset: 0x0000D510
		public override TaskStatus OnUpdate()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			defaultGameObject.layer = LayerMask.NameToLayer(this.layerName.Value);
			return TaskStatus.Success;
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x0000F348 File Offset: 0x0000D548
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.layerName = "Default";
		}

		// Token: 0x040002F4 RID: 756
		[Tooltip("The GameObject to set the layer of")]
		public SharedGameObject targetGameObject;

		// Token: 0x040002F5 RID: 757
		[Tooltip("The name of the layer to set")]
		public SharedString layerName = "Default";
	}
}
