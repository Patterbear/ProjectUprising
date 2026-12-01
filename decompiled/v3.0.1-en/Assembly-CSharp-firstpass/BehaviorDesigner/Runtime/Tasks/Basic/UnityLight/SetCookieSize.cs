using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityLight
{
	// Token: 0x020000E4 RID: 228
	[TaskCategory("Basic/Light")]
	[TaskDescription("Sets the light's cookie size.")]
	public class SetCookieSize : Action
	{
		// Token: 0x060004A0 RID: 1184 RVA: 0x0000F95C File Offset: 0x0000DB5C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x0000F9A0 File Offset: 0x0000DBA0
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning("Light is null");
				return TaskStatus.Failure;
			}
			this.light.cookieSize = this.cookieSize.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x0000F9E4 File Offset: 0x0000DBE4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.cookieSize = 0f;
		}

		// Token: 0x0400031A RID: 794
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400031B RID: 795
		[Tooltip("The size to set")]
		public SharedFloat cookieSize;

		// Token: 0x0400031C RID: 796
		private Light light;

		// Token: 0x0400031D RID: 797
		private GameObject prevGameObject;
	}
}
