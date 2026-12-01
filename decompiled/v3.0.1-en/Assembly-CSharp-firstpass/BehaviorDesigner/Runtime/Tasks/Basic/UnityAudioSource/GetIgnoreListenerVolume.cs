using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x02000077 RID: 119
	[TaskCategory("Basic/AudioSource")]
	[TaskDescription("Stores the ignore listener volume value of the AudioSource. Returns Success.")]
	public class GetIgnoreListenerVolume : Action
	{
		// Token: 0x0600030E RID: 782 RVA: 0x0000BCD8 File Offset: 0x00009ED8
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0000BD1C File Offset: 0x00009F1C
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.ignoreListenerVolume;
			return TaskStatus.Success;
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0000BD60 File Offset: 0x00009F60
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = false;
		}

		// Token: 0x040001B5 RID: 437
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040001B6 RID: 438
		[RequiredField]
		[Tooltip("The ignore listener volume value of the AudioSource")]
		public SharedBool storeValue;

		// Token: 0x040001B7 RID: 439
		private AudioSource audioSource;

		// Token: 0x040001B8 RID: 440
		private GameObject prevGameObject;
	}
}
