using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x02000115 RID: 277
	[TaskCategory("Basic/ParticleSystem")]
	[TaskDescription("Is the Particle System playing?")]
	public class IsPlaying : Conditional
	{
		// Token: 0x06000537 RID: 1335 RVA: 0x0001133C File Offset: 0x0000F53C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x00011380 File Offset: 0x0000F580
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			return (!this.particleSystem.isPlaying) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x000113C4 File Offset: 0x0000F5C4
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x040003C2 RID: 962
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040003C3 RID: 963
		private ParticleSystem particleSystem;

		// Token: 0x040003C4 RID: 964
		private GameObject prevGameObject;
	}
}
