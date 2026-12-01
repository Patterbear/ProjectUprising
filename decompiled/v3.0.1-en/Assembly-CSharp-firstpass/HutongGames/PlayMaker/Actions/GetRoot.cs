using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007D3 RID: 2003
	[ActionCategory(ActionCategory.GameObject)]
	[Tooltip("Gets the top most parent of the Game Object.\nIf the game object has no parent, returns itself.")]
	public class GetRoot : FsmStateAction
	{
		// Token: 0x060035D5 RID: 13781 RVA: 0x000E5DA4 File Offset: 0x000E3FA4
		public override void Reset()
		{
			this.gameObject = null;
			this.storeRoot = null;
		}

		// Token: 0x060035D6 RID: 13782 RVA: 0x000E5DB4 File Offset: 0x000E3FB4
		public override void OnEnter()
		{
			this.DoGetRoot();
			base.Finish();
		}

		// Token: 0x060035D7 RID: 13783 RVA: 0x000E5DC4 File Offset: 0x000E3FC4
		private void DoGetRoot()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			this.storeRoot.Value = ownerDefaultTarget.transform.root.gameObject;
		}

		// Token: 0x0400243C RID: 9276
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400243D RID: 9277
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmGameObject storeRoot;
	}
}
