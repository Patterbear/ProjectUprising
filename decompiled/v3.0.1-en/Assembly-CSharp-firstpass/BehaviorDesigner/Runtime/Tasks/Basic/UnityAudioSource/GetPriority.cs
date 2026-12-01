using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x0200007D RID: 125
	[TaskDescription("Stores the priority value of the AudioSource. Returns Success.")]
	[TaskCategory("Basic/AudioSource")]
	public class GetPriority : Action
	{
		// Token: 0x06000326 RID: 806 RVA: 0x0000C0D4 File Offset: 0x0000A2D4
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000327 RID: 807 RVA: 0x0000C118 File Offset: 0x0000A318
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.priority;
			return TaskStatus.Success;
		}

		// Token: 0x06000328 RID: 808 RVA: 0x0000C15C File Offset: 0x0000A35C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 1;
		}

		// Token: 0x040001CD RID: 461
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040001CE RID: 462
		[RequiredField]
		[Tooltip("The priority value of the AudioSource")]
		public SharedInt storeValue;

		// Token: 0x040001CF RID: 463
		private AudioSource audioSource;

		// Token: 0x040001D0 RID: 464
		private GameObject prevGameObject;
	}
}
