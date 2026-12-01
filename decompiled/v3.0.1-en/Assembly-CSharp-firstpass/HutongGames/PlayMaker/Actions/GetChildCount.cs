using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200079C RID: 1948
	[ActionCategory(ActionCategory.GameObject)]
	[Tooltip("Gets the number of children that a GameObject has.")]
	public class GetChildCount : FsmStateAction
	{
		// Token: 0x060034E9 RID: 13545 RVA: 0x000E2FCC File Offset: 0x000E11CC
		public override void Reset()
		{
			this.gameObject = null;
			this.storeResult = null;
		}

		// Token: 0x060034EA RID: 13546 RVA: 0x000E2FDC File Offset: 0x000E11DC
		public override void OnEnter()
		{
			this.DoGetChildCount();
			base.Finish();
		}

		// Token: 0x060034EB RID: 13547 RVA: 0x000E2FEC File Offset: 0x000E11EC
		private void DoGetChildCount()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			this.storeResult.Value = ownerDefaultTarget.transform.childCount;
		}

		// Token: 0x0400232E RID: 9006
		[RequiredField]
		[Tooltip("The GameObject to test.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400232F RID: 9007
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the number of children in an int variable.")]
		[RequiredField]
		public FsmInt storeResult;
	}
}
