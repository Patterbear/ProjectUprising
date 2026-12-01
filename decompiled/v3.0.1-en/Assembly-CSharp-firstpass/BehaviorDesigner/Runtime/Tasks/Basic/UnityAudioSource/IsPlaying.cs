using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x02000082 RID: 130
	[TaskCategory("Basic/AudioSource")]
	[TaskDescription("Returns Success if the AudioClip is playing, otherwise Failure.")]
	public class IsPlaying : Conditional
	{
		// Token: 0x0600033A RID: 826 RVA: 0x0000C420 File Offset: 0x0000A620
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0000C464 File Offset: 0x0000A664
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			return (!this.audioSource.isPlaying) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0000C4A8 File Offset: 0x0000A6A8
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x040001E1 RID: 481
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040001E2 RID: 482
		private AudioSource audioSource;

		// Token: 0x040001E3 RID: 483
		private GameObject prevGameObject;
	}
}
