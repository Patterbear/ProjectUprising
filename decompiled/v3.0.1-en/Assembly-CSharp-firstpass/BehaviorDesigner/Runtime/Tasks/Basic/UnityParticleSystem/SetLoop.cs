using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x0200011C RID: 284
	[TaskDescription("Sets if the Particle System should loop.")]
	[TaskCategory("Basic/ParticleSystem")]
	public class SetLoop : Action
	{
		// Token: 0x06000553 RID: 1363 RVA: 0x00011794 File Offset: 0x0000F994
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x000117D8 File Offset: 0x0000F9D8
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			this.particleSystem.loop = this.loop.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x0001181C File Offset: 0x0000FA1C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.loop = false;
		}

		// Token: 0x040003DA RID: 986
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040003DB RID: 987
		[Tooltip("Should the ParticleSystem loop?")]
		public SharedBool loop;

		// Token: 0x040003DC RID: 988
		private ParticleSystem particleSystem;

		// Token: 0x040003DD RID: 989
		private GameObject prevGameObject;
	}
}
