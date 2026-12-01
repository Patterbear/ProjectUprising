using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityLight
{
	// Token: 0x020000E0 RID: 224
	[TaskDescription("Stores the color of the light.")]
	[TaskCategory("Basic/Light")]
	public class GetShadowStrength : Action
	{
		// Token: 0x06000490 RID: 1168 RVA: 0x0000F6C8 File Offset: 0x0000D8C8
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x0000F70C File Offset: 0x0000D90C
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning("Light is null");
				return TaskStatus.Failure;
			}
			this.storeValue = this.light.shadowStrength;
			return TaskStatus.Success;
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x0000F750 File Offset: 0x0000D950
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x0400030A RID: 778
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400030B RID: 779
		[RequiredField]
		[Tooltip("The color to store")]
		public SharedFloat storeValue;

		// Token: 0x0400030C RID: 780
		private Light light;

		// Token: 0x0400030D RID: 781
		private GameObject prevGameObject;
	}
}
