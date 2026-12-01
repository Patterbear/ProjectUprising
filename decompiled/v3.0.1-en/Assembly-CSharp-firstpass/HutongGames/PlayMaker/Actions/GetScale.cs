using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007D5 RID: 2005
	[ActionCategory(ActionCategory.Transform)]
	[Tooltip("Gets the Scale of a Game Object and stores it in a Vector3 Variable or each Axis in a Float Variable")]
	public class GetScale : FsmStateAction
	{
		// Token: 0x060035DE RID: 13790 RVA: 0x000E5F88 File Offset: 0x000E4188
		public override void Reset()
		{
			this.gameObject = null;
			this.vector = null;
			this.xScale = null;
			this.yScale = null;
			this.zScale = null;
			this.space = Space.World;
			this.everyFrame = false;
		}

		// Token: 0x060035DF RID: 13791 RVA: 0x000E5FBC File Offset: 0x000E41BC
		public override void OnEnter()
		{
			this.DoGetScale();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060035E0 RID: 13792 RVA: 0x000E5FD8 File Offset: 0x000E41D8
		public override void OnUpdate()
		{
			this.DoGetScale();
		}

		// Token: 0x060035E1 RID: 13793 RVA: 0x000E5FE0 File Offset: 0x000E41E0
		private void DoGetScale()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			Vector3 value = (this.space != Space.World) ? ownerDefaultTarget.transform.localScale : ownerDefaultTarget.transform.lossyScale;
			this.vector.Value = value;
			this.xScale.Value = value.x;
			this.yScale.Value = value.y;
			this.zScale.Value = value.z;
		}

		// Token: 0x04002446 RID: 9286
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002447 RID: 9287
		[UIHint(UIHint.Variable)]
		public FsmVector3 vector;

		// Token: 0x04002448 RID: 9288
		[UIHint(UIHint.Variable)]
		public FsmFloat xScale;

		// Token: 0x04002449 RID: 9289
		[UIHint(UIHint.Variable)]
		public FsmFloat yScale;

		// Token: 0x0400244A RID: 9290
		[UIHint(UIHint.Variable)]
		public FsmFloat zScale;

		// Token: 0x0400244B RID: 9291
		public Space space;

		// Token: 0x0400244C RID: 9292
		public bool everyFrame;
	}
}
