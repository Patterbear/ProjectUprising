using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityLight
{
	// Token: 0x020000DF RID: 223
	[TaskCategory("Basic/Light")]
	[TaskDescription("Stores the shadow bias of the light.")]
	public class GetShadowBias : Action
	{
		// Token: 0x0600048C RID: 1164 RVA: 0x0000F61C File Offset: 0x0000D81C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x0000F660 File Offset: 0x0000D860
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning("Light is null");
				return TaskStatus.Failure;
			}
			this.storeValue = this.light.shadowBias;
			return TaskStatus.Success;
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x0000F6A4 File Offset: 0x0000D8A4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x04000306 RID: 774
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000307 RID: 775
		[RequiredField]
		[Tooltip("The shadow bias to store")]
		public SharedFloat storeValue;

		// Token: 0x04000308 RID: 776
		private Light light;

		// Token: 0x04000309 RID: 777
		private GameObject prevGameObject;
	}
}
