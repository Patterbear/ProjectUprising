using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x0200011D RID: 285
	[TaskCategory("Basic/ParticleSystem")]
	[TaskDescription("Sets the max particles of the Particle System.")]
	public class SetMaxParticles : Action
	{
		// Token: 0x06000557 RID: 1367 RVA: 0x0001183C File Offset: 0x0000FA3C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x00011880 File Offset: 0x0000FA80
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			this.particleSystem.maxParticles = this.maxParticles.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x000118C4 File Offset: 0x0000FAC4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.maxParticles = 0;
		}

		// Token: 0x040003DE RID: 990
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040003DF RID: 991
		[Tooltip("The max particles of the ParticleSystem")]
		public SharedInt maxParticles;

		// Token: 0x040003E0 RID: 992
		private ParticleSystem particleSystem;

		// Token: 0x040003E1 RID: 993
		private GameObject prevGameObject;
	}
}
