using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007F5 RID: 2037
	[ActionCategory(ActionCategory.Transform)]
	[Tooltip("Transforms a Direction from world space to a Game Object's local space. The opposite of TransformDirection.")]
	public class InverseTransformDirection : FsmStateAction
	{
		// Token: 0x06003667 RID: 13927 RVA: 0x000E75E8 File Offset: 0x000E57E8
		public override void Reset()
		{
			this.gameObject = null;
			this.worldDirection = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x06003668 RID: 13928 RVA: 0x000E7608 File Offset: 0x000E5808
		public override void OnEnter()
		{
			this.DoInverseTransformDirection();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003669 RID: 13929 RVA: 0x000E7624 File Offset: 0x000E5824
		public override void OnUpdate()
		{
			this.DoInverseTransformDirection();
		}

		// Token: 0x0600366A RID: 13930 RVA: 0x000E762C File Offset: 0x000E582C
		private void DoInverseTransformDirection()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			this.storeResult.Value = ownerDefaultTarget.transform.InverseTransformDirection(this.worldDirection.Value);
		}

		// Token: 0x040024C9 RID: 9417
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040024CA RID: 9418
		[RequiredField]
		public FsmVector3 worldDirection;

		// Token: 0x040024CB RID: 9419
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector3 storeResult;

		// Token: 0x040024CC RID: 9420
		public bool everyFrame;
	}
}
