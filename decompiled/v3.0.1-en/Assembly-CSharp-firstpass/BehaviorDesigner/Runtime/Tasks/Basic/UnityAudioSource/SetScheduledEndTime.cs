using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x02000092 RID: 146
	[TaskDescription("Changes the time at which a sound that has already been scheduled to play will end. Notice that depending on the timing not all rescheduling requests can be fulfilled. Returns Success.")]
	[TaskCategory("Basic/AudioSource")]
	public class SetScheduledEndTime : Action
	{
		// Token: 0x0600037A RID: 890 RVA: 0x0000CE24 File Offset: 0x0000B024
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0000CE68 File Offset: 0x0000B068
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.audioSource.SetScheduledEndTime((double)this.time);
			return TaskStatus.Success;
		}

		// Token: 0x0600037C RID: 892 RVA: 0x0000CEA8 File Offset: 0x0000B0A8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.time = 0f;
		}

		// Token: 0x0400021F RID: 543
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000220 RID: 544
		[Tooltip("Time in seconds")]
		private float time;

		// Token: 0x04000221 RID: 545
		private AudioSource audioSource;

		// Token: 0x04000222 RID: 546
		private GameObject prevGameObject;
	}
}
