using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x02000085 RID: 133
	[TaskCategory("Basic/AudioSource")]
	[TaskDescription("Plays the audio clip with a delay specified in seconds. Returns Success.")]
	public class PlayDelayed : Action
	{
		// Token: 0x06000346 RID: 838 RVA: 0x0000C5C4 File Offset: 0x0000A7C4
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0000C608 File Offset: 0x0000A808
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.audioSource.PlayDelayed(this.delay);
			return TaskStatus.Success;
		}

		// Token: 0x06000348 RID: 840 RVA: 0x0000C63C File Offset: 0x0000A83C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.delay = 0f;
		}

		// Token: 0x040001EA RID: 490
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040001EB RID: 491
		[Tooltip("Delay time specified in seconds")]
		private float delay;

		// Token: 0x040001EC RID: 492
		private AudioSource audioSource;

		// Token: 0x040001ED RID: 493
		private GameObject prevGameObject;
	}
}
