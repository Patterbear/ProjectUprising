using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x0200011E RID: 286
	[TaskCategory("Basic/ParticleSystem")]
	[TaskDescription("Sets the playback speed of the Particle System.")]
	public class SetPlaybackSpeed : Action
	{
		// Token: 0x0600055B RID: 1371 RVA: 0x000118F4 File Offset: 0x0000FAF4
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x00011938 File Offset: 0x0000FB38
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			this.particleSystem.playbackSpeed = this.playbackSpeed.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x0001197C File Offset: 0x0000FB7C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.playbackSpeed = 1f;
		}

		// Token: 0x040003E2 RID: 994
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040003E3 RID: 995
		[Tooltip("The playback speed of the ParticleSystem")]
		public SharedFloat playbackSpeed = 1f;

		// Token: 0x040003E4 RID: 996
		private ParticleSystem particleSystem;

		// Token: 0x040003E5 RID: 997
		private GameObject prevGameObject;
	}
}
