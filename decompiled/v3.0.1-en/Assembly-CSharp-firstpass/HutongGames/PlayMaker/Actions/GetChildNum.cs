using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200079D RID: 1949
	[ActionCategory(ActionCategory.GameObject)]
	[Tooltip("Gets the Child of a GameObject by Index.\nE.g., O to get the first child. HINT: Use this with an integer variable to iterate through children.")]
	public class GetChildNum : FsmStateAction
	{
		// Token: 0x060034ED RID: 13549 RVA: 0x000E3038 File Offset: 0x000E1238
		public override void Reset()
		{
			this.gameObject = null;
			this.childIndex = 0;
			this.store = null;
		}

		// Token: 0x060034EE RID: 13550 RVA: 0x000E3054 File Offset: 0x000E1254
		public override void OnEnter()
		{
			this.store.Value = this.DoGetChildNum(base.Fsm.GetOwnerDefaultTarget(this.gameObject));
			base.Finish();
		}

		// Token: 0x060034EF RID: 13551 RVA: 0x000E308C File Offset: 0x000E128C
		private GameObject DoGetChildNum(GameObject go)
		{
			return (!(go == null)) ? go.transform.GetChild(this.childIndex.Value % go.transform.childCount).gameObject : null;
		}

		// Token: 0x04002330 RID: 9008
		[RequiredField]
		[Tooltip("The GameObject to search.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002331 RID: 9009
		[RequiredField]
		[Tooltip("The index of the child to find.")]
		public FsmInt childIndex;

		// Token: 0x04002332 RID: 9010
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the child in a GameObject variable.")]
		[RequiredField]
		public FsmGameObject store;
	}
}
