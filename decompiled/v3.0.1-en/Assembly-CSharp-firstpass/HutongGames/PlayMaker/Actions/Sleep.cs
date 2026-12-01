using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008BD RID: 2237
	[ActionCategory(ActionCategory.Physics)]
	[Tooltip("Forces a Game Object's Rigid Body to Sleep at least one frame.")]
	public class Sleep : FsmStateAction
	{
		// Token: 0x060039BE RID: 14782 RVA: 0x000F29B8 File Offset: 0x000F0BB8
		public override void Reset()
		{
			this.gameObject = null;
		}

		// Token: 0x060039BF RID: 14783 RVA: 0x000F29C4 File Offset: 0x000F0BC4
		public override void OnEnter()
		{
			this.DoSleep();
			base.Finish();
		}

		// Token: 0x060039C0 RID: 14784 RVA: 0x000F29D4 File Offset: 0x000F0BD4
		private void DoSleep()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (ownerDefaultTarget.GetComponent<Rigidbody>() == null)
			{
				return;
			}
			ownerDefaultTarget.GetComponent<Rigidbody>().Sleep();
		}

		// Token: 0x0400282C RID: 10284
		[RequiredField]
		[CheckForComponent(typeof(Rigidbody))]
		public FsmOwnerDefault gameObject;
	}
}
