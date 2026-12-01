using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x0200011F RID: 287
	[TaskCategory("Basic/ParticleSystem")]
	[TaskDescription("Sets the start color of the Particle System.")]
	public class SetStartColor : Action
	{
		// Token: 0x0600055F RID: 1375 RVA: 0x000119A0 File Offset: 0x0000FBA0
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x000119E4 File Offset: 0x0000FBE4
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			this.particleSystem.startColor = this.startColor.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x00011A28 File Offset: 0x0000FC28
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.startColor = Color.white;
		}

		// Token: 0x040003E6 RID: 998
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040003E7 RID: 999
		[Tooltip("The start color of the ParticleSystem")]
		public SharedColor startColor;

		// Token: 0x040003E8 RID: 1000
		private ParticleSystem particleSystem;

		// Token: 0x040003E9 RID: 1001
		private GameObject prevGameObject;
	}
}
