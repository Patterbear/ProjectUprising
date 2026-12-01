using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x0200007F RID: 127
	[TaskDescription("Stores the time value of the AudioSource. Returns Success.")]
	[TaskCategory("Basic/AudioSource")]
	public class GetTime : Action
	{
		// Token: 0x0600032E RID: 814 RVA: 0x0000C228 File Offset: 0x0000A428
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600032F RID: 815 RVA: 0x0000C26C File Offset: 0x0000A46C
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.time;
			return TaskStatus.Success;
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0000C2B0 File Offset: 0x0000A4B0
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 1f;
		}

		// Token: 0x040001D5 RID: 469
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040001D6 RID: 470
		[RequiredField]
		[Tooltip("The time value of the AudioSource")]
		public SharedFloat storeValue;

		// Token: 0x040001D7 RID: 471
		private AudioSource audioSource;

		// Token: 0x040001D8 RID: 472
		private GameObject prevGameObject;
	}
}
