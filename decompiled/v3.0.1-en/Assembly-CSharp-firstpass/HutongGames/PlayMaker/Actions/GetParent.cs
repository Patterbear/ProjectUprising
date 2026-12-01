using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007CB RID: 1995
	[Tooltip("Gets the Parent of a Game Object.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class GetParent : FsmStateAction
	{
		// Token: 0x060035B3 RID: 13747 RVA: 0x000E580C File Offset: 0x000E3A0C
		public override void Reset()
		{
			this.gameObject = null;
			this.storeResult = null;
		}

		// Token: 0x060035B4 RID: 13748 RVA: 0x000E581C File Offset: 0x000E3A1C
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget != null)
			{
				this.storeResult.Value = ((!(ownerDefaultTarget.transform.parent == null)) ? ownerDefaultTarget.transform.parent.gameObject : null);
			}
			else
			{
				this.storeResult.Value = null;
			}
			base.Finish();
		}

		// Token: 0x04002420 RID: 9248
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002421 RID: 9249
		[UIHint(UIHint.Variable)]
		public FsmGameObject storeResult;
	}
}
