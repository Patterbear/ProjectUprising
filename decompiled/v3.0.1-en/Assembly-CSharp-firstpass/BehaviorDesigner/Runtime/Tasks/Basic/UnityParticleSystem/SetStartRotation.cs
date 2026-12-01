using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x02000122 RID: 290
	[TaskCategory("Basic/ParticleSystem")]
	[TaskDescription("Sets the start rotation of the Particle System.")]
	public class SetStartRotation : Action
	{
		// Token: 0x0600056B RID: 1387 RVA: 0x00011BA4 File Offset: 0x0000FDA4
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x00011BE8 File Offset: 0x0000FDE8
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			this.particleSystem.startRotation = this.startRotation.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x00011C2C File Offset: 0x0000FE2C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.startRotation = 0f;
		}

		// Token: 0x040003F2 RID: 1010
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040003F3 RID: 1011
		[Tooltip("The start rotation of the ParticleSystem")]
		public SharedFloat startRotation;

		// Token: 0x040003F4 RID: 1012
		private ParticleSystem particleSystem;

		// Token: 0x040003F5 RID: 1013
		private GameObject prevGameObject;
	}
}
