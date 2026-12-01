using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x02000081 RID: 129
	[TaskCategory("Basic/AudioSource")]
	[TaskDescription("Stores the volume value of the AudioSource. Returns Success.")]
	public class GetVolume : Action
	{
		// Token: 0x06000336 RID: 822 RVA: 0x0000C374 File Offset: 0x0000A574
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0000C3B8 File Offset: 0x0000A5B8
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.volume;
			return TaskStatus.Success;
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0000C3FC File Offset: 0x0000A5FC
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 1f;
		}

		// Token: 0x040001DD RID: 477
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040001DE RID: 478
		[Tooltip("The volume value of the AudioSource")]
		[RequiredField]
		public SharedFloat storeValue;

		// Token: 0x040001DF RID: 479
		private AudioSource audioSource;

		// Token: 0x040001E0 RID: 480
		private GameObject prevGameObject;
	}
}
