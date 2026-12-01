using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRenderer
{
	// Token: 0x02000143 RID: 323
	[TaskDescription("Returns Success if the Renderer is visible, otherwise Failure.")]
	[TaskCategory("Basic/Renderer")]
	public class IsVisible : Conditional
	{
		// Token: 0x060005D2 RID: 1490 RVA: 0x00012EDC File Offset: 0x000110DC
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.renderer = defaultGameObject.GetComponent<Renderer>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00012F20 File Offset: 0x00011120
		public override TaskStatus OnUpdate()
		{
			if (this.renderer == null)
			{
				Debug.LogWarning("Renderer is null");
				return TaskStatus.Failure;
			}
			return (!this.renderer.isVisible) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00012F64 File Offset: 0x00011164
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0400046A RID: 1130
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400046B RID: 1131
		private Renderer renderer;

		// Token: 0x0400046C RID: 1132
		private GameObject prevGameObject;
	}
}
