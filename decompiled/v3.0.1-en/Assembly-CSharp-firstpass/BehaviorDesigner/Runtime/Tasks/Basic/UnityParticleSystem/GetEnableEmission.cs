using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x0200010C RID: 268
	[TaskDescription("Stores if the Particle System is emitting particles.")]
	[TaskCategory("Basic/ParticleSystem")]
	public class GetEnableEmission : Action
	{
		// Token: 0x06000513 RID: 1299 RVA: 0x00010D68 File Offset: 0x0000EF68
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x00010DAC File Offset: 0x0000EFAC
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			this.storeResult.Value = this.particleSystem.emission.enabled;
			return TaskStatus.Success;
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00010DF8 File Offset: 0x0000EFF8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeResult = false;
		}

		// Token: 0x040003A0 RID: 928
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040003A1 RID: 929
		[RequiredField]
		[Tooltip("Is the Particle System emitting particles?")]
		public SharedBool storeResult;

		// Token: 0x040003A2 RID: 930
		private ParticleSystem particleSystem;

		// Token: 0x040003A3 RID: 931
		private GameObject prevGameObject;
	}
}
