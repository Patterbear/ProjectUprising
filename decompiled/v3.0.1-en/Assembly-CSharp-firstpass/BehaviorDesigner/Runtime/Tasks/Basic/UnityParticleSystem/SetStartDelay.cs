using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x02000120 RID: 288
	[TaskDescription("Sets the start delay of the Particle System.")]
	[TaskCategory("Basic/ParticleSystem")]
	public class SetStartDelay : Action
	{
		// Token: 0x06000563 RID: 1379 RVA: 0x00011A4C File Offset: 0x0000FC4C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x00011A90 File Offset: 0x0000FC90
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			this.particleSystem.startDelay = this.startDelay.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x00011AD4 File Offset: 0x0000FCD4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.startDelay = 0f;
		}

		// Token: 0x040003EA RID: 1002
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040003EB RID: 1003
		[Tooltip("The start delay of the ParticleSystem")]
		public SharedFloat startDelay;

		// Token: 0x040003EC RID: 1004
		private ParticleSystem particleSystem;

		// Token: 0x040003ED RID: 1005
		private GameObject prevGameObject;
	}
}
