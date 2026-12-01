using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x02000088 RID: 136
	[TaskCategory("Basic/AudioSource")]
	[TaskDescription("Sets the clip value of the AudioSource. Returns Success.")]
	public class SetAudioClip : Action
	{
		// Token: 0x06000352 RID: 850 RVA: 0x0000C7B8 File Offset: 0x0000A9B8
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0000C7FC File Offset: 0x0000A9FC
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.audioSource.clip = this.audioClip;
			return TaskStatus.Success;
		}

		// Token: 0x06000354 RID: 852 RVA: 0x0000C830 File Offset: 0x0000AA30
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.audioClip = null;
		}

		// Token: 0x040001F7 RID: 503
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040001F8 RID: 504
		[Tooltip("The AudioSource clip")]
		public AudioClip audioClip;

		// Token: 0x040001F9 RID: 505
		private AudioSource audioSource;

		// Token: 0x040001FA RID: 506
		private GameObject prevGameObject;
	}
}
