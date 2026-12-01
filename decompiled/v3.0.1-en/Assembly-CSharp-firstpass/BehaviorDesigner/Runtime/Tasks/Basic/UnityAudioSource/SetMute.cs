using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x0200008E RID: 142
	[TaskCategory("Basic/AudioSource")]
	[TaskDescription("Sets the mute value of the AudioSource. Returns Success.")]
	public class SetMute : Action
	{
		// Token: 0x0600036A RID: 874 RVA: 0x0000CB98 File Offset: 0x0000AD98
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600036B RID: 875 RVA: 0x0000CBDC File Offset: 0x0000ADDC
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.audioSource.mute = this.mute.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600036C RID: 876 RVA: 0x0000CC20 File Offset: 0x0000AE20
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.mute = false;
		}

		// Token: 0x0400020F RID: 527
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000210 RID: 528
		[Tooltip("The mute value of the AudioSource")]
		public SharedBool mute;

		// Token: 0x04000211 RID: 529
		private AudioSource audioSource;

		// Token: 0x04000212 RID: 530
		private GameObject prevGameObject;
	}
}
