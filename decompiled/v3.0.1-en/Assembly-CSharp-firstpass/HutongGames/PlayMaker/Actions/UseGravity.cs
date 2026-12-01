using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008D8 RID: 2264
	[ActionCategory(ActionCategory.Physics)]
	[Tooltip("Sets whether a Game Object's Rigidy Body is affected by Gravity.")]
	public class UseGravity : FsmStateAction
	{
		// Token: 0x06003A30 RID: 14896 RVA: 0x000F4BAC File Offset: 0x000F2DAC
		public override void Reset()
		{
			this.gameObject = null;
			this.useGravity = true;
		}

		// Token: 0x06003A31 RID: 14897 RVA: 0x000F4BC4 File Offset: 0x000F2DC4
		public override void OnEnter()
		{
			this.DoUseGravity();
			base.Finish();
		}

		// Token: 0x06003A32 RID: 14898 RVA: 0x000F4BD4 File Offset: 0x000F2DD4
		private void DoUseGravity()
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
			ownerDefaultTarget.GetComponent<Rigidbody>().useGravity = this.useGravity.Value;
		}

		// Token: 0x040028C4 RID: 10436
		[CheckForComponent(typeof(Rigidbody))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040028C5 RID: 10437
		[RequiredField]
		public FsmBool useGravity;
	}
}
