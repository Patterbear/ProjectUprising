using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x0200007C RID: 124
	[TaskDescription("Stores the pitch value of the AudioSource. Returns Success.")]
	[TaskCategory("Basic/AudioSource")]
	public class GetPitch : Action
	{
		// Token: 0x06000322 RID: 802 RVA: 0x0000C028 File Offset: 0x0000A228
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000323 RID: 803 RVA: 0x0000C06C File Offset: 0x0000A26C
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.pitch;
			return TaskStatus.Success;
		}

		// Token: 0x06000324 RID: 804 RVA: 0x0000C0B0 File Offset: 0x0000A2B0
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 1f;
		}

		// Token: 0x040001C9 RID: 457
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040001CA RID: 458
		[Tooltip("The pitch value of the AudioSource")]
		[RequiredField]
		public SharedFloat storeValue;

		// Token: 0x040001CB RID: 459
		private AudioSource audioSource;

		// Token: 0x040001CC RID: 460
		private GameObject prevGameObject;
	}
}
