using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x02000080 RID: 128
	[TaskDescription("Stores the time samples value of the AudioSource. Returns Success.")]
	[TaskCategory("Basic/AudioSource")]
	public class GetTimeSamples : Action
	{
		// Token: 0x06000332 RID: 818 RVA: 0x0000C2D4 File Offset: 0x0000A4D4
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0000C318 File Offset: 0x0000A518
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = (float)this.audioSource.timeSamples;
			return TaskStatus.Success;
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0000C350 File Offset: 0x0000A550
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 1f;
		}

		// Token: 0x040001D9 RID: 473
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040001DA RID: 474
		[Tooltip("The time samples value of the AudioSource")]
		[RequiredField]
		public SharedFloat storeValue;

		// Token: 0x040001DB RID: 475
		private AudioSource audioSource;

		// Token: 0x040001DC RID: 476
		private GameObject prevGameObject;
	}
}
