using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007F9 RID: 2041
	[ActionCategory(ActionCategory.Physics)]
	[Tooltip("Tests if a Game Object's Rigid Body is sleeping.")]
	public class IsSleeping : FsmStateAction
	{
		// Token: 0x0600367B RID: 13947 RVA: 0x000E7988 File Offset: 0x000E5B88
		public override void Reset()
		{
			this.gameObject = null;
			this.trueEvent = null;
			this.falseEvent = null;
			this.store = null;
			this.everyFrame = false;
		}

		// Token: 0x0600367C RID: 13948 RVA: 0x000E79B0 File Offset: 0x000E5BB0
		public override void OnEnter()
		{
			this.DoIsSleeping();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600367D RID: 13949 RVA: 0x000E79CC File Offset: 0x000E5BCC
		public override void OnUpdate()
		{
			this.DoIsSleeping();
		}

		// Token: 0x0600367E RID: 13950 RVA: 0x000E79D4 File Offset: 0x000E5BD4
		private void DoIsSleeping()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null || ownerDefaultTarget.GetComponent<Rigidbody>() == null)
			{
				return;
			}
			bool flag = ownerDefaultTarget.GetComponent<Rigidbody>().IsSleeping();
			this.store.Value = flag;
			base.Fsm.Event((!flag) ? this.falseEvent : this.trueEvent);
		}

		// Token: 0x040024DE RID: 9438
		[CheckForComponent(typeof(Rigidbody))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040024DF RID: 9439
		public FsmEvent trueEvent;

		// Token: 0x040024E0 RID: 9440
		public FsmEvent falseEvent;

		// Token: 0x040024E1 RID: 9441
		[UIHint(UIHint.Variable)]
		public FsmBool store;

		// Token: 0x040024E2 RID: 9442
		public bool everyFrame;
	}
}
