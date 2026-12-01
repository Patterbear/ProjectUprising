using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x02000091 RID: 145
	[TaskDescription("Sets the rolloff mode of the AudioSource. Returns Success.")]
	[TaskCategory("Basic/AudioSource")]
	public class SetRolloffMode : Action
	{
		// Token: 0x06000376 RID: 886 RVA: 0x0000CD94 File Offset: 0x0000AF94
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000377 RID: 887 RVA: 0x0000CDD8 File Offset: 0x0000AFD8
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.audioSource.rolloffMode = this.rolloffMode;
			return TaskStatus.Success;
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0000CE0C File Offset: 0x0000B00C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.rolloffMode = AudioRolloffMode.Logarithmic;
		}

		// Token: 0x0400021B RID: 539
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400021C RID: 540
		[Tooltip("The rolloff mode of the AudioSource")]
		public AudioRolloffMode rolloffMode;

		// Token: 0x0400021D RID: 541
		private AudioSource audioSource;

		// Token: 0x0400021E RID: 542
		private GameObject prevGameObject;
	}
}
