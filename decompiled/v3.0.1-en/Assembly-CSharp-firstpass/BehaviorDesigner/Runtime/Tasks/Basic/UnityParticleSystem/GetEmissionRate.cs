using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x0200010B RID: 267
	[TaskCategory("Basic/ParticleSystem")]
	[TaskDescription("Stores the emission rate of the Particle System.")]
	public class GetEmissionRate : Action
	{
		// Token: 0x0600050F RID: 1295 RVA: 0x00010CAC File Offset: 0x0000EEAC
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x00010CF0 File Offset: 0x0000EEF0
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			this.storeResult.Value = this.particleSystem.emission.rate.constantMax;
			return TaskStatus.Success;
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00010D44 File Offset: 0x0000EF44
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeResult = 0f;
		}

		// Token: 0x0400039C RID: 924
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400039D RID: 925
		[Tooltip("The emission rate of the ParticleSystem")]
		[RequiredField]
		public SharedFloat storeResult;

		// Token: 0x0400039E RID: 926
		private ParticleSystem particleSystem;

		// Token: 0x0400039F RID: 927
		private GameObject prevGameObject;
	}
}
