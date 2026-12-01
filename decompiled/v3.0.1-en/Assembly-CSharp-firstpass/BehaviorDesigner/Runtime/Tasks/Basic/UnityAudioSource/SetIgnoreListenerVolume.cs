using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x02000089 RID: 137
	[TaskCategory("Basic/AudioSource")]
	[TaskDescription("Sets the ignore listener volume value of the AudioSource. Returns Success.")]
	public class SetIgnoreListenerVolume : Action
	{
		// Token: 0x06000356 RID: 854 RVA: 0x0000C848 File Offset: 0x0000AA48
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000357 RID: 855 RVA: 0x0000C88C File Offset: 0x0000AA8C
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.audioSource.ignoreListenerVolume = this.ignoreListenerVolume.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000358 RID: 856 RVA: 0x0000C8D0 File Offset: 0x0000AAD0
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.ignoreListenerVolume = false;
		}

		// Token: 0x040001FB RID: 507
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040001FC RID: 508
		[Tooltip("The ignore listener volume value of the AudioSource")]
		public SharedBool ignoreListenerVolume;

		// Token: 0x040001FD RID: 509
		private AudioSource audioSource;

		// Token: 0x040001FE RID: 510
		private GameObject prevGameObject;
	}
}
