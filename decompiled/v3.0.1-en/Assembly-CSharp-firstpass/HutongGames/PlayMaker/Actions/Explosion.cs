using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200074B RID: 1867
	[ActionCategory(ActionCategory.Physics)]
	[Tooltip("Applies an explosion Force to all Game Objects with a Rigid Body inside a Radius.")]
	public class Explosion : FsmStateAction
	{
		// Token: 0x060033C0 RID: 13248 RVA: 0x000DEC78 File Offset: 0x000DCE78
		public override void Reset()
		{
			this.center = null;
			this.upwardsModifier = 0f;
			this.forceMode = ForceMode.Force;
			this.everyFrame = false;
		}

		// Token: 0x060033C1 RID: 13249 RVA: 0x000DECA0 File Offset: 0x000DCEA0
		public override void Awake()
		{
			base.Fsm.HandleFixedUpdate = true;
		}

		// Token: 0x060033C2 RID: 13250 RVA: 0x000DECB0 File Offset: 0x000DCEB0
		public override void OnEnter()
		{
			this.DoExplosion();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060033C3 RID: 13251 RVA: 0x000DECCC File Offset: 0x000DCECC
		public override void OnFixedUpdate()
		{
			this.DoExplosion();
		}

		// Token: 0x060033C4 RID: 13252 RVA: 0x000DECD4 File Offset: 0x000DCED4
		private void DoExplosion()
		{
			Collider[] array = Physics.OverlapSphere(this.center.Value, this.radius.Value);
			foreach (Collider collider in array)
			{
				if (collider.GetComponent<Rigidbody>() != null && this.ShouldApplyForce(collider.gameObject))
				{
					collider.GetComponent<Rigidbody>().AddExplosionForce(this.force.Value, this.center.Value, this.radius.Value, this.upwardsModifier.Value, this.forceMode);
				}
			}
		}

		// Token: 0x060033C5 RID: 13253 RVA: 0x000DED78 File Offset: 0x000DCF78
		private bool ShouldApplyForce(GameObject go)
		{
			int num = ActionHelpers.LayerArrayToLayerMask(this.layerMask, this.invertMask.Value);
			return (1 << go.layer & num) > 0;
		}

		// Token: 0x040021D9 RID: 8665
		[Tooltip("The world position of the center of the explosion.")]
		[RequiredField]
		public FsmVector3 center;

		// Token: 0x040021DA RID: 8666
		[Tooltip("The strength of the explosion.")]
		[RequiredField]
		public FsmFloat force;

		// Token: 0x040021DB RID: 8667
		[Tooltip("The radius of the explosion. Force falls of linearly with distance.")]
		[RequiredField]
		public FsmFloat radius;

		// Token: 0x040021DC RID: 8668
		[Tooltip("Applies the force as if it was applied from beneath the object. This is useful since explosions that throw things up instead of pushing things to the side look cooler. A value of 2 will apply a force as if it is applied from 2 meters below while not changing the actual explosion position.")]
		public FsmFloat upwardsModifier;

		// Token: 0x040021DD RID: 8669
		[Tooltip("The type of force to apply.")]
		public ForceMode forceMode;

		// Token: 0x040021DE RID: 8670
		[UIHint(UIHint.Layer)]
		public FsmInt layer;

		// Token: 0x040021DF RID: 8671
		[UIHint(UIHint.Layer)]
		[Tooltip("Layers to effect.")]
		public FsmInt[] layerMask;

		// Token: 0x040021E0 RID: 8672
		[Tooltip("Invert the mask, so you effect all layers except those defined above.")]
		public FsmBool invertMask;

		// Token: 0x040021E1 RID: 8673
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;
	}
}
