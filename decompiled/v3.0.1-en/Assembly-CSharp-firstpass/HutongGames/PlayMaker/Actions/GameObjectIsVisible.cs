using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000792 RID: 1938
	[Tooltip("Tests if a Game Object is visible.")]
	[ActionCategory(ActionCategory.Logic)]
	public class GameObjectIsVisible : FsmStateAction
	{
		// Token: 0x060034C3 RID: 13507 RVA: 0x000E2684 File Offset: 0x000E0884
		public override void Reset()
		{
			this.gameObject = null;
			this.trueEvent = null;
			this.falseEvent = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060034C4 RID: 13508 RVA: 0x000E26AC File Offset: 0x000E08AC
		public override void OnEnter()
		{
			this.DoIsVisible();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060034C5 RID: 13509 RVA: 0x000E26C8 File Offset: 0x000E08C8
		public override void OnUpdate()
		{
			this.DoIsVisible();
		}

		// Token: 0x060034C6 RID: 13510 RVA: 0x000E26D0 File Offset: 0x000E08D0
		private void DoIsVisible()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null || ownerDefaultTarget.GetComponent<Renderer>() == null)
			{
				return;
			}
			bool isVisible = ownerDefaultTarget.GetComponent<Renderer>().isVisible;
			this.storeResult.Value = isVisible;
			base.Fsm.Event((!isVisible) ? this.falseEvent : this.trueEvent);
		}

		// Token: 0x04002303 RID: 8963
		[Tooltip("The GameObject to test.")]
		[RequiredField]
		[CheckForComponent(typeof(Renderer))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002304 RID: 8964
		[Tooltip("Event to send if the GameObject is visible.")]
		public FsmEvent trueEvent;

		// Token: 0x04002305 RID: 8965
		[Tooltip("Event to send if the GameObject is NOT visible.")]
		public FsmEvent falseEvent;

		// Token: 0x04002306 RID: 8966
		[Tooltip("Store the result in a bool variable.")]
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;

		// Token: 0x04002307 RID: 8967
		public bool everyFrame;
	}
}
