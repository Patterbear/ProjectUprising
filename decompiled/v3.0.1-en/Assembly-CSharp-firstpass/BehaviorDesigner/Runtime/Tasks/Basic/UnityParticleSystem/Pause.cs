using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x02000117 RID: 279
	[TaskDescription("Pause the Particle System.")]
	[TaskCategory("Basic/ParticleSystem")]
	public class Pause : Action
	{
		// Token: 0x0600053F RID: 1343 RVA: 0x00011474 File Offset: 0x0000F674
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x000114B8 File Offset: 0x0000F6B8
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			this.particleSystem.Pause();
			return TaskStatus.Success;
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x000114E4 File Offset: 0x0000F6E4
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x040003C8 RID: 968
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040003C9 RID: 969
		private ParticleSystem particleSystem;

		// Token: 0x040003CA RID: 970
		private GameObject prevGameObject;
	}
}
