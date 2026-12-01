using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x02000076 RID: 118
	[TaskDescription("Stores the ignore listener pause value of the AudioSource. Returns Success.")]
	[TaskCategory("Basic/AudioSource")]
	public class GetIgnoreListenerPause : Action
	{
		// Token: 0x0600030A RID: 778 RVA: 0x0000BC30 File Offset: 0x00009E30
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600030B RID: 779 RVA: 0x0000BC74 File Offset: 0x00009E74
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.ignoreListenerPause;
			return TaskStatus.Success;
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0000BCB8 File Offset: 0x00009EB8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = false;
		}

		// Token: 0x040001B1 RID: 433
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040001B2 RID: 434
		[Tooltip("The ignore listener pause value of the AudioSource")]
		[RequiredField]
		public SharedBool storeValue;

		// Token: 0x040001B3 RID: 435
		private AudioSource audioSource;

		// Token: 0x040001B4 RID: 436
		private GameObject prevGameObject;
	}
}
