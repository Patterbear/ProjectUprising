using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x02000087 RID: 135
	[TaskCategory("Basic/AudioSource")]
	[TaskDescription("Plays the audio clip with a delay specified in seconds. Returns Success.")]
	public class PlayScheduled : Action
	{
		// Token: 0x0600034E RID: 846 RVA: 0x0000C718 File Offset: 0x0000A918
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0000C75C File Offset: 0x0000A95C
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.audioSource.PlayScheduled((double)this.time);
			return TaskStatus.Success;
		}

		// Token: 0x06000350 RID: 848 RVA: 0x0000C79C File Offset: 0x0000A99C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.time = 0f;
		}

		// Token: 0x040001F3 RID: 499
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040001F4 RID: 500
		[Tooltip("Time in seconds on the absolute time-line that AudioSettings.dspTime refers to for when the sound should start playing")]
		private float time;

		// Token: 0x040001F5 RID: 501
		private AudioSource audioSource;

		// Token: 0x040001F6 RID: 502
		private GameObject prevGameObject;
	}
}
