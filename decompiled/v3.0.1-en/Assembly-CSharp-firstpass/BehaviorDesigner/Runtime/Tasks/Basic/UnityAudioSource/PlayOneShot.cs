using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x02000086 RID: 134
	[TaskCategory("Basic/AudioSource")]
	[TaskDescription("Plays an AudioClip, and scales the AudioSource volume by volumeScale. Returns Success.")]
	public class PlayOneShot : Action
	{
		// Token: 0x0600034A RID: 842 RVA: 0x0000C664 File Offset: 0x0000A864
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0000C6A8 File Offset: 0x0000A8A8
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.audioSource.PlayOneShot((AudioClip)this.clip.Value, this.volumeScale);
			return TaskStatus.Success;
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0000C6F4 File Offset: 0x0000A8F4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.clip = null;
			this.volumeScale = 1f;
		}

		// Token: 0x040001EE RID: 494
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040001EF RID: 495
		[Tooltip("The clip being played")]
		public SharedObject clip;

		// Token: 0x040001F0 RID: 496
		[Tooltip("The scale of the volume (0-1)")]
		private float volumeScale = 1f;

		// Token: 0x040001F1 RID: 497
		private AudioSource audioSource;

		// Token: 0x040001F2 RID: 498
		private GameObject prevGameObject;
	}
}
