using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200078C RID: 1932
	[ActionCategory(ActionCategory.Logic)]
	[Tooltip("Tests if the value of a GameObject variable changed. Use this to send an event on change, or store a bool that can be used in other operations.")]
	public class GameObjectChanged : FsmStateAction
	{
		// Token: 0x060034A7 RID: 13479 RVA: 0x000E21F0 File Offset: 0x000E03F0
		public override void Reset()
		{
			this.gameObjectVariable = null;
			this.changedEvent = null;
			this.storeResult = null;
		}

		// Token: 0x060034A8 RID: 13480 RVA: 0x000E2208 File Offset: 0x000E0408
		public override void OnEnter()
		{
			if (this.gameObjectVariable.IsNone)
			{
				base.Finish();
				return;
			}
			this.previousValue = this.gameObjectVariable.Value;
		}

		// Token: 0x060034A9 RID: 13481 RVA: 0x000E2240 File Offset: 0x000E0440
		public override void OnUpdate()
		{
			this.storeResult.Value = false;
			if (this.gameObjectVariable.Value != this.previousValue)
			{
				this.storeResult.Value = true;
				base.Fsm.Event(this.changedEvent);
			}
		}

		// Token: 0x040022E4 RID: 8932
		[RequiredField]
		[Tooltip("The GameObject variable to watch for a change.")]
		[UIHint(UIHint.Variable)]
		public FsmGameObject gameObjectVariable;

		// Token: 0x040022E5 RID: 8933
		[Tooltip("Event to send if the variable changes.")]
		public FsmEvent changedEvent;

		// Token: 0x040022E6 RID: 8934
		[Tooltip("Set to True if the variable changes.")]
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;

		// Token: 0x040022E7 RID: 8935
		private GameObject previousValue;
	}
}
