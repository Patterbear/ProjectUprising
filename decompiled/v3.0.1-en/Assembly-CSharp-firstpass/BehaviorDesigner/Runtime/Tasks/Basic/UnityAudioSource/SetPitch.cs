using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x0200008F RID: 143
	[TaskDescription("Sets the pitch value of the AudioSource. Returns Success.")]
	[TaskCategory("Basic/AudioSource")]
	public class SetPitch : Action
	{
		// Token: 0x0600036E RID: 878 RVA: 0x0000CC40 File Offset: 0x0000AE40
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0000CC84 File Offset: 0x0000AE84
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.audioSource.pitch = this.pitch.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000370 RID: 880 RVA: 0x0000CCC8 File Offset: 0x0000AEC8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.pitch = 1f;
		}

		// Token: 0x04000213 RID: 531
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000214 RID: 532
		[Tooltip("The pitch value of the AudioSource")]
		public SharedFloat pitch;

		// Token: 0x04000215 RID: 533
		private AudioSource audioSource;

		// Token: 0x04000216 RID: 534
		private GameObject prevGameObject;
	}
}
