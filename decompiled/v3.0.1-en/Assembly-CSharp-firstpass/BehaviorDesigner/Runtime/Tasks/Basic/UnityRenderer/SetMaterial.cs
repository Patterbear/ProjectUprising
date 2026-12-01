using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRenderer
{
	// Token: 0x02000144 RID: 324
	[TaskDescription("Sets the material on the Renderer.")]
	[TaskCategory("Basic/Renderer")]
	public class SetMaterial : Action
	{
		// Token: 0x060005D6 RID: 1494 RVA: 0x00012F78 File Offset: 0x00011178
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.renderer = defaultGameObject.GetComponent<Renderer>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x00012FBC File Offset: 0x000111BC
		public override TaskStatus OnUpdate()
		{
			if (this.renderer == null)
			{
				Debug.LogWarning("Renderer is null");
				return TaskStatus.Failure;
			}
			this.renderer.material = this.material.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00013000 File Offset: 0x00011200
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.material = null;
		}

		// Token: 0x0400046D RID: 1133
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400046E RID: 1134
		[Tooltip("The material to set")]
		public SharedMaterial material;

		// Token: 0x0400046F RID: 1135
		private Renderer renderer;

		// Token: 0x04000470 RID: 1136
		private GameObject prevGameObject;
	}
}
