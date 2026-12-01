using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x02000116 RID: 278
	[TaskDescription("Is the Particle System stopped?")]
	[TaskCategory("Basic/ParticleSystem")]
	public class IsStopped : Conditional
	{
		// Token: 0x0600053B RID: 1339 RVA: 0x000113D8 File Offset: 0x0000F5D8
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x0001141C File Offset: 0x0000F61C
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			return (!this.particleSystem.isStopped) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x00011460 File Offset: 0x0000F660
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x040003C5 RID: 965
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040003C6 RID: 966
		private ParticleSystem particleSystem;

		// Token: 0x040003C7 RID: 967
		private GameObject prevGameObject;
	}
}
