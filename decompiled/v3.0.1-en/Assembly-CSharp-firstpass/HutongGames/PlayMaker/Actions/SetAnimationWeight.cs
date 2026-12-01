using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000868 RID: 2152
	[ActionCategory(ActionCategory.Animation)]
	[Tooltip("Sets the Blend Weight of an Animation. Check Every Frame to update the weight continuosly, e.g., if you're manipulating a variable that controls the weight.")]
	public class SetAnimationWeight : FsmStateAction
	{
		// Token: 0x06003844 RID: 14404 RVA: 0x000EE150 File Offset: 0x000EC350
		public override void Reset()
		{
			this.gameObject = null;
			this.animName = null;
			this.weight = 1f;
			this.everyFrame = false;
		}

		// Token: 0x06003845 RID: 14405 RVA: 0x000EE178 File Offset: 0x000EC378
		public override void OnEnter()
		{
			this.DoSetAnimationWeight((this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner);
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003846 RID: 14406 RVA: 0x000EE1C8 File Offset: 0x000EC3C8
		public override void OnUpdate()
		{
			this.DoSetAnimationWeight((this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner);
		}

		// Token: 0x06003847 RID: 14407 RVA: 0x000EE208 File Offset: 0x000EC408
		private void DoSetAnimationWeight(GameObject go)
		{
			if (go == null)
			{
				return;
			}
			if (go.GetComponent<Animation>() == null)
			{
				this.LogWarning("Missing animation component: " + go.name);
				return;
			}
			AnimationState animationState = go.GetComponent<Animation>()[this.animName.Value];
			if (animationState == null)
			{
				this.LogWarning("Missing animation: " + this.animName.Value);
				return;
			}
			animationState.weight = this.weight.Value;
		}

		// Token: 0x040026D4 RID: 9940
		[CheckForComponent(typeof(Animation))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040026D5 RID: 9941
		[UIHint(UIHint.Animation)]
		[RequiredField]
		public FsmString animName;

		// Token: 0x040026D6 RID: 9942
		public FsmFloat weight = 1f;

		// Token: 0x040026D7 RID: 9943
		public bool everyFrame;
	}
}
