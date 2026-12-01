using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x0200011A RID: 282
	[TaskCategory("Basic/ParticleSystem")]
	[TaskDescription("Enables or disables the Particle System emission.")]
	public class SetEnableEmission : Action
	{
		// Token: 0x0600054B RID: 1355 RVA: 0x00011638 File Offset: 0x0000F838
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x0001167C File Offset: 0x0000F87C
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			this.particleSystem.emission.enabled = this.enable.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x000116C8 File Offset: 0x0000F8C8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.enable = false;
		}

		// Token: 0x040003D2 RID: 978
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040003D3 RID: 979
		[Tooltip("Enable the ParticleSystem emissions?")]
		public SharedBool enable;

		// Token: 0x040003D4 RID: 980
		private ParticleSystem particleSystem;

		// Token: 0x040003D5 RID: 981
		private GameObject prevGameObject;
	}
}
