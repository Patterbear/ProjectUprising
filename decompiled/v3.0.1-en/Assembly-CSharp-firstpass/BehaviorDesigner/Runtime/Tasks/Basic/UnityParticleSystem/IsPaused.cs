using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x02000114 RID: 276
	[TaskCategory("Basic/ParticleSystem")]
	[TaskDescription("Is the Particle System paused?")]
	public class IsPaused : Conditional
	{
		// Token: 0x06000533 RID: 1331 RVA: 0x000112A0 File Offset: 0x0000F4A0
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x000112E4 File Offset: 0x0000F4E4
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			return (!this.particleSystem.isPaused) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x00011328 File Offset: 0x0000F528
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x040003BF RID: 959
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040003C0 RID: 960
		private ParticleSystem particleSystem;

		// Token: 0x040003C1 RID: 961
		private GameObject prevGameObject;
	}
}
