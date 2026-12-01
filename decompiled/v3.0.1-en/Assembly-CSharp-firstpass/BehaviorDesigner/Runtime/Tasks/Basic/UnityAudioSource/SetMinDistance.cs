using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x0200008D RID: 141
	[TaskDescription("Sets the min distance value of the AudioSource. Returns Success.")]
	[TaskCategory("Basic/AudioSource")]
	public class SetMinDistance : Action
	{
		// Token: 0x06000366 RID: 870 RVA: 0x0000CAEC File Offset: 0x0000ACEC
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000367 RID: 871 RVA: 0x0000CB30 File Offset: 0x0000AD30
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.audioSource.minDistance = this.minDistance.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000368 RID: 872 RVA: 0x0000CB74 File Offset: 0x0000AD74
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.minDistance = 1f;
		}

		// Token: 0x0400020B RID: 523
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400020C RID: 524
		[Tooltip("The min distance value of the AudioSource")]
		public SharedFloat minDistance;

		// Token: 0x0400020D RID: 525
		private AudioSource audioSource;

		// Token: 0x0400020E RID: 526
		private GameObject prevGameObject;
	}
}
