using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x02000084 RID: 132
	[TaskCategory("Basic/AudioSource")]
	[TaskDescription("Plays the audio clip. Returns Success.")]
	public class Play : Action
	{
		// Token: 0x06000342 RID: 834 RVA: 0x0000C540 File Offset: 0x0000A740
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0000C584 File Offset: 0x0000A784
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.audioSource.Play();
			return TaskStatus.Success;
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0000C5B0 File Offset: 0x0000A7B0
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x040001E7 RID: 487
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040001E8 RID: 488
		private AudioSource audioSource;

		// Token: 0x040001E9 RID: 489
		private GameObject prevGameObject;
	}
}
