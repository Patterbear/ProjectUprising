using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008D1 RID: 2257
	[ActionCategory(ActionCategory.Transform)]
	[Tooltip("Transforms a Direction from a Game Object's local space to world space.")]
	public class TransformDirection : FsmStateAction
	{
		// Token: 0x06003A10 RID: 14864 RVA: 0x000F4424 File Offset: 0x000F2624
		public override void Reset()
		{
			this.gameObject = null;
			this.localDirection = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x06003A11 RID: 14865 RVA: 0x000F4444 File Offset: 0x000F2644
		public override void OnEnter()
		{
			this.DoTransformDirection();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003A12 RID: 14866 RVA: 0x000F4460 File Offset: 0x000F2660
		public override void OnUpdate()
		{
			this.DoTransformDirection();
		}

		// Token: 0x06003A13 RID: 14867 RVA: 0x000F4468 File Offset: 0x000F2668
		private void DoTransformDirection()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			this.storeResult.Value = ownerDefaultTarget.transform.TransformDirection(this.localDirection.Value);
		}

		// Token: 0x040028A2 RID: 10402
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040028A3 RID: 10403
		[RequiredField]
		public FsmVector3 localDirection;

		// Token: 0x040028A4 RID: 10404
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector3 storeResult;

		// Token: 0x040028A5 RID: 10405
		public bool everyFrame;
	}
}
