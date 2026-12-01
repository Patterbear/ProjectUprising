using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x02000110 RID: 272
	[TaskDescription("Stores the particle count of the Particle System.")]
	[TaskCategory("Basic/ParticleSystem")]
	public class GetParticleCount : Action
	{
		// Token: 0x06000523 RID: 1315 RVA: 0x0001100C File Offset: 0x0000F20C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x00011050 File Offset: 0x0000F250
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			this.storeResult.Value = (float)this.particleSystem.particleCount;
			return TaskStatus.Success;
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x00011088 File Offset: 0x0000F288
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeResult = 0f;
		}

		// Token: 0x040003B0 RID: 944
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040003B1 RID: 945
		[Tooltip("The particle count of the ParticleSystem")]
		[RequiredField]
		public SharedFloat storeResult;

		// Token: 0x040003B2 RID: 946
		private ParticleSystem particleSystem;

		// Token: 0x040003B3 RID: 947
		private GameObject prevGameObject;
	}
}
