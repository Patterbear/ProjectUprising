using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x0200007B RID: 123
	[TaskDescription("Stores the mute value of the AudioSource. Returns Success.")]
	[TaskCategory("Basic/AudioSource")]
	public class GetMute : Action
	{
		// Token: 0x0600031E RID: 798 RVA: 0x0000BF80 File Offset: 0x0000A180
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600031F RID: 799 RVA: 0x0000BFC4 File Offset: 0x0000A1C4
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.mute;
			return TaskStatus.Success;
		}

		// Token: 0x06000320 RID: 800 RVA: 0x0000C008 File Offset: 0x0000A208
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = false;
		}

		// Token: 0x040001C5 RID: 453
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040001C6 RID: 454
		[RequiredField]
		[Tooltip("The mute value of the AudioSource")]
		public SharedBool storeValue;

		// Token: 0x040001C7 RID: 455
		private AudioSource audioSource;

		// Token: 0x040001C8 RID: 456
		private GameObject prevGameObject;
	}
}
