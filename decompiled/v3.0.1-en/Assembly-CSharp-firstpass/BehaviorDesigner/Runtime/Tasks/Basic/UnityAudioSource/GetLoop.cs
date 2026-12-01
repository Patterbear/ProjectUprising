using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x02000078 RID: 120
	[TaskDescription("Stores the loop value of the AudioSource. Returns Success.")]
	[TaskCategory("Basic/AudioSource")]
	public class GetLoop : Action
	{
		// Token: 0x06000312 RID: 786 RVA: 0x0000BD80 File Offset: 0x00009F80
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000313 RID: 787 RVA: 0x0000BDC4 File Offset: 0x00009FC4
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.loop;
			return TaskStatus.Success;
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0000BE08 File Offset: 0x0000A008
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = false;
		}

		// Token: 0x040001B9 RID: 441
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040001BA RID: 442
		[RequiredField]
		[Tooltip("The loop value of the AudioSource")]
		public SharedBool storeValue;

		// Token: 0x040001BB RID: 443
		private AudioSource audioSource;

		// Token: 0x040001BC RID: 444
		private GameObject prevGameObject;
	}
}
