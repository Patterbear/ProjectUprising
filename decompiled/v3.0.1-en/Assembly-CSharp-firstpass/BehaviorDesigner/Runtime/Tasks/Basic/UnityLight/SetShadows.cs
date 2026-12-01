using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityLight
{
	// Token: 0x020000EA RID: 234
	[TaskCategory("Basic/Light")]
	[TaskDescription("Sets the shadow type of the light.")]
	public class SetShadows : Action
	{
		// Token: 0x060004B8 RID: 1208 RVA: 0x0000FD60 File Offset: 0x0000DF60
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x0000FDA4 File Offset: 0x0000DFA4
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning("Light is null");
				return TaskStatus.Failure;
			}
			this.light.shadows = this.shadows;
			return TaskStatus.Success;
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0000FDD8 File Offset: 0x0000DFD8
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x04000332 RID: 818
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000333 RID: 819
		[Tooltip("The shadow type to set")]
		public LightShadows shadows;

		// Token: 0x04000334 RID: 820
		private Light light;

		// Token: 0x04000335 RID: 821
		private GameObject prevGameObject;
	}
}
