using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityLight
{
	// Token: 0x020000E7 RID: 231
	[TaskCategory("Basic/Light")]
	[TaskDescription("Sets the range of the light.")]
	public class SetRange : Action
	{
		// Token: 0x060004AC RID: 1196 RVA: 0x0000FB5C File Offset: 0x0000DD5C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x0000FBA0 File Offset: 0x0000DDA0
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning("Light is null");
				return TaskStatus.Failure;
			}
			this.light.range = this.range.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x0000FBE4 File Offset: 0x0000DDE4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.range = 0f;
		}

		// Token: 0x04000326 RID: 806
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000327 RID: 807
		[Tooltip("The range to set")]
		public SharedFloat range;

		// Token: 0x04000328 RID: 808
		private Light light;

		// Token: 0x04000329 RID: 809
		private GameObject prevGameObject;
	}
}
