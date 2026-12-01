using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x02000113 RID: 275
	[TaskCategory("Basic/ParticleSystem")]
	[TaskDescription("Is the Particle System alive?")]
	public class IsAlive : Conditional
	{
		// Token: 0x0600052F RID: 1327 RVA: 0x00011204 File Offset: 0x0000F404
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x00011248 File Offset: 0x0000F448
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			return (!this.particleSystem.IsAlive()) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x0001128C File Offset: 0x0000F48C
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x040003BC RID: 956
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040003BD RID: 957
		private ParticleSystem particleSystem;

		// Token: 0x040003BE RID: 958
		private GameObject prevGameObject;
	}
}
