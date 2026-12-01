using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x02000123 RID: 291
	[TaskCategory("Basic/ParticleSystem")]
	[TaskDescription("Sets the start size of the Particle System.")]
	public class SetStartSize : Action
	{
		// Token: 0x0600056F RID: 1391 RVA: 0x00011C50 File Offset: 0x0000FE50
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x00011C94 File Offset: 0x0000FE94
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			this.particleSystem.startSize = this.startSize.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x00011CD8 File Offset: 0x0000FED8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.startSize = 0f;
		}

		// Token: 0x040003F6 RID: 1014
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040003F7 RID: 1015
		[Tooltip("The start size of the ParticleSystem")]
		public SharedFloat startSize;

		// Token: 0x040003F8 RID: 1016
		private ParticleSystem particleSystem;

		// Token: 0x040003F9 RID: 1017
		private GameObject prevGameObject;
	}
}
