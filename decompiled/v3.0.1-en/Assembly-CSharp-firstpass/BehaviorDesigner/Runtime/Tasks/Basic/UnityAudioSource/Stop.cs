using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x02000098 RID: 152
	[TaskCategory("Basic/AudioSource")]
	[TaskDescription("Stops playing the audio clip. Returns Success.")]
	public class Stop : Action
	{
		// Token: 0x06000392 RID: 914 RVA: 0x0000D1F8 File Offset: 0x0000B3F8
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0000D23C File Offset: 0x0000B43C
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.audioSource.Stop();
			return TaskStatus.Success;
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0000D268 File Offset: 0x0000B468
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x04000237 RID: 567
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000238 RID: 568
		private AudioSource audioSource;

		// Token: 0x04000239 RID: 569
		private GameObject prevGameObject;
	}
}
