using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x02000096 RID: 150
	[TaskCategory("Basic/AudioSource")]
	[TaskDescription("Sets the rolloff mode of the AudioSource. Returns Success.")]
	public class SetVelocityUpdateMode : Action
	{
		// Token: 0x0600038A RID: 906 RVA: 0x0000D0BC File Offset: 0x0000B2BC
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0000D100 File Offset: 0x0000B300
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.audioSource.velocityUpdateMode = this.velocityUpdateMode;
			return TaskStatus.Success;
		}

		// Token: 0x0600038C RID: 908 RVA: 0x0000D134 File Offset: 0x0000B334
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.velocityUpdateMode = AudioVelocityUpdateMode.Auto;
		}

		// Token: 0x0400022F RID: 559
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000230 RID: 560
		[Tooltip("The velocity update mode of the AudioSource")]
		public AudioVelocityUpdateMode velocityUpdateMode;

		// Token: 0x04000231 RID: 561
		private AudioSource audioSource;

		// Token: 0x04000232 RID: 562
		private GameObject prevGameObject;
	}
}
