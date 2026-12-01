using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200078E RID: 1934
	[Tooltip("Tests if a Game Object has a tag.")]
	[ActionCategory(ActionCategory.Logic)]
	public class GameObjectCompareTag : FsmStateAction
	{
		// Token: 0x060034B0 RID: 13488 RVA: 0x000E2384 File Offset: 0x000E0584
		public override void Reset()
		{
			this.gameObject = null;
			this.tag = "Untagged";
			this.trueEvent = null;
			this.falseEvent = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060034B1 RID: 13489 RVA: 0x000E23BC File Offset: 0x000E05BC
		public override void OnEnter()
		{
			this.DoCompareTag();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060034B2 RID: 13490 RVA: 0x000E23D8 File Offset: 0x000E05D8
		public override void OnUpdate()
		{
			this.DoCompareTag();
		}

		// Token: 0x060034B3 RID: 13491 RVA: 0x000E23E0 File Offset: 0x000E05E0
		private void DoCompareTag()
		{
			bool flag = false;
			if (this.gameObject.Value != null)
			{
				flag = this.gameObject.Value.CompareTag(this.tag.Value);
			}
			this.storeResult.Value = flag;
			base.Fsm.Event((!flag) ? this.falseEvent : this.trueEvent);
		}

		// Token: 0x040022EE RID: 8942
		[RequiredField]
		[Tooltip("The GameObject to test.")]
		public FsmGameObject gameObject;

		// Token: 0x040022EF RID: 8943
		[UIHint(UIHint.Tag)]
		[RequiredField]
		[Tooltip("The Tag to check for.")]
		public FsmString tag;

		// Token: 0x040022F0 RID: 8944
		[Tooltip("Event to send if the GameObject has the Tag.")]
		public FsmEvent trueEvent;

		// Token: 0x040022F1 RID: 8945
		[Tooltip("Event to send if the GameObject does not have the Tag.")]
		public FsmEvent falseEvent;

		// Token: 0x040022F2 RID: 8946
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the result in a Bool variable.")]
		public FsmBool storeResult;

		// Token: 0x040022F3 RID: 8947
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
