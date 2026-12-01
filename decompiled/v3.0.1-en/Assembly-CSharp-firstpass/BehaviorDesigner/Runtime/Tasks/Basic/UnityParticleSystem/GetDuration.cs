using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x0200010A RID: 266
	[TaskCategory("Basic/ParticleSystem")]
	[TaskDescription("Stores the duration of the Particle System.")]
	public class GetDuration : Action
	{
		// Token: 0x0600050B RID: 1291 RVA: 0x00010C00 File Offset: 0x0000EE00
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x00010C44 File Offset: 0x0000EE44
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			this.storeResult.Value = this.particleSystem.duration;
			return TaskStatus.Success;
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x00010C88 File Offset: 0x0000EE88
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeResult = 0f;
		}

		// Token: 0x04000398 RID: 920
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000399 RID: 921
		[RequiredField]
		[Tooltip("The duration of the ParticleSystem")]
		public SharedFloat storeResult;

		// Token: 0x0400039A RID: 922
		private ParticleSystem particleSystem;

		// Token: 0x0400039B RID: 923
		private GameObject prevGameObject;
	}
}
