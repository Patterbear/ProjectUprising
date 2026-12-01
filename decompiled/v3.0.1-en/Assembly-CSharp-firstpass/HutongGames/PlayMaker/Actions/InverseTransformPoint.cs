using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007F6 RID: 2038
	[ActionCategory(ActionCategory.Transform)]
	[Tooltip("Transforms position from world space to a Game Object's local space. The opposite of TransformPoint.")]
	public class InverseTransformPoint : FsmStateAction
	{
		// Token: 0x0600366C RID: 13932 RVA: 0x000E7684 File Offset: 0x000E5884
		public override void Reset()
		{
			this.gameObject = null;
			this.worldPosition = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x0600366D RID: 13933 RVA: 0x000E76A4 File Offset: 0x000E58A4
		public override void OnEnter()
		{
			this.DoInverseTransformPoint();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600366E RID: 13934 RVA: 0x000E76C0 File Offset: 0x000E58C0
		public override void OnUpdate()
		{
			this.DoInverseTransformPoint();
		}

		// Token: 0x0600366F RID: 13935 RVA: 0x000E76C8 File Offset: 0x000E58C8
		private void DoInverseTransformPoint()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			this.storeResult.Value = ownerDefaultTarget.transform.InverseTransformPoint(this.worldPosition.Value);
		}

		// Token: 0x040024CD RID: 9421
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040024CE RID: 9422
		[RequiredField]
		public FsmVector3 worldPosition;

		// Token: 0x040024CF RID: 9423
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector3 storeResult;

		// Token: 0x040024D0 RID: 9424
		public bool everyFrame;
	}
}
