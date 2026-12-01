using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x0200010F RID: 271
	[TaskDescription("Stores the max particles of the Particle System.")]
	[TaskCategory("Basic/ParticleSystem")]
	public class GetMaxParticles : Action
	{
		// Token: 0x0600051F RID: 1311 RVA: 0x00010F6C File Offset: 0x0000F16C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x00010FB0 File Offset: 0x0000F1B0
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			this.storeResult.Value = (float)this.particleSystem.maxParticles;
			return TaskStatus.Success;
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x00010FE8 File Offset: 0x0000F1E8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeResult = 0f;
		}

		// Token: 0x040003AC RID: 940
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040003AD RID: 941
		[RequiredField]
		[Tooltip("The max particles of the ParticleSystem")]
		public SharedFloat storeResult;

		// Token: 0x040003AE RID: 942
		private ParticleSystem particleSystem;

		// Token: 0x040003AF RID: 943
		private GameObject prevGameObject;
	}
}
