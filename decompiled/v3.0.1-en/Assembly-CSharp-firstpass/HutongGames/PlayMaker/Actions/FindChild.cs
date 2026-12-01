using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200074C RID: 1868
	[Tooltip("Finds the Child of a GameObject by Name.\nNote, you can specify a path to the child, e.g., LeftShoulder/Arm/Hand/Finger. If you need to specify a tag, use GetChild.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class FindChild : FsmStateAction
	{
		// Token: 0x060033C7 RID: 13255 RVA: 0x000DEDB4 File Offset: 0x000DCFB4
		public override void Reset()
		{
			this.gameObject = null;
			this.childName = string.Empty;
			this.storeResult = null;
		}

		// Token: 0x060033C8 RID: 13256 RVA: 0x000DEDD4 File Offset: 0x000DCFD4
		public override void OnEnter()
		{
			this.DoFindChild();
			base.Finish();
		}

		// Token: 0x060033C9 RID: 13257 RVA: 0x000DEDE4 File Offset: 0x000DCFE4
		private void DoFindChild()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			Transform transform = ownerDefaultTarget.transform.FindChild(this.childName.Value);
			this.storeResult.Value = ((!(transform != null)) ? null : transform.gameObject);
		}

		// Token: 0x040021E2 RID: 8674
		[RequiredField]
		[Tooltip("The GameObject to search.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040021E3 RID: 8675
		[RequiredField]
		[Tooltip("The name of the child. Note, you can specify a path to the child, e.g., LeftShoulder/Arm/Hand/Finger")]
		public FsmString childName;

		// Token: 0x040021E4 RID: 8676
		[Tooltip("Store the child in a GameObject variable.")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmGameObject storeResult;
	}
}
