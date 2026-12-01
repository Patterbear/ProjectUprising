using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x02000079 RID: 121
	[TaskDescription("Stores the max distance value of the AudioSource. Returns Success.")]
	[TaskCategory("Basic/AudioSource")]
	public class GetMaxDistance : Action
	{
		// Token: 0x06000316 RID: 790 RVA: 0x0000BE28 File Offset: 0x0000A028
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0000BE6C File Offset: 0x0000A06C
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.maxDistance;
			return TaskStatus.Success;
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0000BEB0 File Offset: 0x0000A0B0
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 1f;
		}

		// Token: 0x040001BD RID: 445
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040001BE RID: 446
		[RequiredField]
		[Tooltip("The max distance value of the AudioSource")]
		public SharedFloat storeValue;

		// Token: 0x040001BF RID: 447
		private AudioSource audioSource;

		// Token: 0x040001C0 RID: 448
		private GameObject prevGameObject;
	}
}
