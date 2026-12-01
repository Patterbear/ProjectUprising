using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x02000127 RID: 295
	[TaskDescription("Stop the Particle System.")]
	[TaskCategory("Basic/ParticleSystem")]
	public class Stop : Action
	{
		// Token: 0x0600057F RID: 1407 RVA: 0x00011F00 File Offset: 0x00010100
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x00011F44 File Offset: 0x00010144
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			this.particleSystem.Stop();
			return TaskStatus.Success;
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00011F70 File Offset: 0x00010170
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x04000406 RID: 1030
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000407 RID: 1031
		private ParticleSystem particleSystem;

		// Token: 0x04000408 RID: 1032
		private GameObject prevGameObject;
	}
}
