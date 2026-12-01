using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x02000083 RID: 131
	[TaskCategory("Basic/AudioSource")]
	[TaskDescription("Pauses the audio clip. Returns Success.")]
	public class Pause : Action
	{
		// Token: 0x0600033E RID: 830 RVA: 0x0000C4BC File Offset: 0x0000A6BC
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0000C500 File Offset: 0x0000A700
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.audioSource.Pause();
			return TaskStatus.Success;
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0000C52C File Offset: 0x0000A72C
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x040001E4 RID: 484
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040001E5 RID: 485
		private AudioSource audioSource;

		// Token: 0x040001E6 RID: 486
		private GameObject prevGameObject;
	}
}
