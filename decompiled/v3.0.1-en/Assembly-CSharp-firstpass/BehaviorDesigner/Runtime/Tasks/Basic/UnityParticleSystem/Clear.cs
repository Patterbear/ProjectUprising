using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x02000109 RID: 265
	[TaskCategory("Basic/ParticleSystem")]
	[TaskDescription("Clear the Particle System.")]
	public class Clear : Action
	{
		// Token: 0x06000507 RID: 1287 RVA: 0x00010B7C File Offset: 0x0000ED7C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00010BC0 File Offset: 0x0000EDC0
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			this.particleSystem.Clear();
			return TaskStatus.Success;
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00010BEC File Offset: 0x0000EDEC
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x04000395 RID: 917
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000396 RID: 918
		private ParticleSystem particleSystem;

		// Token: 0x04000397 RID: 919
		private GameObject prevGameObject;
	}
}
