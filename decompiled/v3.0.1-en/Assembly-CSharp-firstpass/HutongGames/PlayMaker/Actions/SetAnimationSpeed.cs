using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000866 RID: 2150
	[Tooltip("Sets the Speed of an Animation. Check Every Frame to update the animation time continuosly, e.g., if you're manipulating a variable that controls animation speed.")]
	[ActionCategory(ActionCategory.Animation)]
	public class SetAnimationSpeed : FsmStateAction
	{
		// Token: 0x0600383A RID: 14394 RVA: 0x000EDE4C File Offset: 0x000EC04C
		public override void Reset()
		{
			this.gameObject = null;
			this.animName = null;
			this.speed = 1f;
			this.everyFrame = false;
		}

		// Token: 0x0600383B RID: 14395 RVA: 0x000EDE74 File Offset: 0x000EC074
		public override void OnEnter()
		{
			this.DoSetAnimationSpeed((this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner);
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600383C RID: 14396 RVA: 0x000EDEC4 File Offset: 0x000EC0C4
		public override void OnUpdate()
		{
			this.DoSetAnimationSpeed((this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner);
		}

		// Token: 0x0600383D RID: 14397 RVA: 0x000EDF04 File Offset: 0x000EC104
		private void DoSetAnimationSpeed(GameObject go)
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
			animationState.speed = this.speed.Value;
		}

		// Token: 0x040026CB RID: 9931
		[RequiredField]
		[CheckForComponent(typeof(Animation))]
		public FsmOwnerDefault gameObject;

		// Token: 0x040026CC RID: 9932
		[UIHint(UIHint.Animation)]
		[RequiredField]
		public FsmString animName;

		// Token: 0x040026CD RID: 9933
		public FsmFloat speed = 1f;

		// Token: 0x040026CE RID: 9934
		public bool everyFrame;
	}
}
