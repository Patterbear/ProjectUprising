using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x02000125 RID: 293
	[TaskDescription("Sets the time of the Particle System.")]
	[TaskCategory("Basic/ParticleSystem")]
	public class SetTime : Action
	{
		// Token: 0x06000577 RID: 1399 RVA: 0x00011DA8 File Offset: 0x0000FFA8
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00011DEC File Offset: 0x0000FFEC
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			this.particleSystem.time = this.time.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x00011E30 File Offset: 0x00010030
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.time = 0f;
		}

		// Token: 0x040003FE RID: 1022
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040003FF RID: 1023
		[Tooltip("The time of the ParticleSystem")]
		public SharedFloat time;

		// Token: 0x04000400 RID: 1024
		private ParticleSystem particleSystem;

		// Token: 0x04000401 RID: 1025
		private GameObject prevGameObject;
	}
}
