using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x0200007A RID: 122
	[TaskDescription("Stores the min distance value of the AudioSource. Returns Success.")]
	[TaskCategory("Basic/AudioSource")]
	public class GetMinDistance : Action
	{
		// Token: 0x0600031A RID: 794 RVA: 0x0000BED4 File Offset: 0x0000A0D4
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600031B RID: 795 RVA: 0x0000BF18 File Offset: 0x0000A118
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.minDistance;
			return TaskStatus.Success;
		}

		// Token: 0x0600031C RID: 796 RVA: 0x0000BF5C File Offset: 0x0000A15C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 1f;
		}

		// Token: 0x040001C1 RID: 449
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040001C2 RID: 450
		[RequiredField]
		[Tooltip("The min distance value of the AudioSource")]
		public SharedFloat storeValue;

		// Token: 0x040001C3 RID: 451
		private AudioSource audioSource;

		// Token: 0x040001C4 RID: 452
		private GameObject prevGameObject;
	}
}
