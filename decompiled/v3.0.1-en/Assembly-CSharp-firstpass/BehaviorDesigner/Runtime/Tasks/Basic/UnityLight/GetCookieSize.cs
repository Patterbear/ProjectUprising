using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityLight
{
	// Token: 0x020000DC RID: 220
	[TaskDescription("Stores the light's cookie size.")]
	[TaskCategory("Basic/Light")]
	public class GetCookieSize : Action
	{
		// Token: 0x06000480 RID: 1152 RVA: 0x0000F418 File Offset: 0x0000D618
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x0000F45C File Offset: 0x0000D65C
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning("Light is null");
				return TaskStatus.Failure;
			}
			this.storeValue = this.light.cookieSize;
			return TaskStatus.Success;
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x0000F4A0 File Offset: 0x0000D6A0
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x040002FA RID: 762
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040002FB RID: 763
		[Tooltip("The size to store")]
		[RequiredField]
		public SharedFloat storeValue;

		// Token: 0x040002FC RID: 764
		private Light light;

		// Token: 0x040002FD RID: 765
		private GameObject prevGameObject;
	}
}
