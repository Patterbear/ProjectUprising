using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000867 RID: 2151
	[Tooltip("Sets the current Time of an Animation, Normalize time means 0 (start) to 1 (end); useful if you don't care about the exact time. Check Every Frame to update the time continuosly.")]
	[ActionCategory(ActionCategory.Animation)]
	public class SetAnimationTime : FsmStateAction
	{
		// Token: 0x0600383F RID: 14399 RVA: 0x000EDFA0 File Offset: 0x000EC1A0
		public override void Reset()
		{
			this.gameObject = null;
			this.animName = null;
			this.time = null;
			this.normalized = false;
			this.everyFrame = false;
		}

		// Token: 0x06003840 RID: 14400 RVA: 0x000EDFC8 File Offset: 0x000EC1C8
		public override void OnEnter()
		{
			this.DoSetAnimationTime((this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner);
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003841 RID: 14401 RVA: 0x000EE018 File Offset: 0x000EC218
		public override void OnUpdate()
		{
			this.DoSetAnimationTime((this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner);
		}

		// Token: 0x06003842 RID: 14402 RVA: 0x000EE058 File Offset: 0x000EC258
		private void DoSetAnimationTime(GameObject go)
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
			go.GetComponent<Animation>().Play(this.animName.Value);
			AnimationState animationState = go.GetComponent<Animation>()[this.animName.Value];
			if (animationState == null)
			{
				this.LogWarning("Missing animation: " + this.animName.Value);
				return;
			}
			if (this.normalized)
			{
				animationState.normalizedTime = this.time.Value;
			}
			else
			{
				animationState.time = this.time.Value;
			}
			if (this.everyFrame)
			{
				animationState.speed = 0f;
			}
		}

		// Token: 0x040026CF RID: 9935
		[RequiredField]
		[CheckForComponent(typeof(Animation))]
		public FsmOwnerDefault gameObject;

		// Token: 0x040026D0 RID: 9936
		[RequiredField]
		[UIHint(UIHint.Animation)]
		public FsmString animName;

		// Token: 0x040026D1 RID: 9937
		public FsmFloat time;

		// Token: 0x040026D2 RID: 9938
		public bool normalized;

		// Token: 0x040026D3 RID: 9939
		public bool everyFrame;
	}
}
