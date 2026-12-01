using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x02000094 RID: 148
	[TaskDescription("Sets the spread value of the AudioSource. Returns Success.")]
	[TaskCategory("Basic/AudioSource")]
	public class SetSpread : Action
	{
		// Token: 0x06000382 RID: 898 RVA: 0x0000CF64 File Offset: 0x0000B164
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000383 RID: 899 RVA: 0x0000CFA8 File Offset: 0x0000B1A8
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.audioSource.spread = this.spread.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0000CFEC File Offset: 0x0000B1EC
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.spread = 1f;
		}

		// Token: 0x04000227 RID: 551
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000228 RID: 552
		[Tooltip("The spread value of the AudioSource")]
		public SharedFloat spread;

		// Token: 0x04000229 RID: 553
		private AudioSource audioSource;

		// Token: 0x0400022A RID: 554
		private GameObject prevGameObject;
	}
}
