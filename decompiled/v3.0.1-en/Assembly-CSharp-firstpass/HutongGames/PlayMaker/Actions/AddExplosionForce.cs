using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006E8 RID: 1768
	[ActionCategory(ActionCategory.Physics)]
	[Tooltip("Applies a force to a Game Object that simulates explosion effects. The explosion force will fall off linearly with distance. Hint: Use the Explosion Action instead to apply an explosion force to all objects in a blast radius.")]
	public class AddExplosionForce : FsmStateAction
	{
		// Token: 0x0600320F RID: 12815 RVA: 0x000D5AB0 File Offset: 0x000D3CB0
		public override void Reset()
		{
			this.gameObject = null;
			this.center = new FsmVector3
			{
				UseVariable = true
			};
			this.upwardsModifier = 0f;
			this.forceMode = ForceMode.Force;
			this.everyFrame = false;
		}

		// Token: 0x06003210 RID: 12816 RVA: 0x000D5AF8 File Offset: 0x000D3CF8
		public override void Awake()
		{
			base.Fsm.HandleFixedUpdate = true;
		}

		// Token: 0x06003211 RID: 12817 RVA: 0x000D5B08 File Offset: 0x000D3D08
		public override void OnEnter()
		{
			this.DoAddExplosionForce();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003212 RID: 12818 RVA: 0x000D5B24 File Offset: 0x000D3D24
		public override void OnFixedUpdate()
		{
			this.DoAddExplosionForce();
		}

		// Token: 0x06003213 RID: 12819 RVA: 0x000D5B2C File Offset: 0x000D3D2C
		private void DoAddExplosionForce()
		{
			GameObject gameObject = (this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner;
			if (gameObject == null || this.center == null || gameObject.GetComponent<Rigidbody>() == null)
			{
				return;
			}
			gameObject.GetComponent<Rigidbody>().AddExplosionForce(this.force.Value, this.center.Value, this.radius.Value, this.upwardsModifier.Value, this.forceMode);
		}

		// Token: 0x04001FC1 RID: 8129
		[RequiredField]
		[CheckForComponent(typeof(Rigidbody))]
		[Tooltip("The GameObject to add the explosion force to.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04001FC2 RID: 8130
		[RequiredField]
		[Tooltip("The center of the explosion. Hint: this is often the position returned from a GetCollisionInfo action.")]
		public FsmVector3 center;

		// Token: 0x04001FC3 RID: 8131
		[Tooltip("The strength of the explosion.")]
		[RequiredField]
		public FsmFloat force;

		// Token: 0x04001FC4 RID: 8132
		[Tooltip("The radius of the explosion. Force falls off linearly with distance.")]
		[RequiredField]
		public FsmFloat radius;

		// Token: 0x04001FC5 RID: 8133
		[Tooltip("Applies the force as if it was applied from beneath the object. This is useful since explosions that throw things up instead of pushing things to the side look cooler. A value of 2 will apply a force as if it is applied from 2 meters below while not changing the actual explosion position.")]
		public FsmFloat upwardsModifier;

		// Token: 0x04001FC6 RID: 8134
		[Tooltip("The type of force to apply. See Unity Physics docs.")]
		public ForceMode forceMode;

		// Token: 0x04001FC7 RID: 8135
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;
	}
}
