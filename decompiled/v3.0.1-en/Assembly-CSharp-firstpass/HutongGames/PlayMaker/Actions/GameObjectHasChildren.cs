using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200078F RID: 1935
	[Tooltip("Tests if a GameObject has children.")]
	[ActionCategory(ActionCategory.Logic)]
	public class GameObjectHasChildren : FsmStateAction
	{
		// Token: 0x060034B5 RID: 13493 RVA: 0x000E2458 File Offset: 0x000E0658
		public override void Reset()
		{
			this.gameObject = null;
			this.trueEvent = null;
			this.falseEvent = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060034B6 RID: 13494 RVA: 0x000E2480 File Offset: 0x000E0680
		public override void OnEnter()
		{
			this.DoHasChildren();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060034B7 RID: 13495 RVA: 0x000E249C File Offset: 0x000E069C
		public override void OnUpdate()
		{
			this.DoHasChildren();
		}

		// Token: 0x060034B8 RID: 13496 RVA: 0x000E24A4 File Offset: 0x000E06A4
		private void DoHasChildren()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			bool flag = ownerDefaultTarget.transform.childCount > 0;
			this.storeResult.Value = flag;
			base.Fsm.Event((!flag) ? this.falseEvent : this.trueEvent);
		}

		// Token: 0x040022F4 RID: 8948
		[RequiredField]
		[Tooltip("The GameObject to test.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040022F5 RID: 8949
		[Tooltip("Event to send if the GameObject has children.")]
		public FsmEvent trueEvent;

		// Token: 0x040022F6 RID: 8950
		[Tooltip("Event to send if the GameObject does not have children.")]
		public FsmEvent falseEvent;

		// Token: 0x040022F7 RID: 8951
		[Tooltip("Store the result in a bool variable.")]
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;

		// Token: 0x040022F8 RID: 8952
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
