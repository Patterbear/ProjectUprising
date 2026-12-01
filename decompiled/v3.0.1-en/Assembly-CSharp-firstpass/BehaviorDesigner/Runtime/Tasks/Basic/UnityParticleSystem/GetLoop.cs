using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x0200010E RID: 270
	[TaskCategory("Basic/ParticleSystem")]
	[TaskDescription("Stores if the Particle System should loop.")]
	public class GetLoop : Action
	{
		// Token: 0x0600051B RID: 1307 RVA: 0x00010EC4 File Offset: 0x0000F0C4
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x00010F08 File Offset: 0x0000F108
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			this.storeResult.Value = this.particleSystem.loop;
			return TaskStatus.Success;
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x00010F4C File Offset: 0x0000F14C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeResult = false;
		}

		// Token: 0x040003A8 RID: 936
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040003A9 RID: 937
		[Tooltip("Should the ParticleSystem loop?")]
		[RequiredField]
		public SharedBool storeResult;

		// Token: 0x040003AA RID: 938
		private ParticleSystem particleSystem;

		// Token: 0x040003AB RID: 939
		private GameObject prevGameObject;
	}
}
