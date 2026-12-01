using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x02000124 RID: 292
	[TaskCategory("Basic/ParticleSystem")]
	[TaskDescription("Sets the start speed of the Particle System.")]
	public class SetStartSpeed : Action
	{
		// Token: 0x06000573 RID: 1395 RVA: 0x00011CFC File Offset: 0x0000FEFC
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x00011D40 File Offset: 0x0000FF40
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			this.particleSystem.startSpeed = this.startSpeed.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x00011D84 File Offset: 0x0000FF84
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.startSpeed = 0f;
		}

		// Token: 0x040003FA RID: 1018
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040003FB RID: 1019
		[Tooltip("The start speed of the ParticleSystem")]
		public SharedFloat startSpeed;

		// Token: 0x040003FC RID: 1020
		private ParticleSystem particleSystem;

		// Token: 0x040003FD RID: 1021
		private GameObject prevGameObject;
	}
}
