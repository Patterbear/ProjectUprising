using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x0200008A RID: 138
	[TaskCategory("Basic/AudioSource")]
	[TaskDescription("Sets the ignore listener pause value of the AudioSource. Returns Success.")]
	public class SetIgnoreListenerPause : Action
	{
		// Token: 0x0600035A RID: 858 RVA: 0x0000C8F0 File Offset: 0x0000AAF0
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600035B RID: 859 RVA: 0x0000C934 File Offset: 0x0000AB34
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.audioSource.ignoreListenerPause = this.ignoreListenerPause.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600035C RID: 860 RVA: 0x0000C978 File Offset: 0x0000AB78
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.ignoreListenerPause = false;
		}

		// Token: 0x040001FF RID: 511
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000200 RID: 512
		[Tooltip("The ignore listener pause value of the AudioSource")]
		public SharedBool ignoreListenerPause;

		// Token: 0x04000201 RID: 513
		private AudioSource audioSource;

		// Token: 0x04000202 RID: 514
		private GameObject prevGameObject;
	}
}
