using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x0200008C RID: 140
	[TaskDescription("Sets the max distance value of the AudioSource. Returns Success.")]
	[TaskCategory("Basic/AudioSource")]
	public class SetMaxDistance : Action
	{
		// Token: 0x06000362 RID: 866 RVA: 0x0000CA40 File Offset: 0x0000AC40
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0000CA84 File Offset: 0x0000AC84
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.audioSource.maxDistance = this.maxDistance.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0000CAC8 File Offset: 0x0000ACC8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.maxDistance = 1f;
		}

		// Token: 0x04000207 RID: 519
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000208 RID: 520
		[Tooltip("The max distance value of the AudioSource")]
		public SharedFloat maxDistance;

		// Token: 0x04000209 RID: 521
		private AudioSource audioSource;

		// Token: 0x0400020A RID: 522
		private GameObject prevGameObject;
	}
}
