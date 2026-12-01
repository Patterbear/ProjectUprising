using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008B6 RID: 2230
	[ActionCategory(ActionCategory.GameObject)]
	[Tooltip("Sets a Game Object's Tag.")]
	public class SetTag : FsmStateAction
	{
		// Token: 0x0600399C RID: 14748 RVA: 0x000F2140 File Offset: 0x000F0340
		public override void Reset()
		{
			this.gameObject = null;
			this.tag = "Untagged";
		}

		// Token: 0x0600399D RID: 14749 RVA: 0x000F215C File Offset: 0x000F035C
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget != null)
			{
				ownerDefaultTarget.tag = this.tag.Value;
			}
			base.Finish();
		}

		// Token: 0x04002809 RID: 10249
		public FsmOwnerDefault gameObject;

		// Token: 0x0400280A RID: 10250
		[UIHint(UIHint.Tag)]
		public FsmString tag;
	}
}
