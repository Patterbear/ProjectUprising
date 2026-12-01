using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x0200007E RID: 126
	[TaskDescription("Stores the spread value of the AudioSource. Returns Success.")]
	[TaskCategory("Basic/AudioSource")]
	public class GetSpread : Action
	{
		// Token: 0x0600032A RID: 810 RVA: 0x0000C17C File Offset: 0x0000A37C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600032B RID: 811 RVA: 0x0000C1C0 File Offset: 0x0000A3C0
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.spread;
			return TaskStatus.Success;
		}

		// Token: 0x0600032C RID: 812 RVA: 0x0000C204 File Offset: 0x0000A404
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 1f;
		}

		// Token: 0x040001D1 RID: 465
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040001D2 RID: 466
		[RequiredField]
		[Tooltip("The spread value of the AudioSource")]
		public SharedFloat storeValue;

		// Token: 0x040001D3 RID: 467
		private AudioSource audioSource;

		// Token: 0x040001D4 RID: 468
		private GameObject prevGameObject;
	}
}
