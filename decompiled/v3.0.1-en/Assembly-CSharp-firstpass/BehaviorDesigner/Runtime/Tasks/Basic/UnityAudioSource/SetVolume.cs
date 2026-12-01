using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x02000097 RID: 151
	[TaskCategory("Basic/AudioSource")]
	[TaskDescription("Sets the volume value of the AudioSource. Returns Success.")]
	public class SetVolume : Action
	{
		// Token: 0x0600038E RID: 910 RVA: 0x0000D14C File Offset: 0x0000B34C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0000D190 File Offset: 0x0000B390
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.audioSource.volume = this.volume.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0000D1D4 File Offset: 0x0000B3D4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.volume = 1f;
		}

		// Token: 0x04000233 RID: 563
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000234 RID: 564
		[Tooltip("The volume value of the AudioSource")]
		public SharedFloat volume;

		// Token: 0x04000235 RID: 565
		private AudioSource audioSource;

		// Token: 0x04000236 RID: 566
		private GameObject prevGameObject;
	}
}
