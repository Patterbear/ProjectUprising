using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x02000093 RID: 147
	[TaskCategory("Basic/AudioSource")]
	[TaskDescription("Changes the time at which a sound that has already been scheduled to play will start. Returns Success.")]
	public class SetScheduledStartTime : Action
	{
		// Token: 0x0600037E RID: 894 RVA: 0x0000CEC4 File Offset: 0x0000B0C4
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600037F RID: 895 RVA: 0x0000CF08 File Offset: 0x0000B108
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.audioSource.SetScheduledStartTime((double)this.time);
			return TaskStatus.Success;
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0000CF48 File Offset: 0x0000B148
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.time = 0f;
		}

		// Token: 0x04000223 RID: 547
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000224 RID: 548
		[Tooltip("Time in seconds")]
		private float time;

		// Token: 0x04000225 RID: 549
		private AudioSource audioSource;

		// Token: 0x04000226 RID: 550
		private GameObject prevGameObject;
	}
}
