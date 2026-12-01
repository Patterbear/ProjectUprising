using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityLight
{
	// Token: 0x020000E5 RID: 229
	[TaskDescription("Sets the culling mask of the light.")]
	[TaskCategory("Basic/Light")]
	public class SetCullingMask : Action
	{
		// Token: 0x060004A4 RID: 1188 RVA: 0x0000FA08 File Offset: 0x0000DC08
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x0000FA4C File Offset: 0x0000DC4C
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning("Light is null");
				return TaskStatus.Failure;
			}
			this.light.cullingMask = this.cullingMask.value;
			return TaskStatus.Success;
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x0000FA90 File Offset: 0x0000DC90
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.cullingMask = -1;
		}

		// Token: 0x0400031E RID: 798
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400031F RID: 799
		[Tooltip("The culling mask to set")]
		public LayerMask cullingMask;

		// Token: 0x04000320 RID: 800
		private Light light;

		// Token: 0x04000321 RID: 801
		private GameObject prevGameObject;
	}
}
