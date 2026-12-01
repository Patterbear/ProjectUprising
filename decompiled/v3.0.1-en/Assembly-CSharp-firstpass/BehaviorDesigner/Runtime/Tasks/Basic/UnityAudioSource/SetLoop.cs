using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAudioSource
{
	// Token: 0x0200008B RID: 139
	[TaskDescription("Sets the loop value of the AudioSource. Returns Success.")]
	[TaskCategory("Basic/AudioSource")]
	public class SetLoop : Action
	{
		// Token: 0x0600035E RID: 862 RVA: 0x0000C998 File Offset: 0x0000AB98
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0000C9DC File Offset: 0x0000ABDC
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning("AudioSource is null");
				return TaskStatus.Failure;
			}
			this.audioSource.loop = this.loop.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0000CA20 File Offset: 0x0000AC20
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.loop = false;
		}

		// Token: 0x04000203 RID: 515
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000204 RID: 516
		[Tooltip("The loop value of the AudioSource")]
		public SharedBool loop;

		// Token: 0x04000205 RID: 517
		private AudioSource audioSource;

		// Token: 0x04000206 RID: 518
		private GameObject prevGameObject;
	}
}
