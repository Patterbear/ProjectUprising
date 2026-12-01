using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x02000118 RID: 280
	[TaskCategory("Basic/ParticleSystem")]
	[TaskDescription("Play the Particle System.")]
	public class Play : Action
	{
		// Token: 0x06000543 RID: 1347 RVA: 0x000114F8 File Offset: 0x0000F6F8
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x0001153C File Offset: 0x0000F73C
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			this.particleSystem.Play();
			return TaskStatus.Success;
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x00011568 File Offset: 0x0000F768
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x040003CB RID: 971
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040003CC RID: 972
		private ParticleSystem particleSystem;

		// Token: 0x040003CD RID: 973
		private GameObject prevGameObject;
	}
}
