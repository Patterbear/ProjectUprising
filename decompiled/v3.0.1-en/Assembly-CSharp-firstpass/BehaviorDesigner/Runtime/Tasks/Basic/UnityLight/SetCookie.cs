using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityLight
{
	// Token: 0x020000E3 RID: 227
	[TaskCategory("Basic/Light")]
	[TaskDescription("Sets the cookie of the light.")]
	public class SetCookie : Action
	{
		// Token: 0x0600049C RID: 1180 RVA: 0x0000F8CC File Offset: 0x0000DACC
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x0000F910 File Offset: 0x0000DB10
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning("Light is null");
				return TaskStatus.Failure;
			}
			this.light.cookie = this.cookie;
			return TaskStatus.Success;
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x0000F944 File Offset: 0x0000DB44
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.cookie = null;
		}

		// Token: 0x04000316 RID: 790
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000317 RID: 791
		[Tooltip("The cookie to set")]
		public Texture2D cookie;

		// Token: 0x04000318 RID: 792
		private Light light;

		// Token: 0x04000319 RID: 793
		private GameObject prevGameObject;
	}
}
