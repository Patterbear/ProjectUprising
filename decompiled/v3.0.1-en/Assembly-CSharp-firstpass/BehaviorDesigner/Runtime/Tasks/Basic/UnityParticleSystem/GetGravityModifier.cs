using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityParticleSystem
{
	// Token: 0x0200010D RID: 269
	[TaskCategory("Basic/ParticleSystem")]
	[TaskDescription("Stores the gravity modifier of the Particle System.")]
	public class GetGravityModifier : Action
	{
		// Token: 0x06000517 RID: 1303 RVA: 0x00010E18 File Offset: 0x0000F018
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00010E5C File Offset: 0x0000F05C
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning("ParticleSystem is null");
				return TaskStatus.Failure;
			}
			this.storeResult.Value = this.particleSystem.gravityModifier;
			return TaskStatus.Success;
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x00010EA0 File Offset: 0x0000F0A0
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeResult = 0f;
		}

		// Token: 0x040003A4 RID: 932
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040003A5 RID: 933
		[Tooltip("The gravity modifier of the ParticleSystem")]
		[RequiredField]
		public SharedFloat storeResult;

		// Token: 0x040003A6 RID: 934
		private ParticleSystem particleSystem;

		// Token: 0x040003A7 RID: 935
		private GameObject prevGameObject;
	}
}
