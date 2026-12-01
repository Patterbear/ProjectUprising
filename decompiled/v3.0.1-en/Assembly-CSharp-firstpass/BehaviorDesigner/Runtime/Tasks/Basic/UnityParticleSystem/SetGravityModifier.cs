using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x0200011B RID: 283
	[TaskDescription("Sets the gravity modifier of the Particle System.")]
	[TaskCategory("Basic/ParticleSystem")]
	public class SetGravityModifier : Action
	{
		// Token: 0x0600054F RID: 1359 RVA: 0x000116E8 File Offset: 0x0000F8E8
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x0001172C File Offset: 0x0000F92C
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			this.particleSystem.gravityModifier = this.gravityModifier.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x00011770 File Offset: 0x0000F970
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.gravityModifier = 0f;
		}

		// Token: 0x040003D6 RID: 982
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040003D7 RID: 983
		[Tooltip("The gravity modifier of the ParticleSystem")]
		public SharedFloat gravityModifier;

		// Token: 0x040003D8 RID: 984
		private ParticleSystem particleSystem;

		// Token: 0x040003D9 RID: 985
		private GameObject prevGameObject;
	}
}
