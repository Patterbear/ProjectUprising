using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007C0 RID: 1984
	[Tooltip("Gets the Mass of a Game Object's Rigid Body.")]
	[ActionCategory(ActionCategory.Physics)]
	public class GetMass : FsmStateAction
	{
		// Token: 0x06003588 RID: 13704 RVA: 0x000E501C File Offset: 0x000E321C
		public override void Reset()
		{
			this.gameObject = null;
			this.storeResult = null;
		}

		// Token: 0x06003589 RID: 13705 RVA: 0x000E502C File Offset: 0x000E322C
		public override void OnEnter()
		{
			this.DoGetMass();
			base.Finish();
		}

		// Token: 0x0600358A RID: 13706 RVA: 0x000E503C File Offset: 0x000E323C
		private void DoGetMass()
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
			this.storeResult.Value = ownerDefaultTarget.GetComponent<Rigidbody>().mass;
		}

		// Token: 0x040023FF RID: 9215
		[RequiredField]
		[CheckForComponent(typeof(Rigidbody))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002400 RID: 9216
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmFloat storeResult;
	}
}
