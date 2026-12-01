using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x02000111 RID: 273
	[TaskCategory("Basic/ParticleSystem")]
	[TaskDescription("Stores the playback speed of the Particle System.")]
	public class GetPlaybackSpeed : Action
	{
		// Token: 0x06000527 RID: 1319 RVA: 0x000110AC File Offset: 0x0000F2AC
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x000110F0 File Offset: 0x0000F2F0
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			this.storeResult.Value = this.particleSystem.playbackSpeed;
			return TaskStatus.Success;
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x00011134 File Offset: 0x0000F334
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeResult = 0f;
		}

		// Token: 0x040003B4 RID: 948
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040003B5 RID: 949
		[Tooltip("The playback speed of the ParticleSystem")]
		[RequiredField]
		public SharedFloat storeResult;

		// Token: 0x040003B6 RID: 950
		private ParticleSystem particleSystem;

		// Token: 0x040003B7 RID: 951
		private GameObject prevGameObject;
	}
}
