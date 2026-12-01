using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x02000145 RID: 325
	[TaskCategory("Basic/Rigidbody")]
	[TaskDescription("Applies a force to the rigidbody that simulates explosion effects. Returns Success.")]
	public class AddExplosionForce : Action
	{
		// Token: 0x060005DA RID: 1498 RVA: 0x00013018 File Offset: 0x00011218
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x0001305C File Offset: 0x0001125C
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.rigidbody.AddExplosionForce(this.explosionForce.Value, this.explosionPosition.Value, this.explosionRadius.Value, this.upwardsModifier, this.forceMode);
			return TaskStatus.Success;
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x000130C0 File Offset: 0x000112C0
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.explosionForce = 0f;
			this.explosionPosition = Vector3.zero;
			this.explosionRadius = 0f;
			this.upwardsModifier = 0f;
			this.forceMode = ForceMode.Force;
		}

		// Token: 0x04000471 RID: 1137
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000472 RID: 1138
		[Tooltip("The force of the explosion")]
		public SharedFloat explosionForce;

		// Token: 0x04000473 RID: 1139
		[Tooltip("The position of the explosion")]
		public SharedVector3 explosionPosition;

		// Token: 0x04000474 RID: 1140
		[Tooltip("The radius of the explosion")]
		public SharedFloat explosionRadius;

		// Token: 0x04000475 RID: 1141
		[Tooltip("Applies the force as if it was applied from beneath the object")]
		public float upwardsModifier;

		// Token: 0x04000476 RID: 1142
		[Tooltip("The type of force")]
		public ForceMode forceMode;

		// Token: 0x04000477 RID: 1143
		private Rigidbody rigidbody;

		// Token: 0x04000478 RID: 1144
		private GameObject prevGameObject;
	}
}
