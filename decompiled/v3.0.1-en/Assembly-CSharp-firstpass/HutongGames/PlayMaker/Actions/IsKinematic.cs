using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007F8 RID: 2040
	[Tooltip("Tests if a Game Object's Rigid Body is Kinematic.")]
	[ActionCategory(ActionCategory.Physics)]
	public class IsKinematic : FsmStateAction
	{
		// Token: 0x06003676 RID: 13942 RVA: 0x000E78BC File Offset: 0x000E5ABC
		public override void Reset()
		{
			this.gameObject = null;
			this.trueEvent = null;
			this.falseEvent = null;
			this.store = null;
			this.everyFrame = false;
		}

		// Token: 0x06003677 RID: 13943 RVA: 0x000E78E4 File Offset: 0x000E5AE4
		public override void OnEnter()
		{
			this.DoIsKinematic();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003678 RID: 13944 RVA: 0x000E7900 File Offset: 0x000E5B00
		public override void OnUpdate()
		{
			this.DoIsKinematic();
		}

		// Token: 0x06003679 RID: 13945 RVA: 0x000E7908 File Offset: 0x000E5B08
		private void DoIsKinematic()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null || ownerDefaultTarget.GetComponent<Rigidbody>() == null)
			{
				return;
			}
			bool isKinematic = ownerDefaultTarget.GetComponent<Rigidbody>().isKinematic;
			this.store.Value = isKinematic;
			base.Fsm.Event((!isKinematic) ? this.falseEvent : this.trueEvent);
		}

		// Token: 0x040024D9 RID: 9433
		[CheckForComponent(typeof(Rigidbody))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040024DA RID: 9434
		public FsmEvent trueEvent;

		// Token: 0x040024DB RID: 9435
		public FsmEvent falseEvent;

		// Token: 0x040024DC RID: 9436
		[UIHint(UIHint.Variable)]
		public FsmBool store;

		// Token: 0x040024DD RID: 9437
		public bool everyFrame;
	}
}
