using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x02000121 RID: 289
	[TaskDescription("Sets the start lifetime of the Particle System.")]
	[TaskCategory("Basic/ParticleSystem")]
	public class SetStartLifetime : Action
	{
		// Token: 0x06000567 RID: 1383 RVA: 0x00011AF8 File Offset: 0x0000FCF8
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x00011B3C File Offset: 0x0000FD3C
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			this.particleSystem.startLifetime = this.startLifetime.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x00011B80 File Offset: 0x0000FD80
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.startLifetime = 0f;
		}

		// Token: 0x040003EE RID: 1006
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040003EF RID: 1007
		[Tooltip("The start lifetime of the ParticleSystem")]
		public SharedFloat startLifetime;

		// Token: 0x040003F0 RID: 1008
		private ParticleSystem particleSystem;

		// Token: 0x040003F1 RID: 1009
		private GameObject prevGameObject;
	}
}
