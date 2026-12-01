using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x02000095 RID: 149
	[TaskCategory("Basic/AudioSource")]
	[TaskDescription("Sets the time value of the AudioSource. Returns Success.")]
	public class SetTime : Action
	{
		// Token: 0x06000386 RID: 902 RVA: 0x0000D010 File Offset: 0x0000B210
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0000D054 File Offset: 0x0000B254
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.audioSource.time = this.time.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0000D098 File Offset: 0x0000B298
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.time = 1f;
		}

		// Token: 0x0400022B RID: 555
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400022C RID: 556
		[Tooltip("The time value of the AudioSource")]
		public SharedFloat time;

		// Token: 0x0400022D RID: 557
		private AudioSource audioSource;

		// Token: 0x0400022E RID: 558
		private GameObject prevGameObject;
	}
}
