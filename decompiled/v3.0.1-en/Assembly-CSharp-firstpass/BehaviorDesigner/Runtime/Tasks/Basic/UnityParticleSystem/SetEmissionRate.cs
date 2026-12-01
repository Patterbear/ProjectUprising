using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x02000119 RID: 281
	[TaskDescription("Sets the emission rate of the Particle System.")]
	[TaskCategory("Basic/ParticleSystem")]
	public class SetEmissionRate : Action
	{
		// Token: 0x06000547 RID: 1351 RVA: 0x0001157C File Offset: 0x0000F77C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x000115C0 File Offset: 0x0000F7C0
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			this.particleSystem.emission.rate.constantMax = this.emissionRate.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x00011614 File Offset: 0x0000F814
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.emissionRate = 0f;
		}

		// Token: 0x040003CE RID: 974
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040003CF RID: 975
		[Tooltip("The emission rate of the ParticleSystem")]
		public SharedFloat emissionRate;

		// Token: 0x040003D0 RID: 976
		private ParticleSystem particleSystem;

		// Token: 0x040003D1 RID: 977
		private GameObject prevGameObject;
	}
}
