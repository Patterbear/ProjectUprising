using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008D4 RID: 2260
	[Tooltip("Transforms a Position from a Game Object's local space to world space.")]
	[ActionCategory(ActionCategory.Transform)]
	public class TransformPoint : FsmStateAction
	{
		// Token: 0x06003A18 RID: 14872 RVA: 0x000F46D0 File Offset: 0x000F28D0
		public override void Reset()
		{
			this.gameObject = null;
			this.localPosition = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x06003A19 RID: 14873 RVA: 0x000F46F0 File Offset: 0x000F28F0
		public override void OnEnter()
		{
			this.DoTransformPoint();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003A1A RID: 14874 RVA: 0x000F470C File Offset: 0x000F290C
		public override void OnUpdate()
		{
			this.DoTransformPoint();
		}

		// Token: 0x06003A1B RID: 14875 RVA: 0x000F4714 File Offset: 0x000F2914
		private void DoTransformPoint()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			this.storeResult.Value = ownerDefaultTarget.transform.TransformPoint(this.localPosition.Value);
		}

		// Token: 0x040028B1 RID: 10417
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040028B2 RID: 10418
		[RequiredField]
		public FsmVector3 localPosition;

		// Token: 0x040028B3 RID: 10419
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmVector3 storeResult;

		// Token: 0x040028B4 RID: 10420
		public bool everyFrame;
	}
}
