using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008A8 RID: 2216
	[Tooltip("Sets a Game Object's Name.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class SetName : FsmStateAction
	{
		// Token: 0x0600395C RID: 14684 RVA: 0x000F1390 File Offset: 0x000EF590
		public override void Reset()
		{
			this.gameObject = null;
			this.name = null;
		}

		// Token: 0x0600395D RID: 14685 RVA: 0x000F13A0 File Offset: 0x000EF5A0
		public override void OnEnter()
		{
			this.DoSetLayer();
			base.Finish();
		}

		// Token: 0x0600395E RID: 14686 RVA: 0x000F13B0 File Offset: 0x000EF5B0
		private void DoSetLayer()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			ownerDefaultTarget.name = this.name.Value;
		}

		// Token: 0x040027CD RID: 10189
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040027CE RID: 10190
		[RequiredField]
		public FsmString name;
	}
}
