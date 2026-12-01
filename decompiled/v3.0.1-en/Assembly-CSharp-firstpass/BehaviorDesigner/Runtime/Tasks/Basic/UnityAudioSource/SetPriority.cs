using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x02000090 RID: 144
	[TaskDescription("Sets the priority value of the AudioSource. Returns Success.")]
	[TaskCategory("Basic/AudioSource")]
	public class SetPriority : Action
	{
		// Token: 0x06000372 RID: 882 RVA: 0x0000CCEC File Offset: 0x0000AEEC
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0000CD30 File Offset: 0x0000AF30
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.audioSource.priority = this.priority.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000374 RID: 884 RVA: 0x0000CD74 File Offset: 0x0000AF74
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.priority = 1;
		}

		// Token: 0x04000217 RID: 535
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000218 RID: 536
		[Tooltip("The priority value of the AudioSource")]
		public SharedInt priority;

		// Token: 0x04000219 RID: 537
		private AudioSource audioSource;

		// Token: 0x0400021A RID: 538
		private GameObject prevGameObject;
	}
}
